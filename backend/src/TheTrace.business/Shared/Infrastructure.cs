using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using TheTrace.Data.Shared;

namespace TheTrace.Business.Shared;

// ============================================================================
// Të përbashkëta · email (dev outbox), audit, katalogu i aftësive, CAPTCHA
// ============================================================================

public interface IEmailSender
{
    Task SendAsync(string to, string subject, string body, CancellationToken ct = default);
}

public sealed class EmailOptions
{
    public string OutboxDirectory { get; set; } = "dev-outbox";
}

/// <summary>
/// Zbatim për zhvillim: emaili nuk dërgohet, por shkruhet në një skedar dhe në log.
/// Linku i aktivizimit gjendet në folderin dev-outbox.
/// </summary>
public sealed class DevOutboxEmailSender : IEmailSender
{
    private readonly EmailOptions _options;
    private readonly ILogger<DevOutboxEmailSender> _logger;
    private readonly IClock _clock;

    public DevOutboxEmailSender(IOptions<EmailOptions> options, ILogger<DevOutboxEmailSender> logger, IClock clock)
    {
        _options = options.Value;
        _logger = logger;
        _clock = clock;
    }

    public async Task SendAsync(string to, string subject, string body, CancellationToken ct = default)
    {
        Directory.CreateDirectory(_options.OutboxDirectory);
        var safeName = new string(to.Select(ch => char.IsLetterOrDigit(ch) || ch == '.' || ch == '-' ? ch : '_').ToArray());
        var fileName = $"{_clock.UtcNow:yyyyMMdd-HHmmss-fff}-{safeName}.txt";
        var path = Path.Combine(_options.OutboxDirectory, fileName);
        var content = $"Për: {to}{Environment.NewLine}Subjekti: {subject}{Environment.NewLine}{Environment.NewLine}{body}";
        await File.WriteAllTextAsync(path, content, ct);
        _logger.LogInformation("[DEV OUTBOX] Email për {To} u shkrua te {Path}", to, path);
    }
}

public interface IAuditLogger
{
    Task LogAsync(ActorContext? actor, string action, string entityType, string? entityId = null,
        string? details = null, CancellationToken ct = default);
}

public sealed class AuditLogger : IAuditLogger
{
    private readonly IAuditRepository _repository;
    private readonly IClock _clock;

    public AuditLogger(IAuditRepository repository, IClock clock)
    {
        _repository = repository;
        _clock = clock;
    }

    public async Task LogAsync(ActorContext? actor, string action, string entityType, string? entityId = null,
        string? details = null, CancellationToken ct = default)
    {
        var entry = new AuditLogEntry
        {
            Timestamp = _clock.UtcNow,
            ActorUserId = actor != null && actor.UserId > 0 ? actor.UserId : null,
            ActorName = actor?.Name ?? "Anonim",
            Action = action,
            EntityType = entityType,
            EntityId = entityId,
            Details = details != null && details.Length > 2000 ? details.Substring(0, 2000) : details
        };
        await _repository.AddAsync(entry, ct);
        await _repository.SaveChangesAsync(ct);
    }
}

public sealed record AuditEntryDto(int Id, DateTime Timestamp, string ActorName, string Action, string EntityType,
    string? EntityId, string? Details);

public interface IAuditQueryService
{
    Task<IReadOnlyList<AuditEntryDto>> ListRecentAsync(ActorContext actor, int count, CancellationToken ct = default);
}

public sealed class AuditQueryService : IAuditQueryService
{
    private readonly IAuditRepository _repository;

    public AuditQueryService(IAuditRepository repository) => _repository = repository;

    public async Task<IReadOnlyList<AuditEntryDto>> ListRecentAsync(ActorContext actor, int count, CancellationToken ct = default)
    {
        Guard.Administrator(actor);
        var take = Math.Clamp(count, 1, 500);
        var entries = await _repository.ListRecentAsync(take, ct);
        return entries
            .Select(a => new AuditEntryDto(a.Id, a.Timestamp, a.ActorName, a.Action, a.EntityType, a.EntityId, a.Details))
            .ToList();
    }
}

public sealed record SkillDto(int Id, string Name, string Category, bool RequiresCertification);

public interface ISkillCatalogService
{
    Task<IReadOnlyList<SkillDto>> ListAsync(CancellationToken ct = default);
    Task<IReadOnlyList<SkillDto>> GetByIdsAsync(IEnumerable<int> ids, CancellationToken ct = default);

    /// <summary>Hedh InvalidInputException nëse ndonjë id nuk ekziston në katalog.</summary>
    Task EnsureAllExistAsync(IEnumerable<int> ids, CancellationToken ct = default);
}

public sealed class SkillCatalogService : ISkillCatalogService
{
    private readonly ISkillRepository _skills;

    public SkillCatalogService(ISkillRepository skills) => _skills = skills;

    public async Task<IReadOnlyList<SkillDto>> ListAsync(CancellationToken ct = default) =>
        (await _skills.ListAsync(ct)).Select(ToDto).ToList();

    public async Task<IReadOnlyList<SkillDto>> GetByIdsAsync(IEnumerable<int> ids, CancellationToken ct = default) =>
        (await _skills.GetByIdsAsync(ids, ct)).Select(ToDto).ToList();

    public async Task EnsureAllExistAsync(IEnumerable<int> ids, CancellationToken ct = default)
    {
        var wanted = ids.Distinct().ToList();
        if (wanted.Count == 0)
        {
            return;
        }
        var found = await _skills.GetByIdsAsync(wanted, ct);
        if (found.Count != wanted.Count)
        {
            throw new InvalidInputException("Një ose më shumë aftësi nuk ekzistojnë në katalog.");
        }
    }

    private static SkillDto ToDto(Skill s) => new SkillDto(s.Id, s.Name, s.Category, s.RequiresCertification);
}

/// <summary>Ndërfaqe e gatshme për CAPTCHA reale. Në prototip pranon çdo kërkesë.</summary>
public interface ICaptchaVerifier
{
    Task<bool> VerifyAsync(string? token, CancellationToken ct = default);
}

public sealed class NoOpCaptchaVerifier : ICaptchaVerifier
{
    public Task<bool> VerifyAsync(string? token, CancellationToken ct = default) => Task.FromResult(true);
}