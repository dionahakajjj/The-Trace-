using TheTrace.Business.Volunteers;

namespace TheTrace.Presentation.Workers;

/// <summary>Çdo minutë shënon si "Expired" ftesat në pritje që e kanë kaluar afatin.</summary>
public sealed class InvitationExpiryWorker : BackgroundService
{
    private readonly IServiceScopeFactory _scopeFactory;
    private readonly ILogger<InvitationExpiryWorker> _logger;

    public InvitationExpiryWorker(IServiceScopeFactory scopeFactory, ILogger<InvitationExpiryWorker> logger)
    {
        _scopeFactory = scopeFactory;
        _logger = logger;
    }

    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        using var timer = new PeriodicTimer(TimeSpan.FromMinutes(1));
        while (await timer.WaitForNextTickAsync(stoppingToken))
        {
            try
            {
                using var scope = _scopeFactory.CreateScope();
                var mobilization = scope.ServiceProvider.GetRequiredService<IMobilizationService>();
                var count = await mobilization.ExpireOverdueAsync(stoppingToken);
                if (count > 0)
                {
                    _logger.LogInformation("{Count} ftesa skaduan.", count);
                }
            }
            catch (OperationCanceledException)
            {
                break;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Skadimi i ftesave dështoi.");
            }
        }
    }
}
