using Microsoft.Extensions.Logging.Abstractions;
using TheTrace.Business.Cases;
using TheTrace.Business.Cases.Events;
using TheTrace.Business.Shared;
using TheTrace.Data.Cases;
using Xunit;

namespace TheTrace.Business.Tests.Cases;

// Testet e Modulit A · Rastet dhe Operacionet (Diona Hakaj). Vetëm logjikë e pastër, pa bazë të dhënash.
public class CaseModuleTests
{
    [Theory]
    [InlineData(CaseStatus.Reported, CaseStatus.Verified)]
    [InlineData(CaseStatus.Reported, CaseStatus.Rejected)]
    [InlineData(CaseStatus.Verified, CaseStatus.Active)]
    [InlineData(CaseStatus.Verified, CaseStatus.Closed)]
    [InlineData(CaseStatus.Active, CaseStatus.Suspended)]
    [InlineData(CaseStatus.Active, CaseStatus.Closed)]
    [InlineData(CaseStatus.Suspended, CaseStatus.Active)]
    [InlineData(CaseStatus.Suspended, CaseStatus.Closed)]
    public void CaseStateMachine_AllowsValidTransitions(CaseStatus from, CaseStatus to)
    {
        Assert.True(CaseStateMachine.CanTransition(from, to));
        CaseStateMachine.EnsureTransition(from, to);
    }

    [Theory]
    [InlineData(CaseStatus.Reported, CaseStatus.Active)]
    [InlineData(CaseStatus.Reported, CaseStatus.Closed)]
    [InlineData(CaseStatus.Verified, CaseStatus.Suspended)]
    [InlineData(CaseStatus.Active, CaseStatus.Verified)]
    [InlineData(CaseStatus.Rejected, CaseStatus.Verified)]
    [InlineData(CaseStatus.Closed, CaseStatus.Active)]
    public void CaseStateMachine_RejectsInvalidTransitions(CaseStatus from, CaseStatus to)
    {
        Assert.False(CaseStateMachine.CanTransition(from, to));
        Assert.Throws<BusinessRuleException>(() => CaseStateMachine.EnsureTransition(from, to));
    }

    [Theory]
    [InlineData(CaseStatus.Rejected)]
    [InlineData(CaseStatus.Closed)]
    public void CaseStateMachine_TerminalStates_HaveNoExit(CaseStatus terminal)
    {
        foreach (var target in Enum.GetValues<CaseStatus>())
        {
            Assert.False(CaseStateMachine.CanTransition(terminal, target));
        }
    }

    [Fact]
    public void SearchAreaStateMachine_FollowsPlannedInProgressSearched()
    {
        Assert.True(SearchAreaStateMachine.CanTransition(AreaStatus.Planned, AreaStatus.InProgress));
        Assert.True(SearchAreaStateMachine.CanTransition(AreaStatus.InProgress, AreaStatus.Searched));
        Assert.True(SearchAreaStateMachine.CanTransition(AreaStatus.InProgress, AreaStatus.Planned));
        Assert.False(SearchAreaStateMachine.CanTransition(AreaStatus.Planned, AreaStatus.Searched));
        Assert.False(SearchAreaStateMachine.CanTransition(AreaStatus.Searched, AreaStatus.Planned));
        Assert.Throws<BusinessRuleException>(() =>
            SearchAreaStateMachine.EnsureTransition(AreaStatus.Searched, AreaStatus.InProgress));
    }

    [Fact]
    public void CaseCodeGenerator_FormatsWithYearAndPaddedSequence()
    {
        Assert.Equal("TR-2026-0001", CaseCodeGenerator.Format(2026, 1));
        Assert.Equal("TR-2026-0123", CaseCodeGenerator.Format(2026, 123));
        Assert.StartsWith(CaseCodeGenerator.Prefix(2026), CaseCodeGenerator.Format(2026, 5));
    }

    [Fact]
    public void CaseCodeGenerator_RejectsNonPositiveSequence()
    {
        Assert.Throws<ArgumentOutOfRangeException>(() => CaseCodeGenerator.Format(2026, 0));
    }

    [Fact]
    public void Privacy_RoundsCoordinatesToTwoDecimals()
    {
        Assert.Equal(42.66, Privacy.Approximate(42.662891));
        Assert.Equal(21.17, Privacy.Approximate(21.165432));
    }

    [Fact]
    public void Guard_Staff_AllowsCoordinatorAndAdministrator_RejectsVolunteer()
    {
        Guard.Staff(new ActorContext(1, "A", Roles.Coordinator));
        Guard.Staff(new ActorContext(2, "B", Roles.Administrator));
        Assert.Throws<ForbiddenException>(() => Guard.Staff(new ActorContext(3, "C", Roles.Volunteer)));
    }

    private static ReportMissingPersonRequest ValidReport() => new ReportMissingPersonRequest(
        "Filan Fisteku", 34, "M", "Veshur me xhaketë blu", new DateTime(2026, 5, 1, 10, 0, 0, DateTimeKind.Utc),
        "Brezovica", 42.2, 21.0, "Mirlinda Fisteku", "+38344123456", "motra", new List<int> { 1 }, null);

    [Fact]
    public void ReportValidator_AcceptsValidReport()
    {
        ReportValidator.Validate(ValidReport(), new DateTime(2026, 5, 1, 12, 0, 0, DateTimeKind.Utc));
    }

    [Fact]
    public void ReportValidator_RejectsFutureLastSeen()
    {
        var now = new DateTime(2026, 5, 1, 8, 0, 0, DateTimeKind.Utc);
        Assert.Throws<InvalidInputException>(() => ReportValidator.Validate(ValidReport(), now));
    }

    [Fact]
    public void ReportValidator_RejectsInvalidCoordinatesAndAge()
    {
        var now = new DateTime(2026, 5, 1, 12, 0, 0, DateTimeKind.Utc);
        Assert.Throws<InvalidInputException>(() => ReportValidator.Validate(ValidReport() with { LastSeenLatitude = 95 }, now));
        Assert.Throws<InvalidInputException>(() => ReportValidator.Validate(ValidReport() with { PersonAge = 200 }, now));
        Assert.Throws<InvalidInputException>(() => ReportValidator.Validate(ValidReport() with { PersonFullName = " " }, now));
    }

    [Theory]
    [InlineData(CaseStatus.Reported, true, false)]
    [InlineData(CaseStatus.Rejected, true, false)]
    [InlineData(CaseStatus.Closed, true, false)]
    [InlineData(CaseStatus.Verified, false, false)]
    [InlineData(CaseStatus.Verified, true, true)]
    [InlineData(CaseStatus.Active, true, true)]
    [InlineData(CaseStatus.Suspended, true, true)]
    public void Publication_OnlyPublishedAndVerifiedCasesAreVisible(CaseStatus status, bool published, bool expected)
    {
        var c = new RescueCase { Status = status, IsPublished = published };
        Assert.Equal(expected, CasePublicationService.IsPubliclyVisible(c));
    }

    private sealed class RecordingObserver : ICaseEventObserver
    {
        public List<CaseEvent> Received { get; } = new();

        public Task OnCaseEventAsync(CaseEvent caseEvent, CancellationToken ct = default)
        {
            Received.Add(caseEvent);
            return Task.CompletedTask;
        }
    }

    private sealed class FailingObserver : ICaseEventObserver
    {
        public Task OnCaseEventAsync(CaseEvent caseEvent, CancellationToken ct = default) =>
            throw new InvalidOperationException("dështim i simuluar");
    }

    private static CaseEventPublisher NewPublisher() => new CaseEventPublisher(NullLogger<CaseEventPublisher>.Instance);

    [Fact]
    public async Task Publisher_NotifiesAllSubscribedObservers()
    {
        var publisher = NewPublisher();
        var a = new RecordingObserver();
        var b = new RecordingObserver();
        publisher.Subscribe(a);
        publisher.Subscribe(b);

        await publisher.PublishAsync(new CaseEvent(7, CaseEventType.CaseActivated, DateTime.UtcNow, 1));

        Assert.Single(a.Received);
        Assert.Single(b.Received);
        Assert.Equal(7, a.Received[0].CaseId);
    }

    [Fact]
    public async Task Publisher_DoesNotNotifyUnsubscribedObserver()
    {
        var publisher = NewPublisher();
        var a = new RecordingObserver();
        publisher.Subscribe(a);
        publisher.Unsubscribe(a);

        await publisher.PublishAsync(new CaseEvent(1, CaseEventType.CaseClosed, DateTime.UtcNow, 1));

        Assert.Empty(a.Received);
    }

    [Fact]
    public async Task Publisher_FailingObserverDoesNotBlockOthers()
    {
        var publisher = NewPublisher();
        var good = new RecordingObserver();
        publisher.Subscribe(new FailingObserver());
        publisher.Subscribe(good);

        await publisher.PublishAsync(new CaseEvent(1, CaseEventType.CaseSuspended, DateTime.UtcNow, 1));

        Assert.Single(good.Received);
    }
}
