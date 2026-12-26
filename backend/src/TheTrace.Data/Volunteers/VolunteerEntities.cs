using TheTrace.Data.Shared;

namespace TheTrace.Data.Volunteers;

// ============================================================================
// Moduli B · Vullnetarët dhe Mobilizimi  (pronarja: Eliza Halili)
// ============================================================================

public enum ApplicationStatus
{
    Submitted = 0,
    UnderReview = 1,
    Approved = 2,
    Rejected = 3
}

public enum Availability
{
    Available = 0,
    Unavailable = 1,
    OnMission = 2
}

public enum InvitationStatus
{
    Pending = 0,
    Accepted = 1,
    Declined = 2,
    Expired = 3,
    Cancelled = 4
}

/// <summary>Koncepti "Volunteer": lloj i User (trashëgimi, EF: TPT).</summary>
public class Volunteer : User
{
    public string Region { get; set; } = "";
    public double? BaseLatitude { get; set; }
    public double? BaseLongitude { get; set; }
    public Availability Availability { get; set; } = Availability.Available;

    public ApplicationStatus ApplicationStatus { get; set; } = ApplicationStatus.Submitted;
    public string Motivation { get; set; } = "";
    public DateTime ApplicationSubmittedAt { get; set; }
    public int? ReviewedByUserId { get; set; }
    public DateTime? ReviewedAt { get; set; }
    public string? ReviewNote { get; set; }

    public List<VolunteerSkill> Skills { get; set; } = new();
    public List<Certification> Certifications { get; set; } = new();
}

public class VolunteerSkill
{
    public int VolunteerId { get; set; }
    public int SkillId { get; set; }
    public Skill Skill { get; set; } = null!;
}

public class Certification : BaseEntity
{
    public int VolunteerId { get; set; }
    public string Title { get; set; } = "";
    public string Issuer { get; set; } = "";
    public DateTime ExpiresOn { get; set; }

    /// <summary>Aftësia që e vërteton kjo certifikatë (opsionale).</summary>
    public int? SkillId { get; set; }
}

public class Invitation : BaseEntity
{
    public int RescueCaseId { get; set; }
    public int VolunteerId { get; set; }
    public Volunteer Volunteer { get; set; } = null!;
    public InvitationStatus Status { get; set; } = InvitationStatus.Pending;
    public double MatchScore { get; set; }
    public string MatchReason { get; set; } = "";
    public DateTime SentAt { get; set; }
    public DateTime ExpiresAt { get; set; }
    public DateTime? RespondedAt { get; set; }
    public Assignment? Assignment { get; set; }
}

public class Assignment : BaseEntity
{
    public int InvitationId { get; set; }
    public Invitation Invitation { get; set; } = null!;
    public int RescueCaseId { get; set; }
    public int VolunteerId { get; set; }
    public Volunteer Volunteer { get; set; } = null!;
    public DateTime StartedAt { get; set; }
    public DateTime? EndedAt { get; set; }
    public bool ShareLocation { get; set; }
    public double? LastLatitude { get; set; }
    public double? LastLongitude { get; set; }
    public DateTime? LastLocationAt { get; set; }
}
