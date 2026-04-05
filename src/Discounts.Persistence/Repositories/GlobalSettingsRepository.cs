using Discounts.Application.Common.Interfaces.Repositories;
using Discounts.Domain.Entities;
using Microsoft.EntityFrameworkCore;


namespace Discounts.Persistence.Repositories
{
    public class GlobalSettingsRepository : IGlobalSettingsRepository
    {
        private readonly AppDbContext _context;
        public GlobalSettingsRepository(AppDbContext context) => _context = context;

        public async Task<GlobalSetting?> GetAsync(CancellationToken ct)
        {
            return await _context.GlobalSettings.FirstOrDefaultAsync(ct);
        }
    }
}
