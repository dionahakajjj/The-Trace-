using Microsoft.Extensions.Options;
using TheTrace.Business.Cases;
using TheTrace.Business.Shared;
using TheTrace.Data.Volunteers;

namespace TheTrace.Business.Volunteers.Matching;

// ============================================================================
// Moduli B · motori i përputhjes, modeli STRATEGY
//   Ndërfaqja:       IMatchingStrategy
//   Strategjitë:     SkillMatchStrategy, ProximityStrategy, AvailabilityStrategy
//   Kompozimi:       CompositeMatchingStrategy (peshuar; çdo skualifikim e skualifikon kandidatin)
// Strategjitë janë funksione të pastra: rezultati varet vetëm nga hyrja.
// ============================================================================

public sealed class MatchingOptions
{
    public double MaxDistanceKm { get; set; } = 100;
    public double MinScore { get; set; } = 0.3;
    public int MaxInvitations { get; set; } = 15;
    public int InvitationTtlMinutes { get; set; } = 120;
    public double SkillWeight { get; set; } = 0.5;
    public double ProximityWeight { get; set; } = 0.3;
    public double AvailabilityWeight { get; set; } = 0.2;
}

public sealed record MatchScore(double Value, bool Disqualified, string Reason)
{
    public static MatchScore Ok(double value, string reason) =>
        new MatchScore(Math.Clamp(value, 0.0, 1.0), false, reason);

    public static MatchScore Reject(string reason) => new MatchScore(0.0, true, reason);
}

public sealed record VolunteerCandidate(
    int VolunteerId,
    string Name,
    string Email,
    double? BaseLatitude,
    double? BaseLongitude,
    Availability Availability,
    IReadOnlyCollection<int> EffectiveSkillIds);

public sealed record RankedCandidate(int VolunteerId, string Name, string Email, double Score, string Reason);

public interface IMatchingStrategy
{
    string Name { get; }
    MatchScore Evaluate(CaseInfoDto caseInfo, VolunteerCandidate candidate);
}

public static class Haversine
{
    private const double EarthRadiusKm = 6371.0088;

    public static double DistanceKm(double lat1, double lng1, double lat2, double lng2)
    {
        CheckLatitude(lat1);
        CheckLatitude(lat2);
        CheckLongitude(lng1);
        CheckLongitude(lng2);

        var dLat = ToRadians(lat2 - lat1);
        var dLng = ToRadians(lng2 - lng1);
        var a = Math.Sin(dLat / 2) * Math.Sin(dLat / 2)
                + Math.Cos(ToRadians(lat1)) * Math.Cos(ToRadians(lat2)) * Math.Sin(dLng / 2) * Math.Sin(dLng / 2);
        return 2 * EarthRadiusKm * Math.Asin(Math.Min(1.0, Math.Sqrt(a)));
    }

    private static double ToRadians(double degrees) => degrees * Math.PI / 180.0;

    private static void CheckLatitude(double value)
    {
        if (double.IsNaN(value) || value < -90 || value > 90)
        {
            throw new ArgumentOutOfRangeException(nameof(value), "Gjerësia duhet të jetë nga -90 deri në 90.");
        }
    }

    private static void CheckLongitude(double value)
    {
        if (double.IsNaN(value) || value < -180 || value > 180)
        {
            throw new ArgumentOutOfRangeException(nameof(value), "Gjatësia duhet të jetë nga -180 deri në 180.");
        }
    }
}

/// <summary>
/// Aftësia efektive: aftësia që kërkon certifikatë llogaritet vetëm nëse vullnetari ka certifikatë
/// të vlefshme (jo të skaduar) për të. Aftësitë pa kërkesë certifikate llogariten gjithmonë.
/// </summary>
public static class SkillEligibility
{
    public static IReadOnlyCollection<int> EffectiveSkillIds(
        IEnumerable<(int SkillId, bool RequiresCertification)> skills,
        IEnumerable<(int? SkillId, DateTime ExpiresOn)> certifications,
        DateTime now)
    {
        var validCertified = certifications
            .Where(c => c.SkillId.HasValue && c.ExpiresOn.Date >= now.Date)
            .Select(c => c.SkillId!.Value)
            .ToHashSet();

        return skills
            .Where(s => !s.RequiresCertification || validCertified.Contains(s.SkillId))
            .Select(s => s.SkillId)
            .ToList();
    }
}

public sealed class SkillMatchStrategy : IMatchingStrategy
{
    public string Name => "Aftësi";

    public MatchScore Evaluate(CaseInfoDto caseInfo, VolunteerCandidate candidate)
    {
        ArgumentNullException.ThrowIfNull(caseInfo);
        ArgumentNullException.ThrowIfNull(candidate);

        var required = caseInfo.RequiredSkillIds.Distinct().ToList();
        if (required.Count == 0)
        {
            return MatchScore.Ok(1.0, "rasti nuk kërkon aftësi të veçanta");
        }

        var matched = required.Count(id => candidate.EffectiveSkillIds.Contains(id));
        if (matched == 0)
        {
            return MatchScore.Reject("asnjë aftësi e kërkuar (me certifikatë të vlefshme)");
        }
        return MatchScore.Ok(matched / (double)required.Count, $"{matched}/{required.Count} aftësi të kërkuara");
    }
}

public sealed class ProximityStrategy : IMatchingStrategy
{
    public const double UnknownLocationScore = 0.3;
    private readonly double _maxDistanceKm;

    public ProximityStrategy(double maxDistanceKm)
    {
        if (maxDistanceKm <= 0)
        {
            throw new ArgumentOutOfRangeException(nameof(maxDistanceKm), "Distanca maksimale duhet të jetë pozitive.");
        }
        _maxDistanceKm = maxDistanceKm;
    }

    public string Name => "Afërsi";

    public MatchScore Evaluate(CaseInfoDto caseInfo, VolunteerCandidate candidate)
    {
        ArgumentNullException.ThrowIfNull(caseInfo);
        ArgumentNullException.ThrowIfNull(candidate);

        if (!candidate.BaseLatitude.HasValue || !candidate.BaseLongitude.HasValue)
        {
            return MatchScore.Ok(UnknownLocationScore, "vendndodhja bazë e panjohur");
        }

        var distance = Haversine.DistanceKm(
            caseInfo.ApproxLatitude, caseInfo.ApproxLongitude,
            candidate.BaseLatitude.Value, candidate.BaseLongitude.Value);

        if (distance > _maxDistanceKm)
        {
            return MatchScore.Reject($"shumë larg ({distance:0} km)");
        }
        return MatchScore.Ok(1.0 - distance / _maxDistanceKm, $"{distance:0} km larg");
    }
}

public sealed class AvailabilityStrategy : IMatchingStrategy
{
    public string Name => "Disponueshmëri";

    public MatchScore Evaluate(CaseInfoDto caseInfo, VolunteerCandidate candidate)
    {
        ArgumentNullException.ThrowIfNull(candidate);

        return candidate.Availability == Availability.Available
            ? MatchScore.Ok(1.0, "i disponueshëm")
            : MatchScore.Reject($"jo i disponueshëm ({candidate.Availability})");
    }
}

public sealed record WeightedStrategy(IMatchingStrategy Strategy, double Weight);

public sealed class CompositeMatchingStrategy : IMatchingStrategy
{
    private readonly IReadOnlyList<WeightedStrategy> _parts;

    public CompositeMatchingStrategy(IEnumerable<WeightedStrategy> parts)
    {
        ArgumentNullException.ThrowIfNull(parts);
        _parts = parts.ToList();
        if (_parts.Count == 0)
        {
            throw new ArgumentException("Kërkohet të paktën një strategji.", nameof(parts));
        }
        if (_parts.Any(p => p.Weight <= 0))
        {
            throw new ArgumentException("Të gjitha peshat duhet të jenë pozitive.", nameof(parts));
        }
    }

    public string Name => "Kompozit";

    public MatchScore Evaluate(CaseInfoDto caseInfo, VolunteerCandidate candidate)
    {
        ArgumentNullException.ThrowIfNull(caseInfo);
        ArgumentNullException.ThrowIfNull(candidate);

        double weighted = 0;
        double totalWeight = 0;
        var reasons = new List<string>();

        foreach (var part in _parts)
        {
            var score = part.Strategy.Evaluate(caseInfo, candidate);
            if (score.Disqualified)
            {
                return MatchScore.Reject($"{part.Strategy.Name}: {score.Reason}");
            }
            weighted += score.Value * part.Weight;
            totalWeight += part.Weight;
            reasons.Add($"{part.Strategy.Name}: {score.Reason}");
        }

        return MatchScore.Ok(weighted / totalWeight, string.Join("; ", reasons));
    }
}

public sealed class MatchingEngine
{
    private readonly IVolunteerRepository _volunteers;
    private readonly IMatchingStrategy _strategy;
    private readonly MatchingOptions _options;
    private readonly IClock _clock;

    public MatchingEngine(IVolunteerRepository volunteers, IMatchingStrategy strategy,
        IOptions<MatchingOptions> options, IClock clock)
    {
        _volunteers = volunteers;
        _strategy = strategy;
        _options = options.Value;
        _clock = clock;
    }

    public async Task<IReadOnlyList<RankedCandidate>> RankAsync(CaseInfoDto caseInfo, CancellationToken ct = default)
    {
        ArgumentNullException.ThrowIfNull(caseInfo);
        var now = _clock.UtcNow;
        var volunteers = await _volunteers.ListCandidatesAsync(ct);
        var candidates = volunteers.Select(v => ToCandidate(v, now)).ToList();
        return Rank(_strategy, _options, caseInfo, candidates);
    }

    /// <summary>Pjesa e pastër e renditjes (e testueshme pa bazë të dhënash).</summary>
    public static IReadOnlyList<RankedCandidate> Rank(IMatchingStrategy strategy, MatchingOptions options,
        CaseInfoDto caseInfo, IEnumerable<VolunteerCandidate> candidates)
    {
        ArgumentNullException.ThrowIfNull(strategy);
        ArgumentNullException.ThrowIfNull(options);
        ArgumentNullException.ThrowIfNull(caseInfo);
        ArgumentNullException.ThrowIfNull(candidates);

        return candidates
            .Select(c => new { Candidate = c, Score = strategy.Evaluate(caseInfo, c) })
            .Where(x => !x.Score.Disqualified && x.Score.Value >= options.MinScore)
            .OrderByDescending(x => x.Score.Value)
            .ThenBy(x => x.Candidate.Name)
            .Take(options.MaxInvitations)
            .Select(x => new RankedCandidate(x.Candidate.VolunteerId, x.Candidate.Name, x.Candidate.Email,
                Math.Round(x.Score.Value, 3), x.Score.Reason))
            .ToList();
    }

    private static VolunteerCandidate ToCandidate(Volunteer v, DateTime now)
    {
        var effective = SkillEligibility.EffectiveSkillIds(
            v.Skills.Select(s => (s.SkillId, s.Skill.RequiresCertification)),
            v.Certifications.Select(c => (c.SkillId, c.ExpiresOn)),
            now);

        return new VolunteerCandidate(v.Id, v.FullName, v.Email, v.BaseLatitude, v.BaseLongitude, v.Availability, effective);
    }
}
