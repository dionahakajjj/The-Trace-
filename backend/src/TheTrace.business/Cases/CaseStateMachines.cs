using TheTrace.Business.Shared;
using TheTrace.Data.Cases;

namespace TheTrace.Business.Cases;

// ============================================================================
// Moduli A · makinat e gjendjeve (klasa të pastra, pa varësi nga baza e të dhënave)
// ============================================================================

public static class CaseStateMachine
{
    private static readonly Dictionary<CaseStatus, CaseStatus[]> Allowed = new Dictionary<CaseStatus, CaseStatus[]>
    {
        [CaseStatus.Reported] = new[] { CaseStatus.Verified, CaseStatus.Rejected },
        [CaseStatus.Verified] = new[] { CaseStatus.Active, CaseStatus.Closed },
        [CaseStatus.Active] = new[] { CaseStatus.Suspended, CaseStatus.Closed },
        [CaseStatus.Suspended] = new[] { CaseStatus.Active, CaseStatus.Closed },
        [CaseStatus.Rejected] = Array.Empty<CaseStatus>(),
        [CaseStatus.Closed] = Array.Empty<CaseStatus>()
    };

    public static bool CanTransition(CaseStatus from, CaseStatus to) =>
        Allowed.TryGetValue(from, out var targets) && targets.Contains(to);

    public static void EnsureTransition(CaseStatus from, CaseStatus to)
    {
        if (!CanTransition(from, to))
        {
            throw new BusinessRuleException($"Kalimi i rastit nga \"{from}\" në \"{to}\" nuk lejohet.");
        }
    }
}

public static class SearchAreaStateMachine
{
    private static readonly Dictionary<AreaStatus, AreaStatus[]> Allowed = new Dictionary<AreaStatus, AreaStatus[]>
    {
        [AreaStatus.Planned] = new[] { AreaStatus.InProgress },
        [AreaStatus.InProgress] = new[] { AreaStatus.Searched, AreaStatus.Planned },
        [AreaStatus.Searched] = Array.Empty<AreaStatus>()
    };

    public static bool CanTransition(AreaStatus from, AreaStatus to) =>
        Allowed.TryGetValue(from, out var targets) && targets.Contains(to);

    public static void EnsureTransition(AreaStatus from, AreaStatus to)
    {
        if (!CanTransition(from, to))
        {
            throw new BusinessRuleException($"Kalimi i zonës nga \"{from}\" në \"{to}\" nuk lejohet.");
        }
    }
}
