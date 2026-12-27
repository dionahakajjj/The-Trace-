using TheTrace.Business.Cases;
using TheTrace.Business.Shared;
using TheTrace.Business.Volunteers;
using TheTrace.Business.Volunteers.Matching;
using TheTrace.Data.Volunteers;
using Xunit;

namespace TheTrace.Business.Tests.Volunteers;

// Testet e Modulit B · Vullnetarët dhe Mobilizimi (Eliza Halili). Vetëm logjikë e pastër.
public class VolunteerModuleTests
{
    private static CaseInfoDto Case(params int[] skills) =>
        new CaseInfoDto(1, "TR-2026-0001", "Active", "High", 42.66, 21.17, skills);

    private static VolunteerCandidate Cand(int id, string name, double? lat, double? lng,
        Availability availability, params int[] skills) =>
        new VolunteerCandidate(id, name, $"{name}@example.org", lat, lng, availability, skills);

    // ---- Makinat e gjendjeve ----

    [Theory]
    [InlineData(ApplicationStatus.Submitted, ApplicationStatus.UnderReview)]
    [InlineData(ApplicationStatus.Submitted, ApplicationStatus.Rejected)]
    [InlineData(ApplicationStatus.UnderReview, ApplicationStatus.Approved)]
    [InlineData(ApplicationStatus.UnderReview, ApplicationStatus.Rejected)]
    public void ApplicationStateMachine_AllowsValidTransitions(ApplicationStatus from, ApplicationStatus to)
    {
        Assert.True(ApplicationStateMachine.CanTransition(from, to));
        ApplicationStateMachine.EnsureTransition(from, to);
    }

    [Theory]
    [InlineData(ApplicationStatus.Submitted, ApplicationStatus.Approved)]
    [InlineData(ApplicationStatus.Approved, ApplicationStatus.Rejected)]
    [InlineData(ApplicationStatus.Rejected, ApplicationStatus.Approved)]
    public void ApplicationStateMachine_BlocksSkippingReviewAndTerminalExits(ApplicationStatus from, ApplicationStatus to)
    {
        Assert.Throws<BusinessRuleException>(() => ApplicationStateMachine.EnsureTransition(from, to));
    }

    [Theory]
    [InlineData(InvitationStatus.Pending, InvitationStatus.Accepted)]
    [InlineData(InvitationStatus.Pending, InvitationStatus.Declined)]
    [InlineData(InvitationStatus.Pending, InvitationStatus.Expired)]
    [InlineData(InvitationStatus.Pending, InvitationStatus.Cancelled)]
    [InlineData(InvitationStatus.Accepted, InvitationStatus.Cancelled)]
    public void InvitationStateMachine_AllowsValidTransitions(InvitationStatus from, InvitationStatus to)
    {
        Assert.True(InvitationStateMachine.CanTransition(from, to));
    }

    [Theory]
    [InlineData(InvitationStatus.Declined, InvitationStatus.Accepted)]
    [InlineData(InvitationStatus.Expired, InvitationStatus.Accepted)]
    [InlineData(InvitationStatus.Cancelled, InvitationStatus.Pending)]
    [InlineData(InvitationStatus.Accepted, InvitationStatus.Declined)]
    public void InvitationStateMachine_BlocksInvalidTransitions(InvitationStatus from, InvitationStatus to)
    {
        Assert.Throws<BusinessRuleException>(() => InvitationStateMachine.EnsureTransition(from, to));
    }

    // ---- Haversine ----

    [Fact]
    public void Haversine_SamePointIsZero() =>
        Assert.Equal(0.0, Haversine.DistanceKm(42.66, 21.17, 42.66, 21.17), 6);

    [Fact]
    public void Haversine_IsSymmetric()
    {
        var ab = Haversine.DistanceKm(42.66, 21.17, 42.21, 20.74);
        var ba = Haversine.DistanceKm(42.21, 20.74, 42.66, 21.17);
        Assert.Equal(ab, ba, 6);
    }

    [Fact]
    public void Haversine_PrishtinaToPrizren_IsAboutSixtyKm()
    {
        var d = Haversine.DistanceKm(42.6629, 21.1655, 42.2139, 20.7397);
        Assert.InRange(d, 55, 70);
    }

    [Fact]
    public void Haversine_RejectsOutOfRangeCoordinates()
    {
        Assert.Throws<ArgumentOutOfRangeException>(() => Haversine.DistanceKm(91, 0, 0, 0));
        Assert.Throws<ArgumentOutOfRangeException>(() => Haversine.DistanceKm(0, 181, 0, 0));
    }

    // ---- Aftësitë efektive ----

    [Fact]
    public void SkillEligibility_CertifiedSkillNeedsValidCertificate()
    {
        var now = new DateTime(2026, 6, 1);
        var skills = new[] { (1, true), (2, false) };

        var expired = SkillEligibility.EffectiveSkillIds(skills, new (int?, DateTime)[] { (1, new DateTime(2026, 1, 1)) }, now);
        Assert.DoesNotContain(1, expired);
        Assert.Contains(2, expired);

        var valid = SkillEligibility.EffectiveSkillIds(skills, new (int?, DateTime)[] { (1, new DateTime(2027, 1, 1)) }, now);
        Assert.Contains(1, valid);

        var none = SkillEligibility.EffectiveSkillIds(skills, Array.Empty<(int?, DateTime)>(), now);
        Assert.DoesNotContain(1, none);
    }

    // ---- Strategjitë ----

    [Fact]
    public void SkillStrategy_ScoresFractionOfMatchedSkills()
    {
        var score = new SkillMatchStrategy().Evaluate(Case(1, 2), Cand(1, "A", null, null, Availability.Available, 1));
        Assert.False(score.Disqualified);
        Assert.Equal(0.5, score.Value, 6);
    }

    [Fact]
    public void SkillStrategy_DisqualifiesWhenNoRequiredSkillMatches()
    {
        var score = new SkillMatchStrategy().Evaluate(Case(1), Cand(1, "A", null, null, Availability.Available, 9));
        Assert.True(score.Disqualified);
    }

    [Fact]
    public void SkillStrategy_NoRequiredSkillsMeansFullScore()
    {
        var score = new SkillMatchStrategy().Evaluate(Case(), Cand(1, "A", null, null, Availability.Available));
        Assert.Equal(1.0, score.Value, 6);
    }

    [Fact]
    public void ProximityStrategy_NearIsHigherThanFar_AndBeyondMaxIsDisqualified()
    {
        var strategy = new ProximityStrategy(100);
        var near = strategy.Evaluate(Case(), Cand(1, "N", 42.67, 21.17, Availability.Available));
        var far = strategy.Evaluate(Case(), Cand(2, "F", 42.21, 20.74, Availability.Available));
        var tooFar = strategy.Evaluate(Case(), Cand(3, "T", 40.0, 20.0, Availability.Available));

        Assert.True(near.Value > far.Value);
        Assert.False(far.Disqualified);
        Assert.True(tooFar.Disqualified);
    }

    [Fact]
    public void ProximityStrategy_UnknownLocationGetsNeutralScore()
    {
        var score = new ProximityStrategy(100).Evaluate(Case(), Cand(1, "A", null, null, Availability.Available));
        Assert.False(score.Disqualified);
        Assert.Equal(ProximityStrategy.UnknownLocationScore, score.Value, 6);
    }

    [Theory]
    [InlineData(Availability.Available, false)]
    [InlineData(Availability.Unavailable, true)]
    [InlineData(Availability.OnMission, true)]
    public void AvailabilityStrategy_OnlyAvailableVolunteersQualify(Availability availability, bool disqualified)
    {
        var score = new AvailabilityStrategy().Evaluate(Case(), Cand(1, "A", null, null, availability));
        Assert.Equal(disqualified, score.Disqualified);
    }

    private static CompositeMatchingStrategy DefaultComposite() => new CompositeMatchingStrategy(new[]
    {
        new WeightedStrategy(new SkillMatchStrategy(), 0.5),
        new WeightedStrategy(new ProximityStrategy(100), 0.3),
        new WeightedStrategy(new AvailabilityStrategy(), 0.2)
    });

    [Fact]
    public void Composite_AnyDisqualificationDisqualifiesCandidate()
    {
        var score = DefaultComposite().Evaluate(Case(1), Cand(1, "A", 42.66, 21.17, Availability.Unavailable, 1));
        Assert.True(score.Disqualified);
    }

    [Fact]
    public void Composite_PerfectCandidateScoresOne()
    {
        var score = DefaultComposite().Evaluate(Case(1), Cand(1, "A", 42.66, 21.17, Availability.Available, 1));
        Assert.Equal(1.0, score.Value, 3);
    }

    [Fact]
    public void Composite_RejectsEmptyOrNonPositiveWeights()
    {
        Assert.Throws<ArgumentException>(() => new CompositeMatchingStrategy(Array.Empty<WeightedStrategy>()));
        Assert.Throws<ArgumentException>(() =>
            new CompositeMatchingStrategy(new[] { new WeightedStrategy(new AvailabilityStrategy(), 0) }));
    }

    // ---- Renditja ----

    [Fact]
    public void Engine_RanksBestFirst_AndExcludesDisqualified()
    {
        var candidates = new[]
        {
            Cand(1, "Far", 42.21, 20.74, Availability.Available, 1),
            Cand(2, "Near", 42.67, 21.17, Availability.Available, 1),
            Cand(3, "Busy", 42.66, 21.17, Availability.OnMission, 1),
            Cand(4, "NoSkill", 42.66, 21.17, Availability.Available, 9)
        };

        var ranked = MatchingEngine.Rank(DefaultComposite(), new MatchingOptions(), Case(1), candidates);

        Assert.Equal(new[] { 2, 1 }, ranked.Select(r => r.VolunteerId).ToArray());
        Assert.True(ranked[0].Score >= ranked[1].Score);
    }

    [Fact]
    public void Engine_RespectsMaxInvitationsAndMinScore()
    {
        var candidates = Enumerable.Range(1, 30)
            .Select(i => Cand(i, $"V{i:00}", 42.66, 21.17, Availability.Available, 1)).ToList();

        var limited = MatchingEngine.Rank(DefaultComposite(), new MatchingOptions { MaxInvitations = 5 }, Case(1), candidates);
        Assert.Equal(5, limited.Count);

        var strict = MatchingEngine.Rank(DefaultComposite(), new MatchingOptions { MinScore = 1.1 }, Case(1), candidates);
        Assert.Empty(strict);
    }

    // ---- Siguria ----

    [Fact]
    public void TokenHasher_IsDeterministicAndTokensAreUnique()
    {
        Assert.Equal(TokenHasher.Sha256Hex("abc"), TokenHasher.Sha256Hex("abc"));
        Assert.NotEqual(TokenHasher.Sha256Hex("abc"), TokenHasher.Sha256Hex("abd"));
        Assert.NotEqual(TokenHasher.NewToken(), TokenHasher.NewToken());
        Assert.Equal(64, TokenHasher.Sha256Hex("x").Length);
    }

    [Fact]
    public void PasswordHasher_VerifiesCorrectPasswordOnly()
    {
        var hasher = new Pbkdf2PasswordHasher();
        var hash = hasher.Hash("Fjalekalim-i-Forte-1!");
        Assert.True(hasher.Verify("Fjalekalim-i-Forte-1!", hash));
        Assert.False(hasher.Verify("gabim", hash));
        Assert.False(hasher.Verify("x", "nuk-eshte-hash"));
        Assert.NotEqual(hash, hasher.Hash("Fjalekalim-i-Forte-1!"));
    }
}
