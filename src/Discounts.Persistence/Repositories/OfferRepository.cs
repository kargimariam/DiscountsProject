using Discounts.Application.Common.Interfaces.Repositories;
using Discounts.Domain.Entities;
using Discounts.Domain.Enums;
using Microsoft.EntityFrameworkCore;

namespace Discounts.Persistence.Repositories
{
    public class OfferRepository : IOfferRepository
    {
        private readonly AppDbContext _context;
        public OfferRepository(AppDbContext context) => _context = context;

        public async Task AddAsync(Offer offer, CancellationToken ct) 
            => await _context.Offers.AddAsync(offer, ct);

        public async Task<Offer?> GetByIdAsync(int id, CancellationToken ct)
        { 
            return await _context.Offers.FirstOrDefaultAsync(o => o.Id == id, ct); 
        }

        public async Task<Offer?> GetByIdReadAsync(int id, CancellationToken ct)
            => await _context.Offers.AsNoTracking().FirstOrDefaultAsync(x => x.Id == id && !x.IsDeleted, ct);

        public async Task<List<Offer>> GetByMerchantIdAsync(string merchantId, CancellationToken ct)
            => await _context.Offers    
                .AsNoTracking()
                .IgnoreQueryFilters()
                .Where(o => o.MerchantId == merchantId)
                .Include(o => o.Category)
                .ToListAsync(ct);

        public async Task<List<Offer>> GetPublicOffersAsync(int? categoryId, decimal? minPrice, decimal? maxPrice, CancellationToken ct)
        {
            var query = _context.Offers.AsNoTracking()
                .Where(o => o.Status == OfferStatus.Approved && o.EndsAt > DateTime.UtcNow);

            if (categoryId.HasValue) query = query.Where(o => o.CategoryId == categoryId);
            if (minPrice.HasValue) query = query.Where(o => o.DiscountedPrice >= minPrice);
            if (maxPrice.HasValue) query = query.Where(o => o.DiscountedPrice <= maxPrice);

            return await query.ToListAsync(ct);
        }
        public async Task<List<Offer>> GetExpiredApprovedOffersAsync(DateTime now, CancellationToken ct)
        {
            return await _context.Offers
                .Where(o => o.Status == OfferStatus.Approved && o.EndsAt < now)
                .ToListAsync(ct);
        }
    }
}
