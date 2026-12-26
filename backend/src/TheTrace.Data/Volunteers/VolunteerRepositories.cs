using Microsoft.EntityFrameworkCore;
using TheTrace.Data.Shared;

namespace TheTrace.Data.Volunteers;

public interface IVolunteerRepository
{
    Task<Volunteer?> GetByIdAsync(int id, bool includeDetails = false, CancellationToken ct = default);
    Task<List<Volunteer>> ListAsync(ApplicationStatus? applicationStatus, CancellationToken ct = default);

    /// <summary>Vullnetarët e miratuar me llogari aktive, me aftësi dhe certifikata (kandidatët për përputhje).</summary>
    Task<List<Volunteer>> ListCandidatesAsync(CancellationToken ct = default);

    Task AddAsync(Volunteer volunteer, CancellationToken ct = default);
    void RemoveSkills(IEnumerable<VolunteerSkill> skills);
    void RemoveCertification(Certification certification);
    Task SaveChangesAsync(CancellationToken ct = default);
}

public sealed class VolunteerRepository : IVolunteerRepository
{
    private readonly TheTraceDbContext _db;
    public VolunteerRepository(TheTraceDbContext db) => _db = db;

    public Task<Volunteer?> GetByIdAsync(int id, bool includeDetails = false, CancellationToken ct = default)
    {
        IQueryable<Volunteer> query = _db.Volunteers;
        if (includeDetails)
        {
            query = query
                .Include(v => v.Skills).ThenInclude(s => s.Skill)
                .Include(v => v.Certifications)
                .AsSplitQuery();
        }
        return query.FirstOrDefaultAsync(v => v.Id == id, ct);
    }

    public Task<List<Volunteer>> ListAsync(ApplicationStatus? applicationStatus, CancellationToken ct = default)
    {
        IQueryable<Volunteer> query = _db.Volunteers.Include(v => v.Skills).ThenInclude(s => s.Skill);
        if (applicationStatus.HasValue)
        {
            query = query.Where(v => v.ApplicationStatus == applicationStatus.Value);
        }
        return query.OrderByDescending(v => v.ApplicationSubmittedAt).AsSplitQuery().ToListAsync(ct);
    }

    public Task<List<Volunteer>> ListCandidatesAsync(CancellationToken ct = default) =>
        _db.Volunteers
            .Include(v => v.Skills).ThenInclude(s => s.Skill)
            .Include(v => v.Certifications)
            .Where(v => v.Status == AccountStatus.Active && v.ApplicationStatus == ApplicationStatus.Approved)
            .AsSplitQuery()
            .ToListAsync(ct);

    public async Task AddAsync(Volunteer volunteer, CancellationToken ct = default) =>
        await _db.Volunteers.AddAsync(volunteer, ct);

    public void RemoveSkills(IEnumerable<VolunteerSkill> skills) => _db.VolunteerSkills.RemoveRange(skills);

    public void RemoveCertification(Certification certification) => _db.Certifications.Remove(certification);

    public Task SaveChangesAsync(CancellationToken ct = default) => _db.SaveChangesAsync(ct);
}

public interface IInvitationRepository
{
    Task<Invitation?> GetByIdAsync(int id, CancellationToken ct = default);
    Task<bool> ExistsAsync(int caseId, int volunteerId, CancellationToken ct = default);
    Task<List<Invitation>> ListForVolunteerAsync(int volunteerId, CancellationToken ct = default);
    Task<List<Invitation>> ListForCaseAsync(int caseId, CancellationToken ct = default);
    Task<List<Invitation>> ListOverduePendingAsync(DateTime now, CancellationToken ct = default);
    Task AddAsync(Invitation invitation, CancellationToken ct = default);

    Task<Assignment?> GetActiveAssignmentAsync(int volunteerId, int caseId, CancellationToken ct = default);
    Task<List<Assignment>> ListActiveAssignmentsForVolunteerAsync(int volunteerId, CancellationToken ct = default);
    Task<List<Assignment>> ListAssignmentsForCaseAsync(int caseId, bool activeOnly, CancellationToken ct = default);
    Task AddAssignmentAsync(Assignment assignment, CancellationToken ct = default);

    Task SaveChangesAsync(CancellationToken ct = default);
}

public sealed class InvitationRepository : IInvitationRepository
{
    private readonly TheTraceDbContext _db;
    public InvitationRepository(TheTraceDbContext db) => _db = db;

    public Task<Invitation?> GetByIdAsync(int id, CancellationToken ct = default) =>
        _db.Invitations.Include(i => i.Volunteer).Include(i => i.Assignment).FirstOrDefaultAsync(i => i.Id == id, ct);

    public Task<bool> ExistsAsync(int caseId, int volunteerId, CancellationToken ct = default) =>
        _db.Invitations.AnyAsync(i => i.RescueCaseId == caseId && i.VolunteerId == volunteerId, ct);

    public Task<List<Invitation>> ListForVolunteerAsync(int volunteerId, CancellationToken ct = default) =>
        _db.Invitations.Where(i => i.VolunteerId == volunteerId).OrderByDescending(i => i.SentAt).ToListAsync(ct);

    public Task<List<Invitation>> ListForCaseAsync(int caseId, CancellationToken ct = default) =>
        _db.Invitations.Include(i => i.Volunteer)
            .Where(i => i.RescueCaseId == caseId)
            .OrderByDescending(i => i.MatchScore)
            .ToListAsync(ct);

    public Task<List<Invitation>> ListOverduePendingAsync(DateTime now, CancellationToken ct = default) =>
        _db.Invitations.Where(i => i.Status == InvitationStatus.Pending && i.ExpiresAt <= now).ToListAsync(ct);

    public async Task AddAsync(Invitation invitation, CancellationToken ct = default) =>
        await _db.Invitations.AddAsync(invitation, ct);

    public Task<Assignment?> GetActiveAssignmentAsync(int volunteerId, int caseId, CancellationToken ct = default) =>
        _db.Assignments.FirstOrDefaultAsync(
            a => a.VolunteerId == volunteerId && a.RescueCaseId == caseId && a.EndedAt == null, ct);

    public Task<List<Assignment>> ListActiveAssignmentsForVolunteerAsync(int volunteerId, CancellationToken ct = default) =>
        _db.Assignments.Where(a => a.VolunteerId == volunteerId && a.EndedAt == null)
            .OrderByDescending(a => a.StartedAt).ToListAsync(ct);

    public Task<List<Assignment>> ListAssignmentsForCaseAsync(int caseId, bool activeOnly, CancellationToken ct = default)
    {
        IQueryable<Assignment> query = _db.Assignments.Include(a => a.Volunteer).Where(a => a.RescueCaseId == caseId);
        if (activeOnly)
        {
            query = query.Where(a => a.EndedAt == null);
        }
        return query.OrderBy(a => a.StartedAt).ToListAsync(ct);
    }

    public async Task AddAssignmentAsync(Assignment assignment, CancellationToken ct = default) =>
        await _db.Assignments.AddAsync(assignment, ct);

    public Task SaveChangesAsync(CancellationToken ct = default) => _db.SaveChangesAsync(ct);
}
