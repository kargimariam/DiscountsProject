using Discounts.Application.Offers.Dtos;

namespace Discounts.Mvc.Models
{
    public class MerchantDashboardViewModel
    {
        public MerchantDashboardDto Stats { get; set; } = default!;
        public List<OfferDto> Offers { get; set; } = new();
    }
}
