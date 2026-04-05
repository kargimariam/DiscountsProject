using Discounts.Application.Common.Interfaces.Repositories;
using Discounts.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Discounts.Persistence.Repositories
{
    public class PurchaseRepository : IPurchaseRepository
    {
        private readonly AppDbContext _context;
        public PurchaseRepository(AppDbContext context) => _context = context;
        public async Task AddAsync(Purchase purchase, CancellationToken ct) => await _context.Purchases.AddAsync(purchase, ct);
        public async Task<decimal> GetTotalRevenueByMerchantAsync(string merchantId, CancellationToken ct)
        {
            return await _context.Purchases
                .Where(p => p.Offer.MerchantId == merchantId)
                .SumAsync(p => p.TotalPaid, ct);
        }
    }
}
