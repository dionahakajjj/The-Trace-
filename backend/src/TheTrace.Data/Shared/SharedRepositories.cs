

using Microsoft.EntityFrameworkCore;

namespace TheTrace.Data.Shared;

public interface IUserRepository
{
    Task<User?> GetByIdAsync(int id, CancellationToken ct = default);
    Task<User?> GetByEmailAsync(string email, CancellationToken ct = default);
    Task<User?> GetByActivationTokenHashAsync(string tokenHash, CancellationToken ct = default);
    Task<List<User>> ListAsync(CancellationToken ct = default);
    Task<bool> AnyWithRoleAsync(UserRole role, CancellationToken ct = default);
    Task AddAsync(User user, CancellationToken ct = default);
    Task SaveChangesAsync(CancellationToken ct = default);
}

public sealed class UserRepository : IUserRepository
{
    private readonly TheTraceDbContext _db;
    public UserRepository(TheTraceDbContext db) => _db = db;

    public Task<User?> GetByIdAsync(int id, CancellationToken ct = default) =>
        _db.Users.FirstOrDefaultAsync(u => u.Id == id, ct);

    public Task<User?> GetByEmailAsync(string email, CancellationToken ct = default) =>
        _db.Users.FirstOrDefaultAsync(u => u.Email == email, ct);

    public Task<User?> GetByActivationTokenHashAsync(string tokenHash, CancellationToken ct = default) =>
        _db.Users.FirstOrDefaultAsync(u => u.ActivationTokenHash == tokenHash, ct);

    public Task<List<User>> ListAsync(CancellationToken ct = default) =>
        _db.Users.OrderBy(u => u.FullName).ToListAsync(ct);

    public Task<bool> AnyWithRoleAsync(UserRole role, CancellationToken ct = default) =>
        _db.Users.AnyAsync(u => u.Role == role, ct);

    public async Task AddAsync(User user, CancellationToken ct = default) =>
        await _db.Users.AddAsync(user, ct);

    public Task SaveChangesAsync(CancellationToken ct = default) => _db.SaveChangesAsync(ct);
}

public interface ISkillRepository
{
    Task<List<Skill>> ListAsync(CancellationToken ct = default);
    Task<List<Skill>> GetByIdsAsync(IEnumerable<int> ids, CancellationToken ct = default);
}

public sealed class SkillRepository : ISkillRepository
{
    private readonly TheTraceDbContext _db;
    public SkillRepository(TheTraceDbContext db) => _db = db;

    public Task<List<Skill>> ListAsync(CancellationToken ct = default) =>
        _db.Skills.OrderBy(s => s.Category).ThenBy(s => s.Name).ToListAsync(ct);

    public Task<List<Skill>> GetByIdsAsync(IEnumerable<int> ids, CancellationToken ct = default)
    {
        var idList = ids.Distinct().ToList();
        return _db.Skills.Where(s => idList.Contains(s.Id)).ToListAsync(ct);
    }
}

public interface IAuditRepository
{
    Task AddAsync(AuditLogEntry entry, CancellationToken ct = default);
    Task<List<AuditLogEntry>> ListRecentAsync(int count, CancellationToken ct = default);
    Task SaveChangesAsync(CancellationToken ct = default);
}

public sealed class AuditRepository : IAuditRepository
{
    private readonly TheTraceDbContext _db;
    public AuditRepository(TheTraceDbContext db) => _db = db;

    public async Task AddAsync(AuditLogEntry entry, CancellationToken ct = default) =>
        await _db.AuditLog.AddAsync(entry, ct);

    public Task<List<AuditLogEntry>> ListRecentAsync(int count, CancellationToken ct = default) =>
        _db.AuditLog.OrderByDescending(a => a.Timestamp).ThenByDescending(a => a.Id).Take(count).ToListAsync(ct);

    public Task SaveChangesAsync(CancellationToken ct = default) => _db.SaveChangesAsync(ct);
}

/// <summary>Krijon skemën e bazës së të dhënave nëse nuk ekziston (prototip; për prodhim përdor migrimet e EF Core).</summary>
public interface IDatabaseInitializer
{
    Task InitializeAsync(CancellationToken ct = default);
}

public sealed class DatabaseInitializer : IDatabaseInitializer
{
    private readonly TheTraceDbContext _db;
    public DatabaseInitializer(TheTraceDbContext db) => _db = db;

    public async Task InitializeAsync(CancellationToken ct = default) =>
        await _db.Database.EnsureCreatedAsync(ct);
}

