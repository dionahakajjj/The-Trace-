
using TheTrace.Data.Shared;

namespace TheTrace.Data.Cases;

// ============================================================================
// Moduli A · Rastet dhe Operacionet  (pronarja: Diona Hakaj)
// ============================================================================

public enum CaseStatus
{
    Reported = 0,
    Verified = 1,
    Rejected = 2,
    Active = 3,
    Suspended = 4,
    Closed = 5
}

public enum CasePriority
{
    Normal = 0,
    High = 1,
    Critical = 2
}

public enum AreaStatus
{
    Planned = 0,
    InProgress = 1,
    Searched = 2
}

public enum LogKind
{
    Note = 0,
    StatusChange = 1,
    Area = 2,
    System = 3
}

/// <summary>Koncepti "Case" (në kod RescueCase, sepse "case" është fjalë e rezervuar në C#).</summary>
public class RescueCase : BaseEntity
{
    public string Code { get; set; } = "";
    public CaseStatus Status { get; set; } = CaseStatus.Reported;
    public CasePriority Priority { get; set; } = CasePriority.Normal;

    public string ReporterName { get; set; } = "";
    public string ReporterPhone { get; set; } = "";
    public string ReporterRelation { get; set; } = "";

    public bool IsPublished { get; set; }
    public string? PublicSummary { get; set; }
    public DateTime? PublishedAt { get; set; }

    public int? VerifiedByUserId { get; set; }
    public DateTime? VerifiedAt { get; set; }
    public DateTime? OpenedAt { get; set; }
    public DateTime? ClosedAt { get; set; }
    public string? ClosureNote { get; set; }
    public string? RejectionReason { get; set; }

    public MissingPerson MissingPerson { get; set; } = null!;
    public List<SearchArea> SearchAreas { get; set; } = new();
    public List<OperationLogEntry> LogEntries { get; set; } = new();
    public List<CaseRequiredSkill> RequiredSkills { get; set; } = new();
}

public class MissingPerson : BaseEntity
{
    public int RescueCaseId { get; set; }
    public string FullName { get; set; } = "";
    public int? Age { get; set; }
    public string Gender { get; set; } = "";
    public string Description { get; set; } = "";
    public DateTime LastSeenAt { get; set; }
    public string LastSeenPlace { get; set; } = "";
    public double LastSeenLatitude { get; set; }
    public double LastSeenLongitude { get; set; }
}

public class SearchArea : BaseEntity
{
    public int RescueCaseId { get; set; }
    public string Name { get; set; } = "";
    public double CenterLatitude { get; set; }
    public double CenterLongitude { get; set; }
    public int RadiusMeters { get; set; }
    public AreaStatus Status { get; set; } = AreaStatus.Planned;
    public string? Notes { get; set; }
}

public class OperationLogEntry : BaseEntity
{
    public int RescueCaseId { get; set; }
    public DateTime Timestamp { get; set; }
    public int? AuthorUserId { get; set; }
    public string AuthorName { get; set; } = "";
    public LogKind Kind { get; set; } = LogKind.Note;
    public string Message { get; set; } = "";
}

/// <summary>Lidhja Case – Skill (rasti kërkon aftësi). Ruan vetëm id-në e aftësisë, që moduli A të mos varet nga moduli B.</summary>
public class CaseRequiredSkill
{
    public int RescueCaseId { get; set; }
    public int SkillId { get; set; }
}



