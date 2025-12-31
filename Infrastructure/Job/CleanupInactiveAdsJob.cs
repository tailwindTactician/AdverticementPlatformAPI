using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using Quartz;

namespace Infrastructure.Jobs
{
    [DisallowConcurrentExecution]
    public class CleanupInactiveAdsJob : IJob
    {
        private readonly ILogger<CleanupInactiveAdsJob> _logger;
        private readonly IServiceProvider _serviceProvider;

        public CleanupInactiveAdsJob(ILogger<CleanupInactiveAdsJob> logger, IServiceProvider serviceProvider)
        {
            _logger = logger;
            _serviceProvider = serviceProvider;
        }

        public async Task Execute(IJobExecutionContext context)
        {
            using var scope = _serviceProvider.CreateScope();
            var db = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();

            var cutoffDate = DateTime.UtcNow.AddDays(-7);

            var oldAds = await db.Advertisements
                .Where(a => !a.IsActive && a.CreatedAt < cutoffDate)
                .ToListAsync();

            if (oldAds.Any())
            {
                db.Advertisements.RemoveRange(oldAds);
                await db.SaveChangesAsync();

                _logger.LogInformation("Удалено {Count} старых неактивных объявлений.", oldAds.Count);
            }
        }
    }
}