using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Discounts.Application.Offers.Dtos
{
    public record MerchantSalesDto(
    string OfferTitle,
    string CustomerEmail,
    string CouponCode,
    DateTime Date,
    int Quantity,
    decimal TotalPaid
);
}
