using Discounts.Application.Common.Interfaces;


namespace Discounts.Worker.BackgroundJobs
{
    public class CleanupWorker : BackgroundService
    {
        private readonly IServiceScopeFactory _scopeFactory;

        public CleanupWorker(IServiceScopeFactory scopeFactory) => _scopeFactory = scopeFactory;

        protected override async Task ExecuteAsync(CancellationToken stoppingToken)
        {
            while (!stoppingToken.IsCancellationRequested)
            {
                using (var scope = _scopeFactory.CreateScope())
                {
                    var cleanupService = scope.ServiceProvider.GetRequiredService<IReservationService>();
                    await cleanupService.CleanupExpiredItemsAsync(stoppingToken);
                }

                await Task.Delay(TimeSpan.FromMinutes(1), stoppingToken);
            }
        }
    }
}
