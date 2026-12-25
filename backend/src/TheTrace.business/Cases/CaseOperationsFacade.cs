
using TheTrace.Business.Shared;

namespace TheTrace.Business.Cases;

// ============================================================================
// Moduli A · modeli FACADE
// Kontrollerët flasin vetëm me këtë ndërfaqe, jo me shërbimet e brendshme.
// ============================================================================

public interface ICaseOperationsFacade
{
    // Publike
    Task<CaseReceiptDto> ReportAsync(ReportMissingPersonRequest request, CancellationToken ct = default);
    Task<IReadOnlyList<PublicCaseDto>> ListPublicAsync(CancellationToken ct = default);
    Task<PublicCaseDto> GetPublicAsync(string code, CancellationToken ct = default);

    // Staf
    Task<IReadOnlyList<CaseSummaryDto>> ListAsync(string? status, ActorContext actor, CancellationToken ct = default);
    Task<CaseDetailDto> GetDetailAsync(int caseId, ActorContext actor, CancellationToken ct = default);
    Task<CaseSummaryDto> VerifyAsync(int caseId, ActorContext actor, CancellationToken ct = default);
    Task<CaseSummaryDto> RejectAsync(int caseId, string reason, ActorContext actor, CancellationToken ct = default);
    Task<CaseSummaryDto> ActivateAsync(int caseId, ActorContext actor, CancellationToken ct = default);
    Task<CaseSummaryDto> SuspendAsync(int caseId, string reason, ActorContext actor, CancellationToken ct = default);
    Task<CaseSummaryDto> CloseAsync(int caseId, string note, ActorContext actor, CancellationToken ct = default);
    Task<PublicCaseDto> PublishAsync(int caseId, string summary, ActorContext actor, CancellationToken ct = default);
    Task UnpublishAsync(int caseId, ActorContext actor, CancellationToken ct = default);
    Task<SearchAreaDto> AddAreaAsync(int caseId, AreaRequest request, ActorContext actor, CancellationToken ct = default);
    Task<SearchAreaDto> SetAreaStatusAsync(int areaId, string status, ActorContext actor, CancellationToken ct = default);
    Task<LogEntryDto> AddNoteAsync(int caseId, string message, ActorContext actor, CancellationToken ct = default);
}

public sealed class CaseOperationsFacade : ICaseOperationsFacade
{
    private readonly CaseIntakeService _intake;
    private readonly CaseLifecycleService _lifecycle;
    private readonly SearchAreaService _areas;
    private readonly OperationLogService _log;
    private readonly CasePublicationService _publication;
    private readonly ICaseReadService _read;

    public CaseOperationsFacade(CaseIntakeService intake, CaseLifecycleService lifecycle, SearchAreaService areas,
        OperationLogService log, CasePublicationService publication, ICaseReadService read)
    {
        _intake = intake;
        _lifecycle = lifecycle;
        _areas = areas;
        _log = log;
        _publication = publication;
        _read = read;
    }

    public Task<CaseReceiptDto> ReportAsync(ReportMissingPersonRequest request, CancellationToken ct = default) =>
        _intake.ReportAsync(request, ct);

    public Task<IReadOnlyList<PublicCaseDto>> ListPublicAsync(CancellationToken ct = default) =>
        _publication.ListPublicAsync(ct);

    public Task<PublicCaseDto> GetPublicAsync(string code, CancellationToken ct = default) =>
        _publication.GetPublicAsync(code, ct);

    public Task<IReadOnlyList<CaseSummaryDto>> ListAsync(string? status, ActorContext actor, CancellationToken ct = default) =>
        _read.ListAsync(status, actor, ct);

    public Task<CaseDetailDto> GetDetailAsync(int caseId, ActorContext actor, CancellationToken ct = default) =>
        _read.GetDetailAsync(caseId, actor, ct);

    public Task<CaseSummaryDto> VerifyAsync(int caseId, ActorContext actor, CancellationToken ct = default) =>
        _intake.VerifyAsync(caseId, actor, ct);

    public Task<CaseSummaryDto> RejectAsync(int caseId, string reason, ActorContext actor, CancellationToken ct = default) =>
        _intake.RejectAsync(caseId, reason, actor, ct);

    public Task<CaseSummaryDto> ActivateAsync(int caseId, ActorContext actor, CancellationToken ct = default) =>
        _lifecycle.ActivateAsync(caseId, actor, ct);

    public Task<CaseSummaryDto> SuspendAsync(int caseId, string reason, ActorContext actor, CancellationToken ct = default) =>
        _lifecycle.SuspendAsync(caseId, reason, actor, ct);

    public Task<CaseSummaryDto> CloseAsync(int caseId, string note, ActorContext actor, CancellationToken ct = default) =>
        _lifecycle.CloseAsync(caseId, note, actor, ct);

    public Task<PublicCaseDto> PublishAsync(int caseId, string summary, ActorContext actor, CancellationToken ct = default) =>
        _publication.PublishAsync(caseId, summary, actor, ct);

    public Task UnpublishAsync(int caseId, ActorContext actor, CancellationToken ct = default) =>
        _publication.UnpublishAsync(caseId, actor, ct);

    public Task<SearchAreaDto> AddAreaAsync(int caseId, AreaRequest request, ActorContext actor, CancellationToken ct = default) =>
        _areas.AddAsync(caseId, request, actor, ct);

    public Task<SearchAreaDto> SetAreaStatusAsync(int areaId, string status, ActorContext actor, CancellationToken ct = default) =>
        _areas.SetStatusAsync(areaId, status, actor, ct);

    public Task<LogEntryDto> AddNoteAsync(int caseId, string message, ActorContext actor, CancellationToken ct = default) =>
        _log.AddNoteAsync(caseId, message, actor, ct);
}