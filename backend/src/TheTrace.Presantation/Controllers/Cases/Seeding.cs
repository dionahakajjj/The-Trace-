using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using TheTrace.Data.Cases;
using TheTrace.Data.Shared;
using TheTrace.Data.Volunteers;

namespace TheTrace.Business.Shared;

// ============================================================================
// Të përbashkëta · inicializimi i bazës dhe të dhënat fillestare
// TË GJITHA të dhënat demo janë FALSE. Asnjëherë mos përdor të dhëna reale.
// ============================================================================

public sealed class SeedOptions
{
    public string? AdminEmail { get; set; }
    public string? AdminPassword { get; set; }

    /// <summary>Nëse vendoset, krijohen koordinator demo, vullnetarë demo dhe një raport demo.</summary>
    public string? DemoPassword { get; set; }
}

public interface IDataSeeder
{
    Task SeedAsync(CancellationToken ct = default);
}

public interface IStartupInitializer
{
    Task RunAsync(CancellationToken ct = default);
}

public sealed class StartupInitializer : IStartupInitializer
{
    private readonly IDatabaseInitializer _database;
    private readonly IDataSeeder _seeder;

    public StartupInitializer(IDatabaseInitializer database, IDataSeeder seeder)
    {
        _database = database;
        _seeder = seeder;
    }

    public async Task RunAsync(CancellationToken ct = default)
    {
        await _database.InitializeAsync(ct);
        await _seeder.SeedAsync(ct);
    }
}

public sealed class DataSeeder : IDataSeeder
{
    private readonly IUserRepository _users;
    private readonly IVolunteerRepository _volunteers;
    private readonly ICaseRepository _cases;
    private readonly IPasswordHasher _hasher;
    private readonly ITotpService _totp;
    private readonly IClock _clock;
    private readonly SeedOptions _options;
    private readonly ILogger<DataSeeder> _logger;

    public DataSeeder(IUserRepository users, IVolunteerRepository volunteers, ICaseRepository cases,
        IPasswordHasher hasher, ITotpService totp, IClock clock, IOptions<SeedOptions> options, ILogger<DataSeeder> logger)
    {
        _users = users;
        _volunteers = volunteers;
        _cases = cases;
        _hasher = hasher;
        _totp = totp;
        _clock = clock;
        _options = options.Value;
        _logger = logger;
    }

    public async Task SeedAsync(CancellationToken ct = default)
    {
        await SeedAdministratorAsync(ct);
        await SeedDemoAsync(ct);
    }

    private async Task SeedAdministratorAsync(CancellationToken ct)
    {
        if (await _users.AnyWithRoleAsync(UserRole.Administrator, ct))
        {
            return;
        }
        if (string.IsNullOrWhiteSpace(_options.AdminEmail) || string.IsNullOrWhiteSpace(_options.AdminPassword))
        {
            _logger.LogWarning(
                "Nuk ka administrator. Vendos Seed:AdminEmail dhe Seed:AdminPassword (User Secrets) për ta krijuar.");
            return;
        }

        Guard.Password(_options.AdminPassword);
        var admin = NewStaff(_options.AdminEmail!, "Administratori", "+383 44 000 000", UserRole.Administrator, _options.AdminPassword!);
        await _users.AddAsync(admin, ct);
        await _users.SaveChangesAsync(ct);
        LogTotp(admin);
    }

    private async Task SeedDemoAsync(CancellationToken ct)
    {
        if (string.IsNullOrWhiteSpace(_options.DemoPassword))
        {
            return;
        }
        if (await _users.GetByEmailAsync("koordinator@thetrace.demo", ct) != null)
        {
            return;
        }

        Guard.Password(_options.DemoPassword);
        var now = _clock.UtcNow;

        var coordinator = NewStaff("koordinator@thetrace.demo", "Koordinator Demo", "+383 44 000 001",
            UserRole.Coordinator, _options.DemoPassword!);
        await _users.AddAsync(coordinator, ct);

        // Vullnetarë demo (emra dhe numra FALSE)
        await _volunteers.AddAsync(NewVolunteer("arben@thetrace.demo", "Arben Demo", "+383 44 000 011", "Prishtinë",
            42.6629, 21.1655, new[] { 1, 8, 10 }, Array.Empty<(string, int?, int)>()), ct);
        await _volunteers.AddAsync(NewVolunteer("besa@thetrace.demo", "Besa Demo", "+383 44 000 012", "Prizren",
            42.2139, 20.7397, new[] { 2, 3, 12 },
            new[] { ("Zhytës i certifikuar", (int?)2, 400), ("Shpëtim në ujë", (int?)12, 400) }), ct);
        await _volunteers.AddAsync(NewVolunteer("dren@thetrace.demo", "Dren Demo", "+383 44 000 013", "Pejë",
            42.6593, 20.2887, new[] { 5, 6 },
            new[] { ("Operator droni", (int?)6, 300) }), ct);
        await _volunteers.AddAsync(NewVolunteer("lirije@thetrace.demo", "Lirije Demo", "+383 44 000 014", "Gjakovë",
            42.3803, 20.4308, new[] { 4, 7 },
            new[] { ("Ndihma e parë", (int?)7, 500) }), ct);

        // Një raport demo FALS që koordinatori mund ta verifikojë
        var demoCase = new RescueCase
        {
            Code = $"TR-{now.Year}-0001",
            Status = CaseStatus.Reported,
            ReporterName = "Raportues Demo",
            ReporterPhone = "+383 44 000 099",
            ReporterRelation = "Familjar",
            MissingPerson = new MissingPerson
            {
                FullName = "Person Demo",
                Age = 67,
                Gender = "Mashkull",
                Description = "Rast demo i krijuar nga seeder-i. Jakë blu, pantallona të errëta.",
                LastSeenAt = now.AddHours(-5),
                LastSeenPlace = "Parku i Gërmisë, Prishtinë",
                LastSeenLatitude = 42.6485,
                LastSeenLongitude = 21.2022
            },
            RequiredSkills = new List<CaseRequiredSkill>
            {
                new CaseRequiredSkill { SkillId = 8 },
                new CaseRequiredSkill { SkillId = 10 }
            },
            LogEntries = new List<OperationLogEntry>
            {
                new OperationLogEntry
                {
                    Timestamp = now,
                    AuthorName = "Sistemi",
                    Kind = LogKind.System,
                    Message = "Raport demo i krijuar nga seeder-i."
                }
            }
        };
        await _cases.AddAsync(demoCase, ct);

        await _users.SaveChangesAsync(ct);
        LogTotp(coordinator);
        _logger.LogInformation("U krijuan të dhënat DEMO (koordinator, 4 vullnetarë, 1 raport). Fjalëkalimi është Seed:DemoPassword.");
    }

    private User NewStaff(string email, string name, string phone, UserRole role, string password)
    {
        return new User
        {
            Email = email.Trim().ToLowerInvariant(),
            FullName = name,
            Phone = phone,
            Role = role,
            Status = AccountStatus.Active,
            PasswordHash = _hasher.Hash(password),
            TotpSecret = _totp.GenerateSecret(),
            CodeOfConductAcceptedAt = _clock.UtcNow
        };
    }

    private Volunteer NewVolunteer(string email, string name, string phone, string region, double lat, double lng,
        int[] skillIds, (string Title, int? SkillId, int DaysValid)[] certifications)
    {
        var now = _clock.UtcNow;
        var volunteer = new Volunteer
        {
            Email = email,
            FullName = name,
            Phone = phone,
            Role = UserRole.Volunteer,
            Status = AccountStatus.Active,
            PasswordHash = _hasher.Hash(_options.DemoPassword!),
            CodeOfConductAcceptedAt = now,
            Region = region,
            BaseLatitude = lat,
            BaseLongitude = lng,
            Availability = Availability.Available,
            ApplicationStatus = ApplicationStatus.Approved,
            Motivation = "Vullnetar demo.",
            ApplicationSubmittedAt = now.AddDays(-30),
            ReviewedAt = now.AddDays(-28),
            ReviewNote = "Miratuar (demo)."
        };
        foreach (var skillId in skillIds)
        {
            volunteer.Skills.Add(new VolunteerSkill { SkillId = skillId });
        }
        foreach (var cert in certifications)
        {
            volunteer.Certifications.Add(new Certification
            {
                Title = cert.Title,
                Issuer = "Institucion demo",
                SkillId = cert.SkillId,
                ExpiresOn = now.AddDays(cert.DaysValid)
            });
        }
        return volunteer;
    }

    private void LogTotp(User user)
    {
        // VETËM PËR ZHVILLIM: sekreti 2FA shfaqet një herë që ta shtosh në aplikacionin e autentifikimit.
        _logger.LogWarning("[DEV] 2FA për {Email}: sekreti={Secret} uri={Uri}",
            user.Email, user.TotpSecret, _totp.BuildOtpAuthUri(user.Email, user.TotpSecret!));
    }
}