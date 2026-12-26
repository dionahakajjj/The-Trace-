using Microsoft.Extensions.Options;
using TheTrace.Data.Shared;

namespace TheTrace.Business.Shared;

// ============================================================================
// Të përbashkëta · autentifikimi, aktivizimi i llogarive dhe menaxhimi i përdoruesve
// (Skeleti dhe login/JWT: Diona · aktivizimi, TOTP dhe audit: Eliza)
// ============================================================================

public sealed class AppOptions
{
    public string FrontendBaseUrl { get; set; } = "http://localhost:5173";
    public int MaxFailedLogins { get; set; } = 5;
    public int LockoutMinutes { get; set; } = 15;
    public int ActivationHours { get; set; } = 48;
}

public sealed record LoginRequest(string Email, string Password, string? TotpCode);
public sealed record UserDto(int Id, string Email, string FullName, string Phone, string Role, string Status, bool TwoFactorEnabled);
public sealed record LoginResultDto(bool RequiresTwoFactor, string? Token, DateTime? ExpiresAt, UserDto? User);
public sealed record ActivateRequest(string Token, string Password, bool AcceptCodeOfConduct);
public sealed record ActivationResultDto(bool RequiresTwoFactorSetup, string? TotpSecret, string? OtpAuthUri);
public sealed record CreateCoordinatorRequest(string Email, string FullName, string Phone);

public interface IAuthService
{
    Task<LoginResultDto> LoginAsync(LoginRequest request, CancellationToken ct = default);
    Task<ActivationResultDto> ActivateAsync(ActivateRequest request, CancellationToken ct = default);

    /// <summary>Gjeneron token aktivizimi njëpërdorimsh dhe dërgon linkun me email. Përdoret nga shërbimet e brendshme pas autorizimit.</summary>
    Task IssueActivationAsync(int userId, CancellationToken ct = default);

    Task<UserDto> GetMeAsync(int userId, CancellationToken ct = default);
    Task<bool> IsAccountActiveAsync(int userId, CancellationToken ct = default);
    Task<UserDto> CreateCoordinatorAsync(CreateCoordinatorRequest request, ActorContext actor, CancellationToken ct = default);
    Task<IReadOnlyList<UserDto>> ListUsersAsync(ActorContext actor, CancellationToken ct = default);
    Task<UserDto> SetStatusAsync(int userId, string status, ActorContext actor, CancellationToken ct = default);
}

public sealed class AuthService : IAuthService
{
    private const string GenericLoginError = "Email ose fjalëkalim i pasaktë.";

    // Përdoret për të barazuar kohën e përgjigjes kur përdoruesi nuk ekziston (kundër zbulimit të email-eve).
    private static readonly string DummyHash = new Pbkdf2PasswordHasher().Hash("dummy-password-for-timing");

    private readonly IUserRepository _users;
    private readonly IPasswordHasher _hasher;
    private readonly ITokenService _tokens;
    private readonly ITotpService _totp;
    private readonly IEmailSender _email;
    private readonly IAuditLogger _audit;
    private readonly IClock _clock;
    private readonly AppOptions _app;

    public AuthService(IUserRepository users, IPasswordHasher hasher, ITokenService tokens, ITotpService totp,
        IEmailSender email, IAuditLogger audit, IClock clock, IOptions<AppOptions> app)
    {
        _users = users;
        _hasher = hasher;
        _tokens = tokens;
        _totp = totp;
        _email = email;
        _audit = audit;
        _clock = clock;
        _app = app.Value;
    }

    public async Task<LoginResultDto> LoginAsync(LoginRequest request, CancellationToken ct = default)
    {
        ArgumentNullException.ThrowIfNull(request);
        var now = _clock.UtcNow;
        var email = (request.Email ?? "").Trim().ToLowerInvariant();
        var password = request.Password ?? "";

        var user = email.Length == 0 ? null : await _users.GetByEmailAsync(email, ct);
        if (user == null || user.PasswordHash == null)
        {
            _hasher.Verify(password, DummyHash);
            throw new AuthenticationFailedException(GenericLoginError);
        }

        if (user.LockoutUntil.HasValue && user.LockoutUntil.Value > now)
        {
            throw new AuthenticationFailedException(GenericLoginError);
        }

        if (!_hasher.Verify(password, user.PasswordHash))
        {
            await RegisterFailureAsync(user, now, ct);
            throw new AuthenticationFailedException(GenericLoginError);
        }

        if (user.Status != AccountStatus.Active)
        {
            throw new AuthenticationFailedException("Llogaria nuk është aktive. Kontaktoni shoqatën.");
        }

        if (user.TotpSecret != null)
        {
            if (string.IsNullOrWhiteSpace(request.TotpCode))
            {
                return new LoginResultDto(true, null, null, null);
            }
            if (!_totp.Verify(user.TotpSecret, request.TotpCode))
            {
                await RegisterFailureAsync(user, now, ct);
                throw new AuthenticationFailedException(GenericLoginError);
            }
        }
        else if (Roles.RequiresTwoFactor(user.Role.ToString()))
        {
            throw new AuthenticationFailedException("Llogaria ka nevojë për konfigurim të 2FA. Kontaktoni administratorin.");
        }

        user.FailedLoginCount = 0;
        user.LockoutUntil = null;
        await _users.SaveChangesAsync(ct);

        var token = _tokens.Create(user.Id, user.Email, user.FullName, user.Role.ToString());
        await _audit.LogAsync(ToActor(user), "LoginSuccess", "User", user.Id.ToString(), null, ct);
        return new LoginResultDto(false, token.Token, token.ExpiresAt, ToDto(user));
    }

    public async Task<ActivationResultDto> ActivateAsync(ActivateRequest request, CancellationToken ct = default)
    {
        ArgumentNullException.ThrowIfNull(request);
        var token = Guard.Required(request.Token, "token", 200);
        Guard.Password(request.Password);
        if (!request.AcceptCodeOfConduct)
        {
            throw new InvalidInputException("Duhet të pranoni kodin e sjelljes për të vazhduar.");
        }

        var now = _clock.UtcNow;
        var user = await _users.GetByActivationTokenHashAsync(TokenHasher.Sha256Hex(token), ct);
        if (user == null
            || user.Status != AccountStatus.Pending
            || user.ActivationExpiresAt == null
            || user.ActivationExpiresAt.Value < now)
        {
            throw new BusinessRuleException("Linku i aktivizimit është i pavlefshëm ose ka skaduar.");
        }

        user.PasswordHash = _hasher.Hash(request.Password);
        user.Status = AccountStatus.Active;
        user.ActivationTokenHash = null; // njëpërdorimsh
        user.ActivationExpiresAt = null;
        user.CodeOfConductAcceptedAt = now;
        user.FailedLoginCount = 0;

        string? secret = null;
        string? uri = null;
        if (Roles.RequiresTwoFactor(user.Role.ToString()))
        {
            secret = _totp.GenerateSecret();
            uri = _totp.BuildOtpAuthUri(user.Email, secret);
            user.TotpSecret = secret;
        }

        await _users.SaveChangesAsync(ct);
        await _audit.LogAsync(ToActor(user), "AccountActivated", "User", user.Id.ToString(), null, ct);
        return new ActivationResultDto(secret != null, secret, uri);
    }

    public async Task IssueActivationAsync(int userId, CancellationToken ct = default)
    {
        var user = await _users.GetByIdAsync(userId, ct) ?? throw new NotFoundException("Përdoruesi nuk ekziston.");
        if (user.Status != AccountStatus.Pending)
        {
            throw new BusinessRuleException("Llogaria nuk është në pritje të aktivizimit.");
        }

        var token = TokenHasher.NewToken();
        user.ActivationTokenHash = TokenHasher.Sha256Hex(token);
        user.ActivationExpiresAt = _clock.UtcNow.AddHours(_app.ActivationHours);
        await _users.SaveChangesAsync(ct);

        var link = $"{_app.FrontendBaseUrl.TrimEnd('/')}/aktivizo?token={Uri.EscapeDataString(token)}";
        var body =
            $"Përshëndetje {user.FullName},{Environment.NewLine}{Environment.NewLine}" +
            $"Llogaria juaj në The Trace është gati. Aktivizojeni me këtë link (vlen {_app.ActivationHours} orë dhe përdoret vetëm një herë):{Environment.NewLine}" +
            $"{link}{Environment.NewLine}{Environment.NewLine}" +
            "Nëse nuk e keni kërkuar këtë, injorojeni këtë email.";
        await _email.SendAsync(user.Email, "Aktivizimi i llogarisë në The Trace", body, ct);
    }

    public async Task<UserDto> GetMeAsync(int userId, CancellationToken ct = default)
    {
        var user = await _users.GetByIdAsync(userId, ct) ?? throw new NotFoundException("Përdoruesi nuk ekziston.");
        return ToDto(user);
    }

    public async Task<bool> IsAccountActiveAsync(int userId, CancellationToken ct = default)
    {
        var user = await _users.GetByIdAsync(userId, ct);
        return user != null && user.Status == AccountStatus.Active;
    }

    public async Task<UserDto> CreateCoordinatorAsync(CreateCoordinatorRequest request, ActorContext actor, CancellationToken ct = default)
    {
        Guard.Administrator(actor);
        ArgumentNullException.ThrowIfNull(request);

        var email = Guard.Email(request.Email);
        var fullName = Guard.Required(request.FullName, "emri", 150);
        var phone = Guard.Phone(request.Phone);

        if (await _users.GetByEmailAsync(email, ct) != null)
        {
            throw new BusinessRuleException("Ekziston tashmë një llogari me këtë email.");
        }

        var user = new User
        {
            Email = email,
            FullName = fullName,
            Phone = phone,
            Role = UserRole.Coordinator,
            Status = AccountStatus.Pending
        };
        await _users.AddAsync(user, ct);
        await _users.SaveChangesAsync(ct);

        await IssueActivationAsync(user.Id, ct);
        await _audit.LogAsync(actor, "CoordinatorCreated", "User", user.Id.ToString(), email, ct);
        return ToDto(user);
    }

    public async Task<IReadOnlyList<UserDto>> ListUsersAsync(ActorContext actor, CancellationToken ct = default)
    {
        Guard.Administrator(actor);
        var users = await _users.ListAsync(ct);
        return users.Select(ToDto).ToList();
    }

    public async Task<UserDto> SetStatusAsync(int userId, string status, ActorContext actor, CancellationToken ct = default)
    {
        Guard.Administrator(actor);
        var newStatus = Guard.ParseEnum<AccountStatus>(status, "statusi");
        if (newStatus == AccountStatus.Pending)
        {
            throw new InvalidInputException("Statusi mund të jetë Active, Suspended ose Revoked.");
        }
        if (userId == actor.UserId)
        {
            throw new BusinessRuleException("Nuk mund ta ndryshoni statusin e llogarisë suaj.");
        }

        var user = await _users.GetByIdAsync(userId, ct) ?? throw new NotFoundException("Përdoruesi nuk ekziston.");
        if (user.Role == UserRole.Volunteer)
        {
            throw new BusinessRuleException("Vullnetarët menaxhohen nga moduli i vullnetarëve (pezullimi anulon edhe ftesat).");
        }
        if (user.Status == AccountStatus.Pending)
        {
            throw new BusinessRuleException("Llogaria ende nuk është aktivizuar.");
        }

        user.Status = newStatus;
        await _users.SaveChangesAsync(ct);
        await _audit.LogAsync(actor, "AccountStatusChanged", "User", user.Id.ToString(), newStatus.ToString(), ct);
        return ToDto(user);
    }

    private async Task RegisterFailureAsync(User user, DateTime now, CancellationToken ct)
    {
        user.FailedLoginCount++;
        if (user.FailedLoginCount >= _app.MaxFailedLogins)
        {
            user.LockoutUntil = now.AddMinutes(_app.LockoutMinutes);
            user.FailedLoginCount = 0;
        }
        await _users.SaveChangesAsync(ct);
        await _audit.LogAsync(ToActor(user), "LoginFailed", "User", user.Id.ToString(), null, ct);
    }

    private static ActorContext ToActor(User user) => new ActorContext(user.Id, user.FullName, user.Role.ToString());

    private static UserDto ToDto(User u) =>
        new UserDto(u.Id, u.Email, u.FullName, u.Phone, u.Role.ToString(), u.Status.ToString(), u.TotpSecret != null);
}
