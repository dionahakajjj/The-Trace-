using TheTrace.Business.Shared;
using TheTrace.Data.Volunteers;

namespace TheTrace.Business.Volunteers;

// ============================================================================
// Moduli B · makinat e gjendjeve (klasa të pastra)
// ============================================================================

public static class ApplicationStateMachine
{
    private static readonly Dictionary<ApplicationStatus, ApplicationStatus[]> Allowed =
        new Dictionary<ApplicationStatus, ApplicationStatus[]>
        {
            [ApplicationStatus.Submitted] = new[] { ApplicationStatus.UnderReview, ApplicationStatus.Rejected },
            [ApplicationStatus.UnderReview] = new[] { ApplicationStatus.Approved, ApplicationStatus.Rejected },
            [ApplicationStatus.Approved] = Array.Empty<ApplicationStatus>(),
            [ApplicationStatus.Rejected] = Array.Empty<ApplicationStatus>()
        };

    public static bool CanTransition(ApplicationStatus from, ApplicationStatus to) =>
        Allowed.TryGetValue(from, out var targets) && targets.Contains(to);

    public static void EnsureTransition(ApplicationStatus from, ApplicationStatus to)
    {
        if (!CanTransition(from, to))
        {
            throw new BusinessRuleException($"Kalimi i aplikimit nga \"{from}\" në \"{to}\" nuk lejohet.");
        }
    }
}

public static class InvitationStateMachine
{
    private static readonly Dictionary<InvitationStatus, InvitationStatus[]> Allowed =
        new Dictionary<InvitationStatus, InvitationStatus[]>
        {
            [InvitationStatus.Pending] = new[]
            {
                InvitationStatus.Accepted, InvitationStatus.Declined,
                InvitationStatus.Expired, InvitationStatus.Cancelled
            },
            [InvitationStatus.Accepted] = new[] { InvitationStatus.Cancelled },
            [InvitationStatus.Declined] = Array.Empty<InvitationStatus>(),
            [InvitationStatus.Expired] = Array.Empty<InvitationStatus>(),
            [InvitationStatus.Cancelled] = Array.Empty<InvitationStatus>()
        };

    public static bool CanTransition(InvitationStatus from, InvitationStatus to) =>
        Allowed.TryGetValue(from, out var targets) && targets.Contains(to);

    public static void EnsureTransition(InvitationStatus from, InvitationStatus to)
    {
        if (!CanTransition(from, to))
        {
            throw new BusinessRuleException($"Kalimi i ftesës nga \"{from}\" në \"{to}\" nuk lejohet.");
        }
    }
}
