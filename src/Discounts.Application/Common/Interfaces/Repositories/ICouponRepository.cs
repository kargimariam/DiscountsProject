using Discounts.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Discounts.Application.Common.Interfaces.Repositories
{
    public interface ICouponRepository
    {
        Task AddAsync(Coupon coupon, CancellationToken ct);
        Task<string?> GetCodeByReservationIdAsync(int reservationId, CancellationToken ct);
        Task<List<Coupon>> GetMerchantSalesAsync(string merchantId, CancellationToken ct);
    }
}
