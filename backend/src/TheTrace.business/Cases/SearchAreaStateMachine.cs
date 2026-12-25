
using TheTrace.Business.Shared;
using TheTrace.Data.Cases;

namespace TheTrace.Business.Cases;

// Makina e gjendjeve për zonat e kërkimit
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
