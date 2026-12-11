




using Microsoft.EntityFrameworkCore;
using TheTrace.Data.Cases;
using TheTrace.Data.Volunteers;

namespace TheTrace.Data.Shared;

/// <summary>
/// Konteksti i vetëm i bazës së të dhënave. (E përbashkët; konfigurimi i çdo moduli është i ndarë në seksione.)
/// </summary>
public class TheTraceDbContext : DbContext
{
    public TheTraceDbContext(DbContextOptions<TheTraceDbContext> options) : base(options)
    {
    }

    // E përbashkët
    public DbSet<User> Users => Set<User>();
    public DbSet<Skill> Skills => Set<Skill>();
    public DbSet<AuditLogEntry> AuditLog => Set<AuditLogEntry>();

    // Moduli A
    public DbSet<RescueCase> RescueCases => Set<RescueCase>();
    public DbSet<MissingPerson> MissingPersons => Set<MissingPerson>();
    public DbSet<SearchArea> SearchAreas => Set<SearchArea>();
    public DbSet<OperationLogEntry> OperationLog => Set<OperationLogEntry>();
    public DbSet<CaseRequiredSkill> CaseRequiredSkills => Set<CaseRequiredSkill>();

    // Moduli B
    public DbSet<Volunteer> Volunteers => Set<Volunteer>();
    public DbSet<VolunteerSkill> VolunteerSkills => Set<VolunteerSkill>();
    public DbSet<Certification> Certifications => Set<Certification>();
    public DbSet<Invitation> Invitations => Set<Invitation>();
    public DbSet<Assignment> Assignments => Set<Assignment>();

    protected override void OnModelCreating(ModelBuilder b)
    {
        ConfigureShared(b);
        ConfigureCases(b);
        ConfigureVolunteers(b);
    }

    private static void ConfigureShared(ModelBuilder b)
    {
        b.Entity<User>(e =>
        {
            e.ToTable("Users");
            e.Property(u => u.Email).HasMaxLength(190).IsRequired();
            e.HasIndex(u => u.Email).IsUnique();
            e.Property(u => u.FullName).HasMaxLength(150);
            e.Property(u => u.Phone).HasMaxLength(40);
            e.Property(u => u.PasswordHash).HasMaxLength(300);
            e.Property(u => u.TotpSecret).HasMaxLength(100);
            e.Property(u => u.ActivationTokenHash).HasMaxLength(64);
            e.HasIndex(u => u.ActivationTokenHash);
            e.Property(u => u.Role).HasConversion<string>().HasMaxLength(20);
            e.Property(u => u.Status).HasConversion<string>().HasMaxLength(20);
        });

        var seedDate = new DateTime(2026, 1, 1, 0, 0, 0, DateTimeKind.Utc);
        b.Entity<Skill>(e =>
        {
            e.Property(s => s.Name).HasMaxLength(100).IsRequired();
            e.Property(s => s.Category).HasMaxLength(60);
            e.HasData(
                new Skill { Id = 1, Name = "Alpinizëm", Category = "Mal", RequiresCertification = false, CreatedAt = seedDate },
                new Skill { Id = 2, Name = "Zhytje", Category = "Ujë", RequiresCertification = true, CreatedAt = seedDate },
                new Skill { Id = 3, Name = "Not", Category = "Ujë", RequiresCertification = false, CreatedAt = seedDate },
                new Skill { Id = 4, Name = "Skijim", Category = "Dimër", RequiresCertification = false, CreatedAt = seedDate },
                new Skill { Id = 5, Name = "Motoçikletë", Category = "Terren", RequiresCertification = false, CreatedAt = seedDate },
                new Skill { Id = 6, Name = "Dron", Category = "Ajër", RequiresCertification = true, CreatedAt = seedDate },
                new Skill { Id = 7, Name = "Ndihmë mjekësore", Category = "Mjekësi", RequiresCertification = true, CreatedAt = seedDate },
                new Skill { Id = 8, Name = "Kërkim në pyll", Category = "Terren", RequiresCertification = false, CreatedAt = seedDate },
                new Skill { Id = 9, Name = "Kërkim me qen", Category = "Terren", RequiresCertification = true, CreatedAt = seedDate },
                new Skill { Id = 10, Name = "Navigim GPS dhe hartë", Category = "Teknike", RequiresCertification = false, CreatedAt = seedDate },
                new Skill { Id = 11, Name = "Komunikim me radio", Category = "Teknike", RequiresCertification = false, CreatedAt = seedDate },
                new Skill { Id = 12, Name = "Shpëtim në ujë", Category = "Ujë", RequiresCertification = true, CreatedAt = seedDate });
        });

        b.Entity<AuditLogEntry>(e =>
        {
            e.Property(a => a.ActorName).HasMaxLength(150);
            e.Property(a => a.Action).HasMaxLength(100).IsRequired();
            e.Property(a => a.EntityType).HasMaxLength(60);
            e.Property(a => a.EntityId).HasMaxLength(60);
            e.Property(a => a.Details).HasMaxLength(2000);
            e.HasIndex(a => a.Timestamp);
        });
    }

    private static void ConfigureCases(ModelBuilder b)
    {
        b.Entity<RescueCase>(e =>
        {
            e.Property(c => c.Code).HasMaxLength(30).IsRequired();
            e.HasIndex(c => c.Code).IsUnique();
            e.HasIndex(c => c.Status);
            e.Property(c => c.Status).HasConversion<string>().HasMaxLength(20);
            e.Property(c => c.Priority).HasConversion<string>().HasMaxLength(20);
            e.Property(c => c.ReporterName).HasMaxLength(150);
            e.Property(c => c.ReporterPhone).HasMaxLength(40);
            e.Property(c => c.ReporterRelation).HasMaxLength(100);
            e.Property(c => c.PublicSummary).HasMaxLength(500);
            e.Property(c => c.ClosureNote).HasMaxLength(1000);
            e.Property(c => c.RejectionReason).HasMaxLength(1000);

            e.HasOne(c => c.MissingPerson).WithOne()
                .HasForeignKey<MissingPerson>(m => m.RescueCaseId).OnDelete(DeleteBehavior.Cascade);
            e.HasMany(c => c.SearchAreas).WithOne()
                .HasForeignKey(a => a.RescueCaseId).OnDelete(DeleteBehavior.Cascade);
            e.HasMany(c => c.LogEntries).WithOne()
                .HasForeignKey(l => l.RescueCaseId).OnDelete(DeleteBehavior.Cascade);
            e.HasMany(c => c.RequiredSkills).WithOne()
                .HasForeignKey(r => r.RescueCaseId).OnDelete(DeleteBehavior.Cascade);
        });

        b.Entity<MissingPerson>(e =>
        {
            e.Property(m => m.FullName).HasMaxLength(150).IsRequired();
            e.Property(m => m.Gender).HasMaxLength(20);
            e.Property(m => m.Description).HasMaxLength(2000);
            e.Property(m => m.LastSeenPlace).HasMaxLength(200);
        });

        b.Entity<SearchArea>(e =>
        {
            e.Property(a => a.Name).HasMaxLength(150).IsRequired();
            e.Property(a => a.Notes).HasMaxLength(1000);
            e.Property(a => a.Status).HasConversion<string>().HasMaxLength(20);
        });

        b.Entity<OperationLogEntry>(e =>
        {
            e.Property(l => l.AuthorName).HasMaxLength(150);
            e.Property(l => l.Message).HasMaxLength(2000).IsRequired();
            e.Property(l => l.Kind).HasConversion<string>().HasMaxLength(20);
            e.HasIndex(l => new { l.RescueCaseId, l.Timestamp });
        });

        b.Entity<CaseRequiredSkill>(e =>
        {
            e.HasKey(x => new { x.RescueCaseId, x.SkillId });
            e.HasOne<Skill>().WithMany().HasForeignKey(x => x.SkillId).OnDelete(DeleteBehavior.Restrict);
        });
    }

    private static void ConfigureVolunteers(ModelBuilder b)
    {
        b.Entity<Volunteer>(e =>
        {
            e.ToTable("Volunteers"); // trashëgimi TPT: tabela Volunteers lidhet me Users
            e.Property(v => v.Region).HasMaxLength(100);
            e.Property(v => v.Availability).HasConversion<string>().HasMaxLength(20);
            e.Property(v => v.ApplicationStatus).HasConversion<string>().HasMaxLength(20);
            e.Property(v => v.Motivation).HasMaxLength(2000);
            e.Property(v => v.ReviewNote).HasMaxLength(1000);
            e.HasMany(v => v.Skills).WithOne()
                .HasForeignKey(s => s.VolunteerId).OnDelete(DeleteBehavior.Cascade);
            e.HasMany(v => v.Certifications).WithOne()
                .HasForeignKey(c => c.VolunteerId).OnDelete(DeleteBehavior.Cascade);
        });

        b.Entity<VolunteerSkill>(e =>
        {
            e.HasKey(x => new { x.VolunteerId, x.SkillId });
            e.HasOne(x => x.Skill).WithMany().HasForeignKey(x => x.SkillId).OnDelete(DeleteBehavior.Restrict);
        });

        b.Entity<Certification>(e =>
        {
            e.Property(c => c.Title).HasMaxLength(150).IsRequired();
            e.Property(c => c.Issuer).HasMaxLength(150);
            e.HasOne<Skill>().WithMany().HasForeignKey(c => c.SkillId).OnDelete(DeleteBehavior.SetNull);
        });

        b.Entity<Invitation>(e =>
        {
            e.Property(i => i.Status).HasConversion<string>().HasMaxLength(20);
            e.Property(i => i.MatchReason).HasMaxLength(500);
            e.HasOne(i => i.Volunteer).WithMany()
                .HasForeignKey(i => i.VolunteerId).OnDelete(DeleteBehavior.Restrict);
            e.HasOne<RescueCase>().WithMany()
                .HasForeignKey(i => i.RescueCaseId).OnDelete(DeleteBehavior.Restrict);
            e.HasIndex(i => new { i.RescueCaseId, i.VolunteerId }).IsUnique();
            e.HasIndex(i => new { i.Status, i.ExpiresAt });
        });

        b.Entity<Assignment>(e =>
        {
            e.HasOne(a => a.Invitation).WithOne(i => i.Assignment)
                .HasForeignKey<Assignment>(a => a.InvitationId).OnDelete(DeleteBehavior.Cascade);
            e.HasOne(a => a.Volunteer).WithMany()
                .HasForeignKey(a => a.VolunteerId).OnDelete(DeleteBehavior.Restrict);
            e.HasOne<RescueCase>().WithMany()
                .HasForeignKey(a => a.RescueCaseId).OnDelete(DeleteBehavior.Restrict);
            e.HasIndex(a => new { a.VolunteerId, a.RescueCaseId });
        });
    }
}
