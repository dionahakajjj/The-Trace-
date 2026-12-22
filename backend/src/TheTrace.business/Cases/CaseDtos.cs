using TheTrace.Business.Shared;

namespace TheTrace.Business.Cases;

// ============================================================================
// Moduli A · Rastet dhe Operacionet  (pronarja: Diona Hakaj)
// DTO-të e modulit. Presentation nuk e sheh kurrë entitetin e bazës së të dhënave.
// ============================================================================

public sealed record ReportMissingPersonRequest(
    string PersonFullName,
    int? PersonAge,
    string? PersonGender,
    string? Description,
    DateTime LastSeenAt,
    string LastSeenPlace,
    double LastSeenLatitude,
    double LastSeenLongitude,
    string ReporterName,
    string ReporterPhone,
    string? ReporterRelation,
    IReadOnlyList<int>? RequiredSkillIds,
    string? CaptchaToken);

public sealed record CaseReceiptDto(string Code, string Message);

public sealed record CaseSummaryDto(
    int Id, string Code, string Status, string Priority, string PersonName, int? PersonAge,
    string LastSeenPlace, DateTime ReportedAt, bool IsPublished);

public sealed record PersonDto(
    string FullName, int? Age, string Gender, string Description,
    DateTime LastSeenAt, string LastSeenPlace, double LastSeenLatitude, double LastSeenLongitude);

public sealed record SearchAreaDto(
    int Id, string Name, double CenterLatitude, double CenterLongitude, int RadiusMeters, string Status, string? Notes);

public sealed record LogEntryDto(int Id, DateTime Timestamp, string AuthorName, string Kind, string Message);

/// <summary>Pamja e plotë për stafin (koordinator/administrator). Çdo lexim audit-ohet.</summary>
public sealed record CaseDetailDto(
    int Id, string Code, string Status, string Priority,
    string ReporterName, string ReporterPhone, string ReporterRelation,
    bool IsPublished, string? PublicSummary,
    DateTime ReportedAt, DateTime? VerifiedAt, DateTime? OpenedAt, DateTime? ClosedAt,
    string? ClosureNote, string? RejectionReason,
    PersonDto Person,
    IReadOnlyList<SkillDto> RequiredSkills,
    IReadOnlyList<SearchAreaDto> Areas,
    IReadOnlyList<LogEntryDto> Log);

/// <summary>Ajo që sheh publiku. Pa telefon, pa vendndodhje të saktë, pa të dhëna të raportuesit.</summary>
public sealed record PublicCaseDto(
    string Code, string PersonName, int? PersonAge, string LastSeenPlace, string Summary,
    string Status, DateTime? PublishedAt);

/// <summary>Informacion minimal për modulin B (rregulli "duhet ta dish"): vendndodhje e përafërt, pa emra.</summary>
public sealed record CaseInfoDto(
    int CaseId, string Code, string Status, string Priority,
    double ApproxLatitude, double ApproxLongitude, IReadOnlyList<int> RequiredSkillIds);

/// <summary>Detajet e plota të misionit, vetëm për vullnetar me caktim aktiv.</summary>
public sealed record CaseMissionDto(
    int CaseId, string Code, string Status, string Priority,
    PersonDto Person, IReadOnlyList<SkillDto> RequiredSkills, IReadOnlyList<SearchAreaDto> Areas);

public sealed record AreaRequest(string Name, double CenterLatitude, double CenterLongitude, int RadiusMeters, string? Notes);


