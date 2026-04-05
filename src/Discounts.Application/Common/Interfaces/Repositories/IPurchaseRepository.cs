using Discounts.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Discounts.Application.Common.Interfaces.Repositories
{
    public interface IPurchaseRepository
    {
        Task AddAsync(Purchase purchase, CancellationToken ct);
        Task<decimal> GetTotalRevenueByMerchantAsync(string merchantId, CancellationToken ct);
    }
}
