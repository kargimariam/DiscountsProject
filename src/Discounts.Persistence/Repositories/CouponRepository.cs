using Discounts.Application.Common.Interfaces.Repositories;
using Discounts.Domain.Entities;
using Microsoft.EntityFrameworkCore;


namespace Discounts.Persistence.Repositories
{
    public class CouponRepository : ICouponRepository
    {
        private readonly AppDbContext _context;
        public CouponRepository(AppDbContext context) => _context = context;

        public async Task AddAsync(Coupon coupon, CancellationToken ct)
        {
            await _context.Coupons.AddAsync(coupon, ct);
        }

        public async Task<string?> GetCodeByReservationIdAsync(int reservationId, CancellationToken ct)
        {
            return await _context.Coupons
                .Where(c => c.Purchase.ReservationId == reservationId)
                .Select(c => c.Code)
                .FirstOrDefaultAsync(ct);
        }
        public async Task<List<Coupon>> GetMerchantSalesAsync(string merchantId, CancellationToken ct)
        {
            return await _context.Coupons
                    .Include(c => c.Purchase) 
                    .ThenInclude(p => p.Offer) 
                    .Where(c => c.Purchase.Offer.MerchantId == merchantId)
                    .OrderByDescending(c => c.CreatedAt)
                    .ToListAsync(ct);
        }
    }
}
