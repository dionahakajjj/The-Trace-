namespace TheTrace.Data.Shared;

/// <summary>Baza e të gjitha entiteteve. (E përbashkët)</summary>
public abstract class BaseEntity
{
    public int Id { get; set; }
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
}

public enum UserRole
{
    Volunteer = 1,
    Coordinator = 2,
    Administrator = 3
}

public enum AccountStatus
{
    Pending = 0,
    Active = 1,
    Suspended = 2,
    Revoked = 3
}

/// <summary>
/// Koncepti "User" i modelit konceptual. Volunteer trashëgon këtë klasë (EF: TPT).
/// Llogaria e vullnetarit krijohet kur ai aplikon, por mbetet Pending dhe pa fjalëkalim derisa
/// të miratohet dhe të aktivizohet.
/// </summary>
public class User : BaseEntity
{
    public string Email { get; set; } = "";
    public string FullName { get; set; } = "";
    public string Phone { get; set; } = "";
    public UserRole Role { get; set; }
    public AccountStatus Status { get; set; } = AccountStatus.Pending;

    public string? PasswordHash { get; set; }
    public string? TotpSecret { get; set; }

    public int FailedLoginCount { get; set; }
    public DateTime? LockoutUntil { get; set; }

    /// <summary>Vetëm hash-i i tokenit të aktivizimit ruhet, kurrë tokeni vetë.</summary>
    public string? ActivationTokenHash { get; set; }
    public DateTime? ActivationExpiresAt { get; set; }
    public DateTime? CodeOfConductAcceptedAt { get; set; }
}

/// <summary>Aftësi nga katalogu (e dhënë referuese e përbashkët).</summary>
public class Skill : BaseEntity
{
    public string Name { get; set; } = "";
    public string Category { get; set; } = "";

    /// <summary>Nëse true, aftësia llogaritet vetëm me certifikatë të vlefshme.</summary>
    public bool RequiresCertification { get; set; }
}

/// <summary>Regjistër vetëm-shtim i veprimeve të ndjeshme.</summary>
public class AuditLogEntry : BaseEntity
{
    public DateTime Timestamp { get; set; }
    public int? ActorUserId { get; set; }
    public string ActorName { get; set; } = "";
    public string Action { get; set; } = "";
    public string EntityType { get; set; } = "";
    public string? EntityId { get; set; }
    public string? Details { get; set; }
}
