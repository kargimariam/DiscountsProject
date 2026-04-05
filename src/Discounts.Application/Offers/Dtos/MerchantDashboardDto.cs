using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Discounts.Application.Offers.Dtos
{
    public record MerchantDashboardDto(
    int ActiveOffers,
    int PendingOffers,
    int ExpiredOffers,
    int TotalVouchersSold,
    decimal TotalRevenue
    );
}
