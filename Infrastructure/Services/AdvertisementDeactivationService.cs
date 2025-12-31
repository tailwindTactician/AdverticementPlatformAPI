using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;

namespace Infrastructure.Services
{
    public class AdvertisementDeactivationService : BackgroundService
    {
        private readonly ILogger<AdvertisementDeactivationService> _logger;
        private readonly IServiceProvider _serviceProvider;
        private readonly TimeSpan _period = TimeSpan.FromMinutes(1);

        public AdvertisementDeactivationService(
            ILogger<AdvertisementDeactivationService> logger,
            IServiceProvider serviceProvider)
        {
            _logger = logger;
            _serviceProvider = serviceProvider;
        }

        protected override async Task ExecuteAsync(CancellationToken stoppingToken)
        {
            while (!stoppingToken.IsCancellationRequested)
            {
                using var scope = _serviceProvider.CreateScope();
                var context = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();

                var expiredAds = await context.Advertisements
                    .Where(a => a.IsActive && a.ExpiresAt.HasValue && a.ExpiresAt.Value < DateTime.UtcNow)
                    .ToListAsync(stoppingToken);

                if (expiredAds.Any())
                {
                    foreach (var ad in expiredAds)
                    {
                        ad.IsActive = false;
                    }

                    await context.SaveChangesAsync(stoppingToken);
                    _logger.LogInformation("Деактивировано {Count} просроченных объявлений.", expiredAds.Count);
                }

                await Task.Delay(_period, stoppingToken);
            }
        }
    }
}