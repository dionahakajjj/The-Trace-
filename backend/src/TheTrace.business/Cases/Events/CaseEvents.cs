using Microsoft.Extensions.Logging;

namespace TheTrace.Business.Cases.Events;

// ============================================================================
// Moduli A · modeli Observer
//   Subjekti:  ICaseEventPublisher / CaseEventPublisher   (këtu, te moduli A)
//   Abonenti:  ICaseEventObserver                          (implementohet nga moduli B)
// Moduli A nuk njeh asnjë abonent konkret.
// ============================================================================

public enum CaseEventType
{
    CaseVerified,
    CaseActivated,
    CaseSuspended,
    CaseClosed
}

public sealed record CaseEvent(int CaseId, CaseEventType Type, DateTime OccurredAt, int ActorUserId);

public interface ICaseEventObserver
{
    Task OnCaseEventAsync(CaseEvent caseEvent, CancellationToken ct = default);
}

public interface ICaseEventPublisher
{
    void Subscribe(ICaseEventObserver observer);
    void Unsubscribe(ICaseEventObserver observer);
    Task PublishAsync(CaseEvent caseEvent, CancellationToken ct = default);
}

public sealed class CaseEventPublisher : ICaseEventPublisher
{
    private readonly List<ICaseEventObserver> _observers = new List<ICaseEventObserver>();
    private readonly object _lock = new object();
    private readonly ILogger<CaseEventPublisher> _logger;

    public CaseEventPublisher(ILogger<CaseEventPublisher> logger)
    {
        _logger = logger;
    }

    public void Subscribe(ICaseEventObserver observer)
    {
        ArgumentNullException.ThrowIfNull(observer);
        lock (_lock)
        {
            if (!_observers.Contains(observer))
            {
                _observers.Add(observer);
            }
        }
    }

    public void Unsubscribe(ICaseEventObserver observer)
    {
        ArgumentNullException.ThrowIfNull(observer);
        lock (_lock)
        {
            _observers.Remove(observer);
        }
    }

    /// <summary>Njofton të gjithë abonentët. Një abonent që dështon regjistrohet në log dhe nuk i pengon të tjerët.</summary>
    public async Task PublishAsync(CaseEvent caseEvent, CancellationToken ct = default)
    {
        ArgumentNullException.ThrowIfNull(caseEvent);

        ICaseEventObserver[] snapshot;
        lock (_lock)
        {
            snapshot = _observers.ToArray();
        }

        foreach (var observer in snapshot)
        {
            try
            {
                await observer.OnCaseEventAsync(caseEvent, ct);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Abonenti {Observer} dështoi për ngjarjen {Type} të rastit {CaseId}",
                    observer.GetType().Name, caseEvent.Type, caseEvent.CaseId);
            }
        }
    }
}