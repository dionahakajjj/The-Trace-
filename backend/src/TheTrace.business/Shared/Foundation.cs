using System.Net.Mail;

namespace TheTrace.Business.Shared;

// ============================================================================
// Të përbashkëta · përjashtimet, aktori, ora dhe mbrojtjet e hyrjes
// ============================================================================

/// <summary>Hyrje e pavlefshme (HTTP 400).</summary>
public class InvalidInputException : Exception
{
    public InvalidInputException(string message) : base(message) { }
}

/// <summary>Resursi nuk ekziston (HTTP 404).</summary>
public class NotFoundException : Exception
{
    public NotFoundException(string message) : base(message) { }
}

/// <summary>Roli ose pronësia nuk e lejon veprimin (HTTP 403).</summary>
public class ForbiddenException : Exception
{
    public ForbiddenException(string message) : base(message) { }
}

/// <summary>Shkelje e rregullit të biznesit, p.sh. kalim i paligjshëm i gjendjes (HTTP 409).</summary>
public class BusinessRuleException : Exception
{
    public BusinessRuleException(string message) : base(message) { }
}

/// <summary>Identifikim i dështuar (HTTP 401).</summary>
public class AuthenticationFailedException : Exception
{
    public AuthenticationFailedException(string message) : base(message) { }
}

public static class Roles
{
    public const string Volunteer = "Volunteer";
    public const string Coordinator = "Coordinator";
    public const string Administrator = "Administrator";

    public static bool IsStaff(string? role) => role == Coordinator || role == Administrator;

    /// <summary>2FA është i detyrueshëm për koordinatorët dhe administratorët.</summary>
    public static bool RequiresTwoFactor(string? role) => IsStaff(role);
}

/// <summary>Kush e kryen veprimin. Ndërtohet nga kontrolleri nga claims e JWT.</summary>
public sealed record ActorContext(int UserId, string Name, string Role)
{
    public bool IsStaff => Roles.IsStaff(Role);
    public bool IsAdministrator => Role == Roles.Administrator;

    /// <summary>Veprime të nisura nga sistemi (p.sh. observer-i).</summary>
    public static ActorContext System { get; } = new ActorContext(0, "Sistemi", Roles.Administrator);
}

public interface IClock
{
    DateTime UtcNow { get; }
}

public sealed class SystemClock : IClock
{
    public DateTime UtcNow => DateTime.UtcNow;
}

/// <summary>Kontrollet e përbashkëta të kushteve paraprake (Pre) të specifikimeve.</summary>
public static class Guard
{
    public static void Staff(ActorContext actor)
    {
        ArgumentNullException.ThrowIfNull(actor);
        if (!actor.IsStaff)
        {
            throw new ForbiddenException("Ky veprim kërkon rol koordinatori ose administratori.");
        }
    }

    public static void Administrator(ActorContext actor)
    {
        ArgumentNullException.ThrowIfNull(actor);
        if (!actor.IsAdministrator)
        {
            throw new ForbiddenException("Ky veprim kërkon rol administratori.");
        }
    }

    public static string Required(string? value, string field, int maxLength = 500)
    {
        var trimmed = (value ?? "").Trim();
        if (trimmed.Length == 0)
        {
            throw new InvalidInputException($"Fusha \"{field}\" është e detyrueshme.");
        }
        if (trimmed.Length > maxLength)
        {
            throw new InvalidInputException($"Fusha \"{field}\" nuk mund të ketë më shumë se {maxLength} shkronja.");
        }
        return trimmed;
    }

    public static string? Optional(string? value, string field, int maxLength = 500)
    {
        var trimmed = (value ?? "").Trim();
        if (trimmed.Length == 0)
        {
            return null;
        }
        if (trimmed.Length > maxLength)
        {
            throw new InvalidInputException($"Fusha \"{field}\" nuk mund të ketë më shumë se {maxLength} shkronja.");
        }
        return trimmed;
    }

    public static void Latitude(double value, string field = "gjerësia")
    {
        if (double.IsNaN(value) || value < -90 || value > 90)
        {
            throw new InvalidInputException($"Vlera e pavlefshme për {field} (duhet nga -90 deri në 90).");
        }
    }

    public static void Longitude(double value, string field = "gjatësia")
    {
        if (double.IsNaN(value) || value < -180 || value > 180)
        {
            throw new InvalidInputException($"Vlera e pavlefshme për {field} (duhet nga -180 deri në 180).");
        }
    }

    /// <summary>Kthen email-in e normalizuar (shkronja të vogla).</summary>
    public static string Email(string? value, string field = "email")
    {
        var email = Required(value, field, 190).ToLowerInvariant();
        try
        {
            var parsed = new MailAddress(email);
            if (parsed.Address != email || !parsed.Host.Contains('.'))
            {
                throw new InvalidInputException("Email-i nuk ka format të vlefshëm.");
            }
        }
        catch (FormatException)
        {
            throw new InvalidInputException("Email-i nuk ka format të vlefshëm.");
        }
        return email;
    }

    /// <summary>Telefoni duhet të ketë të paktën 6 shifra (lejohen +, hapësira, vizë, kllapa).</summary>
    public static string Phone(string? value, string field = "telefoni")
    {
        var phone = Required(value, field, 40);
        var digits = phone.Count(char.IsDigit);
        var onlyAllowed = phone.All(c => char.IsDigit(c) || c == '+' || c == ' ' || c == '-' || c == '(' || c == ')');
        if (digits < 6 || !onlyAllowed)
        {
            throw new InvalidInputException("Numri i telefonit nuk është i vlefshëm (të paktën 6 shifra).");
        }
        return phone;
    }

    public static void Password(string? value)
    {
        var password = value ?? "";
        if (password.Length < 10
            || !password.Any(char.IsUpper)
            || !password.Any(char.IsLower)
            || !password.Any(char.IsDigit))
        {
            throw new InvalidInputException(
                "Fjalëkalimi duhet të ketë të paktën 10 karaktere, me shkronja të mëdha, të vogla dhe shifra.");
        }
    }

    public static T ParseEnum<T>(string? value, string field) where T : struct, Enum
    {
        if (!Enum.TryParse<T>(value, true, out var result) || !Enum.IsDefined(typeof(T), result))
        {
            throw new InvalidInputException($"Vlera e pavlefshme për \"{field}\".");
        }
        return result;
    }
}

// DTO të thjeshta të përbashkëta për trupat e kërkesave
public sealed record ReasonRequest(string Reason);
public sealed record NoteRequest(string Note);
public sealed record SummaryRequest(string Summary);
public sealed record StatusRequest(string Status);
public sealed record MessageRequest(string Message);
