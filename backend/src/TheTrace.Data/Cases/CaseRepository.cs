
using Microsoft.EntityFrameworkCore;
using TheTrace.Data.Shared;

namespace TheTrace.Data.Cases;

public interface ICaseRepository
{
    Task<RescueCase?> GetByIdAsync(int id, bool includeDetails = false, CancellationToken ct = default);
    Task<RescueCase?> GetByCodeAsync(string code, CancellationToken ct = default);
    Task<List<RescueCase>> ListAsync(CaseStatus? status, CancellationToken ct = default);
    Task<List<RescueCase>> ListPublishedAsync(CancellationToken ct = default);
    Task<int> CountWithCodePrefixAsync(string prefix, CancellationToken ct = default);
    Task AddAsync(RescueCase rescueCase, CancellationToken ct = default);
    Task<SearchArea?> GetAreaAsync(int areaId, CancellationToken ct = default);
    Task AddAreaAsync(SearchArea area, CancellationToken ct = default);
    Task AddLogAsync(OperationLogEntry entry, CancellationToken ct = default);
    Task SaveChangesAsync(CancellationToken ct = default);
}

public sealed class CaseRepository : ICaseRepository
{
    private readonly TheTraceDbContext _db;
    public CaseRepository(TheTraceDbContext db) => _db = db;

    public Task<RescueCase?> GetByIdAsync(int id, bool includeDetails = false, CancellationToken ct = default)
    {
        IQueryable<RescueCase> query = _db.RescueCases.Include(c => c.MissingPerson);
        if (includeDetails)
        {
            query = query
                .Include(c => c.SearchAreas)
                .Include(c => c.LogEntries)
                .Include(c => c.RequiredSkills)
                .AsSplitQuery();
        }
        else
        {
            query = query.Include(c => c.RequiredSkills);
        }
        return query.FirstOrDefaultAsync(c => c.Id == id, ct);
    }

    public Task<RescueCase?> GetByCodeAsync(string code, CancellationToken ct = default) =>
        _db.RescueCases.Include(c => c.MissingPerson).FirstOrDefaultAsync(c => c.Code == code, ct);

    public Task<List<RescueCase>> ListAsync(CaseStatus? status, CancellationToken ct = default)
    {
        IQueryable<RescueCase> query = _db.RescueCases.Include(c => c.MissingPerson);
        if (status.HasValue)
        {
            query = query.Where(c => c.Status == status.Value);
        }
        return query.OrderByDescending(c => c.CreatedAt).ToListAsync(ct);
    }

    /// <summary>Vetëm rastet e publikuara dhe të verifikuara. Rastet Reported, Rejected dhe Closed nuk kthehen kurrë.</summary>
    public Task<List<RescueCase>> ListPublishedAsync(CancellationToken ct = default) =>
        _db.RescueCases
            .Include(c => c.MissingPerson)
            .Where(c => c.IsPublished
                        && (c.Status == CaseStatus.Verified
                            || c.Status == CaseStatus.Active
                            || c.Status == CaseStatus.Suspended))
            .OrderByDescending(c => c.PublishedAt)
            .ToListAsync(ct);

    public Task<int> CountWithCodePrefixAsync(string prefix, CancellationToken ct = default) =>
        _db.RescueCases.CountAsync(c => c.Code.StartsWith(prefix), ct);

    public async Task AddAsync(RescueCase rescueCase, CancellationToken ct = default) =>
        await _db.RescueCases.AddAsync(rescueCase, ct);

    public Task<SearchArea?> GetAreaAsync(int areaId, CancellationToken ct = default) =>
        _db.SearchAreas.FirstOrDefaultAsync(a => a.Id == areaId, ct);

    public async Task AddAreaAsync(SearchArea area, CancellationToken ct = default) =>
        await _db.SearchAreas.AddAsync(area, ct);

    public async Task AddLogAsync(OperationLogEntry entry, CancellationToken ct = default) =>
        await _db.OperationLog.AddAsync(entry, ct);

    public Task SaveChangesAsync(CancellationToken ct = default) => _db.SaveChangesAsync(ct);
}
