using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Discounts.Application.Coupons.Dtos
{
    public record MyCouponDto(
        int Id,
        string OfferTitle,
        string Code,
        string Status,
        DateTime ExpiryDate,
        int Quantity
    );
}
