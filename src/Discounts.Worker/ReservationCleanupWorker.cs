using Discounts.Application.Common.Interfaces;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;


namespace Discounts.Worker
{
    public class ReservationCleanupWorker : BackgroundService
    {
        private readonly IServiceScopeFactory _scopeFactory;
        private readonly ILogger<ReservationCleanupWorker> _logger;

        public ReservationCleanupWorker(IServiceScopeFactory scopeFactory, ILogger<ReservationCleanupWorker> logger)
        {
            _scopeFactory = scopeFactory;
            _logger = logger;
        }

        protected override async Task ExecuteAsync(CancellationToken stoppingToken)
        {
            _logger.LogInformation(">>> RESERVATION CLEANUP SERVICE STARTED <<<");


            while (!stoppingToken.IsCancellationRequested)
            {
                try
                {
                    using (var scope = _scopeFactory.CreateScope())
                    {
                        var service = scope.ServiceProvider.GetRequiredService<IReservationService>();

                        _logger.LogInformation("Worker: Starting cleanup cycle at {Time}", DateTime.Now);

                        await service.CleanupExpiredItemsAsync(stoppingToken);

                        _logger.LogInformation("Worker: Cycle completed successfully.");
                    }
                }
                catch (Exception ex)
                {
                    _logger.LogCritical(ex, "FATAL ERROR: The Cleanup Worker has crashed!");
                }

                await Task.Delay(TimeSpan.FromSeconds(30), stoppingToken);
            }
        }
    }

}
