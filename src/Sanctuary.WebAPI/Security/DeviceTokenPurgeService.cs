using System;
using System.Threading;
using System.Threading.Tasks;

using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;

namespace Sanctuary.WebAPI.Security;

/// <summary>Deletes device tokens that can never work again, shortly after start and then once a day.</summary>
public sealed class DeviceTokenPurgeService : BackgroundService
{
    /// <summary>Long enough that the Login server, which runs the migrations, has made the table on a fresh install.</summary>
    private static readonly TimeSpan FirstRunDelay = TimeSpan.FromMinutes(1);

    private static readonly TimeSpan Interval = TimeSpan.FromDays(1);

    private readonly DeviceTokenStore _deviceTokens;
    private readonly ILogger _logger;

    public DeviceTokenPurgeService(DeviceTokenStore deviceTokens, ILogger<DeviceTokenPurgeService> logger)
    {
        _deviceTokens = deviceTokens;
        _logger = logger;
    }

    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        try
        {
            await Task.Delay(FirstRunDelay, stoppingToken);

            while (true)
            {
                try
                {
                    var deleted = await _deviceTokens.PurgeAsync(stoppingToken);

                    if (deleted > 0)
                        _logger.LogInformation("Deleted {Count} expired or revoked device tokens.", deleted);
                }
                catch (Exception exception) when (exception is not OperationCanceledException)
                {
                    // Never let a failed purge stop WebAPI: an unhandled exception here would end the host.
                    _logger.LogError(exception, "Failed to delete expired device tokens. Trying again in {Interval}.", Interval);
                }

                await Task.Delay(Interval, stoppingToken);
            }
        }
        catch (OperationCanceledException)
        {
        }
    }
}
