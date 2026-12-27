using Microsoft.Extensions.DependencyInjection;
using TheTrace.Business.Cases.Events;
using TheTrace.Business.Shared;

namespace TheTrace.Business.Volunteers;

/// <summary>
/// Moduli B · abonenti i modelit Observer. Reagon ndaj ngjarjeve të rasteve pa e njohur moduli A.
/// Publisher-i është singleton, ndërsa shërbimet janë scoped; prandaj krijohet scope për çdo ngjarje.
/// </summary>
public sealed class MobilizationCaseObserver : ICaseEventObserver
{
    private readonly IServiceScopeFactory _scopeFactory;

    public MobilizationCaseObserver(IServiceScopeFactory scopeFactory) => _scopeFactory = scopeFactory;

    public async Task OnCaseEventAsync(CaseEvent caseEvent, CancellationToken ct = default)
    {
        ArgumentNullException.ThrowIfNull(caseEvent);

        using var scope = _scopeFactory.CreateScope();
        var mobilization = scope.ServiceProvider.GetRequiredService<IMobilizationService>();
        var missions = scope.ServiceProvider.GetRequiredService<IMissionService>();

        switch (caseEvent.Type)
        {
            case CaseEventType.CaseActivated:
                await mobilization.CreateInvitationsForCaseAsync(caseEvent.CaseId, ActorContext.System, ct);
                break;
            case CaseEventType.CaseSuspended:
                await mobilization.CancelPendingForCaseAsync(caseEvent.CaseId, ct);
                break;
            case CaseEventType.CaseClosed:
                await mobilization.CancelPendingForCaseAsync(caseEvent.CaseId, ct);
                await missions.EndAssignmentsForCaseAsync(caseEvent.CaseId, ct);
                break;
            default:
                break;
        }
    }
}
