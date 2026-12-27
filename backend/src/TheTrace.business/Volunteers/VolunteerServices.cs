using Microsoft.Extensions.Options;
using TheTrace.Business.Cases;
using TheTrace.Business.Shared;
using TheTrace.Business.Volunteers.Matching;
using TheTrace.Data.Cases;
using TheTrace.Data.Shared;
using TheTrace.Data.Volunteers;

namespace TheTrace.Business.Volunteers;

// ============================================================================
// Moduli B · Vullnetarët dhe Mobilizimi  (pronarja: Eliza Halili)
// Shërbimet e biznesit. Nuk përdorin asnjë klasë të Presentation.
// ============================================================================

internal static class VolunteerMapper
{
    public static CertificationDto ToDto(Certification c, DateTime now) =>
        new CertificationDto(c.Id, c.Title, c.Issuer, c.ExpiresOn, c.SkillId, c.ExpiresOn.Date >= now.Date);

    public static SkillDto ToDto(Skill s) => new SkillDto(s.Id, s.Name, s.Category, s.RequiresCertification);

    public static VolunteerProfileDto ToProfile(Volunteer v, DateTime now) =>
        new VolunteerProfileDto(
            v.Id, v.FullName, v.Email, v.Phone, v.Region, v.BaseLatitude, v.BaseLongitude,
            v.Availability.ToString(), v.Status.ToString(),
            v.Skills.Select(s => ToDto(s.Skill)).OrderBy(s => s.Name).ToList(),
            v.Certifications.Select(c => ToDto(c, now)).OrderBy(c => c.ExpiresOn).ToList());

    public static VolunteerSummaryDto ToSummary(Volunteer v) =>
        new VolunteerSummaryDto(
            v.Id, v.FullName, v.Phone, v.Region, v.Availability.ToString(), v.Status.ToString(),
            v.ApplicationStatus.ToString(), v.Skills.Select(s => s.Skill.Name).OrderBy(n => n).ToList());

    public static ApplicationDto ToApplication(Volunteer v) =>
        new ApplicationDto(
            v.Id, v.FullName, v.Email, v.Phone, v.Region, v.ApplicationStatus.ToString(),
            v.ApplicationSubmittedAt, v.Motivation, v.Skills.Select(s => s.Skill.Name).OrderBy(n => n).ToList(),
            v.ReviewNote);
}

// ----------------------------------------------------------------------------
// Aplikimi dhe vetting-u
// ----------------------------------------------------------------------------

public interface IVolunteerApplicationService
{
    Task<ApplicationReceiptDto> SubmitAsync(VolunteerApplicationRequest request, CancellationToken ct = default);
    Task<IReadOnlyList<ApplicationDto>> ListAsync(string? status, ActorContext actor, CancellationToken ct = default);
    Task<ApplicationDto> StartReviewAsync(int volunteerId, ActorContext actor, CancellationToken ct = default);
    Task<ApplicationDto> ApproveAsync(int volunteerId, string? note, ActorContext actor, CancellationToken ct = default);
    Task<ApplicationDto> RejectAsync(int volunteerId, string reason, ActorContext actor, CancellationToken ct = default);
}

public sealed class VolunteerApplicationService : IVolunteerApplicationService
{
    private const string Receipt =
        "Aplikimi u pranua. Stafi i shoqatës do ta shqyrtojë dhe, nëse miratohet, do të merrni një email me link aktivizimi.";

    private readonly IVolunteerRepository _volunteers;
    private readonly IUserRepository _users;
    private readonly ISkillCatalogService _skills;
    private readonly IAuthService _auth;
    private readonly IAuditLogger _audit;
    private readonly ICaptchaVerifier _captcha;
    private readonly IClock _clock;

    public VolunteerApplicationService(IVolunteerRepository volunteers, IUserRepository users,
        ISkillCatalogService skills, IAuthService auth, IAuditLogger audit, ICaptchaVerifier captcha, IClock clock)
    {
        _volunteers = volunteers;
        _users = users;
        _skills = skills;
        _auth = auth;
        _audit = audit;
        _captcha = captcha;
        _clock = clock;
    }

    public async Task<ApplicationReceiptDto> SubmitAsync(VolunteerApplicationRequest request, CancellationToken ct = default)
    {
        ArgumentNullException.ThrowIfNull(request);

        if (!await _captcha.VerifyAsync(request.CaptchaToken, ct))
        {
            throw new InvalidInputException("Verifikimi anti-robot dështoi.");
        }
        if (!request.AcceptCodeOfConduct)
        {
            throw new InvalidInputException("Duhet të pranoni kodin e sjelljes për të aplikuar.");
        }

        var fullName = Guard.Required(request.FullName, "emri", 150);
        var email = Guard.Email(request.Email);
        var phone = Guard.Phone(request.Phone);
        var region = Guard.Required(request.Region, "regjioni", 100);
        var motivation = Guard.Optional(request.Motivation, "motivimi", 1500) ?? "";

        if (request.BaseLatitude.HasValue != request.BaseLongitude.HasValue)
        {
            throw new InvalidInputException("Vendndodhja bazë kërkon edhe gjerësinë edhe gjatësinë.");
        }
        if (request.BaseLatitude.HasValue)
        {
            Guard.Latitude(request.BaseLatitude.Value);
            Guard.Longitude(request.BaseLongitude!.Value);
        }

        var skillIds = (request.SkillIds ?? Array.Empty<int>()).Distinct().ToList();
        await _skills.EnsureAllExistAsync(skillIds, ct);

        // Përgjigje identike nëse emaili ekziston, që mos të zbulohet kush ka llogari.
        if (await _users.GetByEmailAsync(email, ct) != null)
        {
            return new ApplicationReceiptDto(Receipt);
        }

        var now = _clock.UtcNow;
        var volunteer = new Volunteer
        {
            Email = email,
            FullName = fullName,
            Phone = phone,
            Role = UserRole.Volunteer,
            Status = AccountStatus.Pending,
            Region = region,
            BaseLatitude = request.BaseLatitude,
            BaseLongitude = request.BaseLongitude,
            Motivation = motivation,
            ApplicationStatus = ApplicationStatus.Submitted,
            ApplicationSubmittedAt = now,
            CodeOfConductAcceptedAt = now,
            CreatedAt = now,
            Skills = skillIds.Select(id => new VolunteerSkill { SkillId = id }).ToList()
        };

        await _volunteers.AddAsync(volunteer, ct);
        await _volunteers.SaveChangesAsync(ct);
        await _audit.LogAsync(null, "VolunteerApplied", "Volunteer", volunteer.Id.ToString(), null, ct);
        return new ApplicationReceiptDto(Receipt);
    }

    public async Task<IReadOnlyList<ApplicationDto>> ListAsync(string? status, ActorContext actor, CancellationToken ct = default)
    {
        Guard.Staff(actor);
        ApplicationStatus? filter = string.IsNullOrWhiteSpace(status)
            ? null
            : Guard.ParseEnum<ApplicationStatus>(status, "statusi");
        var list = await _volunteers.ListAsync(filter, ct);
        return list.Select(VolunteerMapper.ToApplication).ToList();
    }

    public async Task<ApplicationDto> StartReviewAsync(int volunteerId, ActorContext actor, CancellationToken ct = default)
    {
        Guard.Staff(actor);
        var v = await LoadAsync(volunteerId, ct);
        ApplicationStateMachine.EnsureTransition(v.ApplicationStatus, ApplicationStatus.UnderReview);
        v.ApplicationStatus = ApplicationStatus.UnderReview;
        v.ReviewedByUserId = actor.UserId;
        await _volunteers.SaveChangesAsync(ct);
        await _audit.LogAsync(actor, "ApplicationReviewStarted", "Volunteer", v.Id.ToString(), null, ct);
        return VolunteerMapper.ToApplication(v);
    }

    public async Task<ApplicationDto> ApproveAsync(int volunteerId, string? note, ActorContext actor, CancellationToken ct = default)
    {
        Guard.Staff(actor);
        var v = await LoadAsync(volunteerId, ct);
        ApplicationStateMachine.EnsureTransition(v.ApplicationStatus, ApplicationStatus.Approved);

        v.ApplicationStatus = ApplicationStatus.Approved;
        v.ReviewedByUserId = actor.UserId;
        v.ReviewedAt = _clock.UtcNow;
        v.ReviewNote = Guard.Optional(note, "shënimi", 500);
        await _volunteers.SaveChangesAsync(ct);

        // Llogaria hapet vetëm pas miratimit njerëzor; vullnetari merr link njëpërdorimsh.
        await _auth.IssueActivationAsync(v.Id, ct);
        await _audit.LogAsync(actor, "ApplicationApproved", "Volunteer", v.Id.ToString(), null, ct);
        return VolunteerMapper.ToApplication(v);
    }

    public async Task<ApplicationDto> RejectAsync(int volunteerId, string reason, ActorContext actor, CancellationToken ct = default)
    {
        Guard.Staff(actor);
        var text = Guard.Required(reason, "arsyeja", 500);
        var v = await LoadAsync(volunteerId, ct);
        ApplicationStateMachine.EnsureTransition(v.ApplicationStatus, ApplicationStatus.Rejected);

        v.ApplicationStatus = ApplicationStatus.Rejected;
        v.Status = AccountStatus.Revoked;
        v.ReviewedByUserId = actor.UserId;
        v.ReviewedAt = _clock.UtcNow;
        v.ReviewNote = text;
        await _volunteers.SaveChangesAsync(ct);
        await _audit.LogAsync(actor, "ApplicationRejected", "Volunteer", v.Id.ToString(), text, ct);
        return VolunteerMapper.ToApplication(v);
    }

    private async Task<Volunteer> LoadAsync(int id, CancellationToken ct) =>
        await _volunteers.GetByIdAsync(id, true, ct) ?? throw new NotFoundException("Aplikimi nuk ekziston.");
}

// ----------------------------------------------------------------------------
// Profili i vullnetarit
// ----------------------------------------------------------------------------

public interface IVolunteerProfileService
{
    Task<IReadOnlyList<VolunteerSummaryDto>> ListAsync(ActorContext actor, CancellationToken ct = default);
    Task<VolunteerProfileDto> GetMeAsync(ActorContext actor, CancellationToken ct = default);
    Task<VolunteerProfileDto> UpdateProfileAsync(UpdateProfileRequest request, ActorContext actor, CancellationToken ct = default);
    Task<VolunteerProfileDto> SetSkillsAsync(IReadOnlyList<int> skillIds, ActorContext actor, CancellationToken ct = default);
    Task<VolunteerProfileDto> AddCertificationAsync(CertificationRequest request, ActorContext actor, CancellationToken ct = default);
    Task<VolunteerProfileDto> RemoveCertificationAsync(int certificationId, ActorContext actor, CancellationToken ct = default);
    Task<VolunteerProfileDto> SetAvailabilityAsync(string availability, ActorContext actor, CancellationToken ct = default);
    Task<VolunteerSummaryDto> SetAccountStatusAsync(int volunteerId, string status, string? reason, ActorContext actor, CancellationToken ct = default);
}

public sealed class VolunteerProfileService : IVolunteerProfileService
{
    private readonly IVolunteerRepository _volunteers;
    private readonly IInvitationRepository _invitations;
    private readonly ISkillCatalogService _skills;
    private readonly IAuditLogger _audit;
    private readonly IClock _clock;

    public VolunteerProfileService(IVolunteerRepository volunteers, IInvitationRepository invitations,
        ISkillCatalogService skills, IAuditLogger audit, IClock clock)
    {
        _volunteers = volunteers;
        _invitations = invitations;
        _skills = skills;
        _audit = audit;
        _clock = clock;
    }

    public async Task<IReadOnlyList<VolunteerSummaryDto>> ListAsync(ActorContext actor, CancellationToken ct = default)
    {
        Guard.Staff(actor);
        var list = await _volunteers.ListAsync(ApplicationStatus.Approved, ct);
        return list.Select(VolunteerMapper.ToSummary).ToList();
    }

    public async Task<VolunteerProfileDto> GetMeAsync(ActorContext actor, CancellationToken ct = default)
    {
        var v = await LoadMeAsync(actor, ct);
        return VolunteerMapper.ToProfile(v, _clock.UtcNow);
    }

    public async Task<VolunteerProfileDto> UpdateProfileAsync(UpdateProfileRequest request, ActorContext actor, CancellationToken ct = default)
    {
        ArgumentNullException.ThrowIfNull(request);
        var v = await LoadMeAsync(actor, ct);

        v.FullName = Guard.Required(request.FullName, "emri", 150);
        v.Phone = Guard.Phone(request.Phone);
        v.Region = Guard.Required(request.Region, "regjioni", 100);

        if (request.BaseLatitude.HasValue != request.BaseLongitude.HasValue)
        {
            throw new InvalidInputException("Vendndodhja bazë kërkon edhe gjerësinë edhe gjatësinë.");
        }
        if (request.BaseLatitude.HasValue)
        {
            Guard.Latitude(request.BaseLatitude.Value);
            Guard.Longitude(request.BaseLongitude!.Value);
        }
        v.BaseLatitude = request.BaseLatitude;
        v.BaseLongitude = request.BaseLongitude;

        await _volunteers.SaveChangesAsync(ct);
        await _audit.LogAsync(actor, "ProfileUpdated", "Volunteer", v.Id.ToString(), null, ct);
        return VolunteerMapper.ToProfile(v, _clock.UtcNow);
    }

    public async Task<VolunteerProfileDto> SetSkillsAsync(IReadOnlyList<int> skillIds, ActorContext actor, CancellationToken ct = default)
    {
        ArgumentNullException.ThrowIfNull(skillIds);
        var v = await LoadMeAsync(actor, ct);
        var ids = skillIds.Distinct().ToList();
        await _skills.EnsureAllExistAsync(ids, ct);

        _volunteers.RemoveSkills(v.Skills.ToList());
        v.Skills = ids.Select(id => new VolunteerSkill { VolunteerId = v.Id, SkillId = id }).ToList();
        await _volunteers.SaveChangesAsync(ct);

        var reloaded = await LoadMeAsync(actor, ct);
        await _audit.LogAsync(actor, "SkillsUpdated", "Volunteer", v.Id.ToString(), null, ct);
        return VolunteerMapper.ToProfile(reloaded, _clock.UtcNow);
    }

    public async Task<VolunteerProfileDto> AddCertificationAsync(CertificationRequest request, ActorContext actor, CancellationToken ct = default)
    {
        ArgumentNullException.ThrowIfNull(request);
        var v = await LoadMeAsync(actor, ct);

        var title = Guard.Required(request.Title, "titulli", 150);
        var issuer = Guard.Optional(request.Issuer, "lëshuesi", 150) ?? "";
        if (request.SkillId.HasValue)
        {
            await _skills.EnsureAllExistAsync(new[] { request.SkillId.Value }, ct);
        }

        v.Certifications.Add(new Certification
        {
            VolunteerId = v.Id,
            Title = title,
            Issuer = issuer,
            ExpiresOn = request.ExpiresOn.Date,
            SkillId = request.SkillId,
            CreatedAt = _clock.UtcNow
        });
        await _volunteers.SaveChangesAsync(ct);
        await _audit.LogAsync(actor, "CertificationAdded", "Volunteer", v.Id.ToString(), title, ct);
        return VolunteerMapper.ToProfile(v, _clock.UtcNow);
    }

    public async Task<VolunteerProfileDto> RemoveCertificationAsync(int certificationId, ActorContext actor, CancellationToken ct = default)
    {
        var v = await LoadMeAsync(actor, ct);
        var cert = v.Certifications.FirstOrDefault(c => c.Id == certificationId)
                   ?? throw new NotFoundException("Certifikata nuk ekziston.");
        v.Certifications.Remove(cert);
        _volunteers.RemoveCertification(cert);
        await _volunteers.SaveChangesAsync(ct);
        await _audit.LogAsync(actor, "CertificationRemoved", "Volunteer", v.Id.ToString(), cert.Title, ct);
        return VolunteerMapper.ToProfile(v, _clock.UtcNow);
    }

    public async Task<VolunteerProfileDto> SetAvailabilityAsync(string availability, ActorContext actor, CancellationToken ct = default)
    {
        var value = Guard.ParseEnum<Availability>(availability, "disponueshmëria");
        if (value == Availability.OnMission)
        {
            throw new InvalidInputException("Statusi \"Në mision\" vendoset vetëm nga sistemi.");
        }

        var v = await LoadMeAsync(actor, ct);
        if (v.Availability == Availability.OnMission)
        {
            throw new BusinessRuleException("Jeni në mision aktiv; disponueshmëria ndryshohet pas përfundimit të tij.");
        }

        v.Availability = value;
        await _volunteers.SaveChangesAsync(ct);
        return VolunteerMapper.ToProfile(v, _clock.UtcNow);
    }

    public async Task<VolunteerSummaryDto> SetAccountStatusAsync(int volunteerId, string status, string? reason,
        ActorContext actor, CancellationToken ct = default)
    {
        Guard.Staff(actor);
        var target = Guard.ParseEnum<AccountStatus>(status, "statusi");
        if (target != AccountStatus.Suspended && target != AccountStatus.Active && target != AccountStatus.Revoked)
        {
            throw new InvalidInputException("Statusi i lejuar: Active, Suspended ose Revoked.");
        }
        if (target == AccountStatus.Revoked && !actor.IsAdministrator)
        {
            throw new ForbiddenException("Vetëm administratori mund ta heqë përgjithmonë një llogari.");
        }

        var v = await _volunteers.GetByIdAsync(volunteerId, true, ct)
                ?? throw new NotFoundException("Vullnetari nuk ekziston.");

        if (v.Status == AccountStatus.Pending)
        {
            throw new BusinessRuleException("Llogaria ende nuk është aktivizuar.");
        }
        if (v.Status == AccountStatus.Revoked)
        {
            throw new BusinessRuleException("Llogaria është hequr përgjithmonë.");
        }
        if (target == AccountStatus.Active && v.Status != AccountStatus.Suspended)
        {
            throw new BusinessRuleException("Vetëm llogaria e pezulluar mund të rikthehet.");
        }

        v.Status = target;
        if (target != AccountStatus.Active)
        {
            await DetachFromOperationsAsync(v, ct);
        }
        await _volunteers.SaveChangesAsync(ct);
        await _audit.LogAsync(actor, "VolunteerStatusChanged", "Volunteer", v.Id.ToString(),
            $"{target}: {Guard.Optional(reason, "arsyeja", 300)}", ct);
        return VolunteerMapper.ToSummary(v);
    }

    /// <summary>Kur llogaria pezullohet/hiqet: anulohen ftesat dhe mbyllen caktimet aktive.</summary>
    private async Task DetachFromOperationsAsync(Volunteer v, CancellationToken ct)
    {
        var now = _clock.UtcNow;
        foreach (var inv in (await _invitations.ListForVolunteerAsync(v.Id, ct))
                     .Where(i => i.Status == InvitationStatus.Pending || i.Status == InvitationStatus.Accepted))
        {
            inv.Status = InvitationStatus.Cancelled;
            inv.RespondedAt ??= now;
        }
        foreach (var a in await _invitations.ListActiveAssignmentsForVolunteerAsync(v.Id, ct))
        {
            MissionService.EndAssignment(a, now);
        }
        v.Availability = Availability.Unavailable;
        await _invitations.SaveChangesAsync(ct);
    }

    private async Task<Volunteer> LoadMeAsync(ActorContext actor, CancellationToken ct)
    {
        ArgumentNullException.ThrowIfNull(actor);
        if (actor.Role != Roles.Volunteer)
        {
            throw new ForbiddenException("Ky veprim është vetëm për vullnetarë.");
        }
        return await _volunteers.GetByIdAsync(actor.UserId, true, ct)
               ?? throw new NotFoundException("Profili i vullnetarit nuk ekziston.");
    }
}

// ----------------------------------------------------------------------------
// Mobilizimi: ftesat
// ----------------------------------------------------------------------------

public interface IMobilizationService
{
    Task<IReadOnlyList<CaseInvitationDto>> CreateInvitationsForCaseAsync(int caseId, ActorContext actor, CancellationToken ct = default);
    Task<CaseInvitationDto> InviteManuallyAsync(int caseId, int volunteerId, ActorContext actor, CancellationToken ct = default);
    Task<InvitationDto> RespondAsync(int invitationId, bool accept, ActorContext actor, CancellationToken ct = default);
    Task CancelAsync(int invitationId, ActorContext actor, CancellationToken ct = default);
    Task CancelPendingForCaseAsync(int caseId, CancellationToken ct = default);
    Task<IReadOnlyList<InvitationDto>> ListForVolunteerAsync(ActorContext actor, CancellationToken ct = default);
    Task<IReadOnlyList<CaseInvitationDto>> ListForCaseAsync(int caseId, ActorContext actor, CancellationToken ct = default);
    Task<int> ExpireOverdueAsync(CancellationToken ct = default);
}

public sealed class MobilizationService : IMobilizationService
{
    private readonly IInvitationRepository _invitations;
    private readonly IVolunteerRepository _volunteers;
    private readonly ICaseQueryService _cases;
    private readonly MatchingEngine _engine;
    private readonly IEmailSender _email;
    private readonly IAuditLogger _audit;
    private readonly IClock _clock;
    private readonly ISkillCatalogService _skills;
    private readonly MatchingOptions _options;
    private readonly AppOptions _app;

    public MobilizationService(IInvitationRepository invitations, IVolunteerRepository volunteers,
        ICaseQueryService cases, MatchingEngine engine, IEmailSender email, IAuditLogger audit, IClock clock,
        ISkillCatalogService skills, IOptions<MatchingOptions> options, IOptions<AppOptions> app)
    {
        _invitations = invitations;
        _volunteers = volunteers;
        _cases = cases;
        _engine = engine;
        _email = email;
        _audit = audit;
        _clock = clock;
        _skills = skills;
        _options = options.Value;
        _app = app.Value;
    }

    public async Task<IReadOnlyList<CaseInvitationDto>> CreateInvitationsForCaseAsync(
        int caseId, ActorContext actor, CancellationToken ct = default)
    {
        ArgumentNullException.ThrowIfNull(actor);
        if (!actor.IsStaff)
        {
            throw new ForbiddenException("Mobilizimi nisët vetëm nga stafi ose nga sistemi.");
        }

        var info = await RequireActiveCaseAsync(caseId, ct);
        var ranked = await _engine.RankAsync(info, ct);
        var now = _clock.UtcNow;
        var created = new List<(Invitation Invitation, RankedCandidate Candidate)>();

        foreach (var candidate in ranked)
        {
            if (await _invitations.ExistsAsync(caseId, candidate.VolunteerId, ct))
            {
                continue;
            }
            var inv = NewInvitation(caseId, candidate.VolunteerId, candidate.Score, candidate.Reason, now);
            await _invitations.AddAsync(inv, ct);
            created.Add((inv, candidate));
        }

        await _invitations.SaveChangesAsync(ct);

        foreach (var item in created)
        {
            await NotifyAsync(item.Candidate.Email, item.Candidate.Name, ct);
        }

        await _audit.LogAsync(actor, "MobilizationStarted", "Case", caseId.ToString(), $"{created.Count} ftesa", ct);

        var all = await _invitations.ListForCaseAsync(caseId, ct);
        return all.Select(ToCaseInvitation).ToList();
    }

    public async Task<CaseInvitationDto> InviteManuallyAsync(int caseId, int volunteerId, ActorContext actor, CancellationToken ct = default)
    {
        Guard.Staff(actor);
        await RequireActiveCaseAsync(caseId, ct);

        var v = await _volunteers.GetByIdAsync(volunteerId, false, ct)
                ?? throw new NotFoundException("Vullnetari nuk ekziston.");
        if (v.Status != AccountStatus.Active || v.ApplicationStatus != ApplicationStatus.Approved)
        {
            throw new BusinessRuleException("Vullnetari nuk ka llogari aktive.");
        }
        if (await _invitations.ExistsAsync(caseId, volunteerId, ct))
        {
            throw new BusinessRuleException("Vullnetari tashmë është ftuar për këtë rast.");
        }

        var inv = NewInvitation(caseId, volunteerId, 0, "ftesë manuale nga koordinatori", _clock.UtcNow);
        inv.Volunteer = v;
        await _invitations.AddAsync(inv, ct);
        await _invitations.SaveChangesAsync(ct);
        await NotifyAsync(v.Email, v.FullName, ct);
        await _audit.LogAsync(actor, "InvitationManual", "Case", caseId.ToString(), $"vullnetari {volunteerId}", ct);
        return ToCaseInvitation(inv);
    }

    public async Task<InvitationDto> RespondAsync(int invitationId, bool accept, ActorContext actor, CancellationToken ct = default)
    {
        ArgumentNullException.ThrowIfNull(actor);
        var inv = await _invitations.GetByIdAsync(invitationId, ct) ?? throw new NotFoundException("Ftesa nuk ekziston.");
        if (actor.Role != Roles.Volunteer || inv.VolunteerId != actor.UserId)
        {
            throw new ForbiddenException("Kjo ftesë nuk është e juaja.");
        }

        var now = _clock.UtcNow;
        if (inv.Status == InvitationStatus.Pending && inv.ExpiresAt <= now)
        {
            inv.Status = InvitationStatus.Expired;
            await _invitations.SaveChangesAsync(ct);
            throw new BusinessRuleException("Ftesa ka skaduar.");
        }

        var target = accept ? InvitationStatus.Accepted : InvitationStatus.Declined;
        InvitationStateMachine.EnsureTransition(inv.Status, target);

        if (accept)
        {
            var info = await _cases.GetCaseInfoAsync(inv.RescueCaseId, ct);
            if (info == null || info.Status != CaseStatus.Active.ToString())
            {
                throw new BusinessRuleException("Rasti nuk është më aktiv.");
            }
            if (inv.Volunteer.Status != AccountStatus.Active)
            {
                throw new ForbiddenException("Llogaria juaj nuk është aktive.");
            }

            inv.Status = InvitationStatus.Accepted;
            inv.RespondedAt = now;
            inv.Volunteer.Availability = Availability.OnMission;
            await _invitations.AddAssignmentAsync(new Assignment
            {
                Invitation = inv,
                RescueCaseId = inv.RescueCaseId,
                VolunteerId = inv.VolunteerId,
                StartedAt = now,
                CreatedAt = now
            }, ct);
        }
        else
        {
            inv.Status = InvitationStatus.Declined;
            inv.RespondedAt = now;
        }

        await _invitations.SaveChangesAsync(ct);
        await _audit.LogAsync(actor, accept ? "InvitationAccepted" : "InvitationDeclined", "Invitation",
            inv.Id.ToString(), null, ct);
        return await ToInvitationAsync(inv, ct);
    }

    public async Task CancelAsync(int invitationId, ActorContext actor, CancellationToken ct = default)
    {
        Guard.Staff(actor);
        var inv = await _invitations.GetByIdAsync(invitationId, ct) ?? throw new NotFoundException("Ftesa nuk ekziston.");
        InvitationStateMachine.EnsureTransition(inv.Status, InvitationStatus.Cancelled);

        var wasAccepted = inv.Status == InvitationStatus.Accepted;
        inv.Status = InvitationStatus.Cancelled;
        inv.RespondedAt ??= _clock.UtcNow;
        if (wasAccepted)
        {
            var assignment = await _invitations.GetActiveAssignmentAsync(inv.VolunteerId, inv.RescueCaseId, ct);
            if (assignment != null)
            {
                MissionService.EndAssignment(assignment, _clock.UtcNow);
            }
            if (inv.Volunteer.Availability == Availability.OnMission)
            {
                inv.Volunteer.Availability = Availability.Available;
            }
        }
        await _invitations.SaveChangesAsync(ct);
        await _audit.LogAsync(actor, "InvitationCancelled", "Invitation", inv.Id.ToString(), null, ct);
    }

    public async Task CancelPendingForCaseAsync(int caseId, CancellationToken ct = default)
    {
        var now = _clock.UtcNow;
        var pending = (await _invitations.ListForCaseAsync(caseId, ct))
            .Where(i => i.Status == InvitationStatus.Pending).ToList();
        foreach (var inv in pending)
        {
            inv.Status = InvitationStatus.Cancelled;
            inv.RespondedAt = now;
        }
        if (pending.Count > 0)
        {
            await _invitations.SaveChangesAsync(ct);
            await _audit.LogAsync(ActorContext.System, "InvitationsCancelled", "Case", caseId.ToString(),
                $"{pending.Count} ftesa", ct);
        }
    }

    public async Task<IReadOnlyList<InvitationDto>> ListForVolunteerAsync(ActorContext actor, CancellationToken ct = default)
    {
        ArgumentNullException.ThrowIfNull(actor);
        if (actor.Role != Roles.Volunteer)
        {
            throw new ForbiddenException("Ky veprim është vetëm për vullnetarë.");
        }
        var list = await _invitations.ListForVolunteerAsync(actor.UserId, ct);
        var result = new List<InvitationDto>();
        foreach (var inv in list)
        {
            result.Add(await ToInvitationAsync(inv, ct));
        }
        return result;
    }

    public async Task<IReadOnlyList<CaseInvitationDto>> ListForCaseAsync(int caseId, ActorContext actor, CancellationToken ct = default)
    {
        Guard.Staff(actor);
        var list = await _invitations.ListForCaseAsync(caseId, ct);
        return list.Select(ToCaseInvitation).ToList();
    }

    public async Task<int> ExpireOverdueAsync(CancellationToken ct = default)
    {
        var overdue = await _invitations.ListOverduePendingAsync(_clock.UtcNow, ct);
        foreach (var inv in overdue)
        {
            inv.Status = InvitationStatus.Expired;
        }
        if (overdue.Count > 0)
        {
            await _invitations.SaveChangesAsync(ct);
        }
        return overdue.Count;
    }

    private Invitation NewInvitation(int caseId, int volunteerId, double score, string reason, DateTime now) =>
        new Invitation
        {
            RescueCaseId = caseId,
            VolunteerId = volunteerId,
            Status = InvitationStatus.Pending,
            MatchScore = score,
            MatchReason = reason,
            SentAt = now,
            ExpiresAt = now.AddMinutes(_options.InvitationTtlMinutes),
            CreatedAt = now
        };

    private async Task<CaseInfoDto> RequireActiveCaseAsync(int caseId, CancellationToken ct)
    {
        var info = await _cases.GetCaseInfoAsync(caseId, ct) ?? throw new NotFoundException("Rasti nuk ekziston.");
        if (info.Status != CaseStatus.Active.ToString())
        {
            throw new BusinessRuleException("Mobilizimi lejohet vetëm për raste aktive.");
        }
        return info;
    }

    /// <summary>Emaili është qëllimisht minimal: asnjë detaj i rastit, vetëm ftesë për të hapur aplikacionin.</summary>
    private Task NotifyAsync(string email, string name, CancellationToken ct)
    {
        var link = $"{_app.FrontendBaseUrl.TrimEnd('/')}/ftesat";
        var body =
            $"Përshëndetje {name},{Environment.NewLine}{Environment.NewLine}" +
            $"Keni një ftesë të re në The Trace. Hyni për ta parë dhe për t'iu përgjigjur (vlen {_options.InvitationTtlMinutes} minuta):{Environment.NewLine}{link}";
        return _email.SendAsync(email, "Ftesë e re në The Trace", body, ct);
    }

    private async Task<InvitationDto> ToInvitationAsync(Invitation inv, CancellationToken ct)
    {
        var info = await _cases.GetCaseInfoAsync(inv.RescueCaseId, ct);
        var skillNames = info == null
            ? new List<string>()
            : (await _skills.GetByIdsAsync(info.RequiredSkillIds, ct)).Select(x => x.Name).ToList();
        return new InvitationDto(
            inv.Id, inv.RescueCaseId, info?.Code ?? "-", inv.Status.ToString(), inv.MatchScore, inv.MatchReason,
            inv.SentAt, inv.ExpiresAt, inv.RespondedAt,
            info?.ApproxLatitude ?? 0, info?.ApproxLongitude ?? 0,
            skillNames);
    }

    private static CaseInvitationDto ToCaseInvitation(Invitation i) =>
        new CaseInvitationDto(i.Id, i.VolunteerId, i.Volunteer?.FullName ?? "", i.Status.ToString(), i.MatchScore,
            i.MatchReason, i.SentAt, i.ExpiresAt, i.RespondedAt);
}

// ----------------------------------------------------------------------------
// Misioni: detaje të plota vetëm me caktim aktiv, vendndodhje, ekipi
// ----------------------------------------------------------------------------

public interface IMissionService
{
    Task<IReadOnlyList<MissionSummaryDto>> ListMyMissionsAsync(ActorContext actor, CancellationToken ct = default);
    Task<CaseMissionDto> GetMissionAsync(int caseId, ActorContext actor, CancellationToken ct = default);
    Task UpdateLocationAsync(int caseId, double latitude, double longitude, ActorContext actor, CancellationToken ct = default);
    Task<IReadOnlyList<TeamMemberDto>> ListTeamAsync(int caseId, ActorContext actor, CancellationToken ct = default);
    Task EndAssignmentsForCaseAsync(int caseId, CancellationToken ct = default);
}

public sealed class MissionService : IMissionService
{
    private readonly IInvitationRepository _invitations;
    private readonly IVolunteerRepository _volunteers;
    private readonly ICaseQueryService _cases;
    private readonly IAuditLogger _audit;
    private readonly IClock _clock;

    public MissionService(IInvitationRepository invitations, IVolunteerRepository volunteers,
        ICaseQueryService cases, IAuditLogger audit, IClock clock)
    {
        _invitations = invitations;
        _volunteers = volunteers;
        _cases = cases;
        _audit = audit;
        _clock = clock;
    }

    /// <summary>Mbyll caktimin dhe fshin vendndodhjen e fundit (privatësi).</summary>
    internal static void EndAssignment(Assignment a, DateTime now)
    {
        a.EndedAt ??= now;
        a.ShareLocation = false;
        a.LastLatitude = null;
        a.LastLongitude = null;
        a.LastLocationAt = null;
    }

    public async Task<IReadOnlyList<MissionSummaryDto>> ListMyMissionsAsync(ActorContext actor, CancellationToken ct = default)
    {
        RequireVolunteer(actor);
        var list = await _invitations.ListActiveAssignmentsForVolunteerAsync(actor.UserId, ct);
        var result = new List<MissionSummaryDto>();
        foreach (var a in list)
        {
            var info = await _cases.GetCaseInfoAsync(a.RescueCaseId, ct);
            if (info == null || info.Status != CaseStatus.Active.ToString())
            {
                continue;
            }
            result.Add(new MissionSummaryDto(a.RescueCaseId, info.Code, a.StartedAt, a.ShareLocation));
        }
        return result;
    }

    public async Task<CaseMissionDto> GetMissionAsync(int caseId, ActorContext actor, CancellationToken ct = default)
    {
        RequireVolunteer(actor);
        var assignment = await _invitations.GetActiveAssignmentAsync(actor.UserId, caseId, ct);
        if (assignment == null)
        {
            throw new ForbiddenException("Nuk keni caktim aktiv për këtë rast.");
        }

        var mission = await _cases.GetMissionDetailsAsync(caseId, actor, ct)
                      ?? throw new NotFoundException("Misioni nuk është aktiv.");
        await _audit.LogAsync(actor, "MissionDetailsViewed", "Case", caseId.ToString(), null, ct);
        return mission;
    }

    public async Task UpdateLocationAsync(int caseId, double latitude, double longitude, ActorContext actor, CancellationToken ct = default)
    {
        RequireVolunteer(actor);
        Guard.Latitude(latitude);
        Guard.Longitude(longitude);

        var assignment = await _invitations.GetActiveAssignmentAsync(actor.UserId, caseId, ct)
                         ?? throw new ForbiddenException("Nuk keni caktim aktiv për këtë rast.");

        // Ndarja e vendndodhjes është zgjedhje e vullnetarit: aktivizohet vetëm kur ai e dërgon vetë.
        assignment.ShareLocation = true;
        assignment.LastLatitude = latitude;
        assignment.LastLongitude = longitude;
        assignment.LastLocationAt = _clock.UtcNow;
        await _invitations.SaveChangesAsync(ct);
    }

    public async Task<IReadOnlyList<TeamMemberDto>> ListTeamAsync(int caseId, ActorContext actor, CancellationToken ct = default)
    {
        Guard.Staff(actor);
        var list = await _invitations.ListAssignmentsForCaseAsync(caseId, false, ct);
        await _audit.LogAsync(actor, "TeamViewed", "Case", caseId.ToString(), null, ct);
        return list.Select(a =>
        {
            var active = a.EndedAt == null;
            var shares = active && a.ShareLocation;
            return new TeamMemberDto(
                a.VolunteerId, a.Volunteer.FullName, a.Volunteer.Phone, a.StartedAt, a.EndedAt, shares,
                shares ? a.LastLatitude : null, shares ? a.LastLongitude : null, shares ? a.LastLocationAt : null);
        }).ToList();
    }

    public async Task EndAssignmentsForCaseAsync(int caseId, CancellationToken ct = default)
    {
        var now = _clock.UtcNow;
        var active = await _invitations.ListAssignmentsForCaseAsync(caseId, true, ct);
        foreach (var a in active)
        {
            EndAssignment(a, now);
            if (a.Volunteer.Availability == Availability.OnMission)
            {
                a.Volunteer.Availability = Availability.Available;
            }
        }
        if (active.Count > 0)
        {
            await _invitations.SaveChangesAsync(ct);
            await _audit.LogAsync(ActorContext.System, "AssignmentsEnded", "Case", caseId.ToString(),
                $"{active.Count} caktime", ct);
        }
    }

    private static void RequireVolunteer(ActorContext actor)
    {
        ArgumentNullException.ThrowIfNull(actor);
        if (actor.Role != Roles.Volunteer)
        {
            throw new ForbiddenException("Ky veprim është vetëm për vullnetarë.");
        }
    }
}
