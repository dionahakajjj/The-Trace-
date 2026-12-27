using TheTrace.Business.Shared;

namespace TheTrace.Business.Volunteers;

// ============================================================================
// Moduli B · Vullnetarët dhe Mobilizimi  (pronarja: Eliza Halili)
// DTO-të e modulit.
// ============================================================================

public sealed record VolunteerApplicationRequest(
    string FullName,
    string Email,
    string Phone,
    string Region,
    double? BaseLatitude,
    double? BaseLongitude,
    IReadOnlyList<int>? SkillIds,
    string? Motivation,
    bool AcceptCodeOfConduct,
    string? CaptchaToken);

public sealed record ApplicationReceiptDto(string Message);

public sealed record ApplicationDto(
    int VolunteerId, string FullName, string Email, string Phone, string Region, string Status,
    DateTime SubmittedAt, string Motivation, IReadOnlyList<string> Skills, string? ReviewNote);

public sealed record CertificationDto(int Id, string Title, string Issuer, DateTime ExpiresOn, int? SkillId, bool IsValid);

public sealed record CertificationRequest(string Title, string? Issuer, DateTime ExpiresOn, int? SkillId);

public sealed record VolunteerProfileDto(
    int Id, string FullName, string Email, string Phone, string Region,
    double? BaseLatitude, double? BaseLongitude, string Availability, string AccountStatus,
    IReadOnlyList<SkillDto> Skills, IReadOnlyList<CertificationDto> Certifications);

public sealed record UpdateProfileRequest(
    string FullName, string Phone, string Region, double? BaseLatitude, double? BaseLongitude);

public sealed record SetSkillsRequest(IReadOnlyList<int> SkillIds);

public sealed record SetAvailabilityRequest(string Availability);

public sealed record VolunteerSummaryDto(
    int Id, string FullName, string Phone, string Region, string Availability,
    string AccountStatus, string ApplicationStatus, IReadOnlyList<string> Skills);

/// <summary>
/// Ftesa ashtu siç e sheh vullnetari PARA pranimit: vetëm minimumi (rregulli "duhet ta dish").
/// Pa emra, pa foto, pa vendndodhje të saktë.
/// </summary>
public sealed record InvitationDto(
    int Id, int CaseId, string CaseCode, string Status, double MatchScore, string MatchReason,
    DateTime SentAt, DateTime ExpiresAt, DateTime? RespondedAt,
    double ApproxLatitude, double ApproxLongitude, IReadOnlyList<string> RequiredSkills);

public sealed record CaseInvitationDto(
    int Id, int VolunteerId, string VolunteerName, string Status, double MatchScore, string MatchReason,
    DateTime SentAt, DateTime ExpiresAt, DateTime? RespondedAt);

public sealed record RespondRequest(bool Accept);
public sealed record ManualInviteRequest(int VolunteerId);
public sealed record LocationRequest(double Latitude, double Longitude);

public sealed record MissionSummaryDto(int CaseId, string CaseCode, DateTime StartedAt, bool ShareLocation);

public sealed record TeamMemberDto(
    int VolunteerId, string Name, string Phone, DateTime StartedAt, DateTime? EndedAt,
    bool SharesLocation, double? Latitude, double? Longitude, DateTime? LastLocationAt);
