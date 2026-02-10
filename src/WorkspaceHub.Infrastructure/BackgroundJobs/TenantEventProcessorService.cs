using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using WorkspaceHub.Infrastructure.Messaging;

namespace WorkspaceHub.Infrastructure.BackgroundJobs;

public class TenantEventProcessorService : BackgroundService
{
    private readonly InMemoryMessageBus _messageBus;
    private readonly ILogger<TenantEventProcessorService> _logger;

    public TenantEventProcessorService(
        InMemoryMessageBus messageBus,
        ILogger<TenantEventProcessorService> logger)
    {
        _messageBus = messageBus;
        _logger = logger;
    }

    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        _logger.LogInformation("TenantEventProcessor started. Listening for tenant events...");

        while (!stoppingToken.IsCancellationRequested)
        {
            try
            {
                if (_messageBus.TryDequeue("tenant-events", out var message) && message is not null)
                {
                    _logger.LogInformation(
                        "Processing tenant event: {Message}", message);

                    await ProcessTenantEventAsync(message, stoppingToken);
                }
                else
                {
                    await Task.Delay(TimeSpan.FromSeconds(5), stoppingToken);
                }
            }
            catch (OperationCanceledException)
            {
                break;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error processing tenant event. Will retry...");
                await Task.Delay(TimeSpan.FromSeconds(10), stoppingToken);
            }
        }

        _logger.LogInformation("TenantEventProcessor stopped.");
    }

    private async Task ProcessTenantEventAsync(string message, CancellationToken cancellationToken)
    {
        await Task.Delay(100, cancellationToken);

        _logger.LogInformation("Tenant event processed successfully: {MessagePreview}",
            message.Length > 100 ? message[..100] + "..." : message);
    }
}
