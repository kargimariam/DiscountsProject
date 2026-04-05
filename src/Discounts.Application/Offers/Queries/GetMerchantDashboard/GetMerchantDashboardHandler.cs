using Discounts.Application.Common.Interfaces;
using Discounts.Application.Common.Interfaces.Repositories;
using Discounts.Application.Offers.Dtos;
using Discounts.Domain.Enums;
using MediatR;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Discounts.Application.Offers.Queries.GetMerchantDashboard
{
    public class GetMerchantDashboardHandler : IRequestHandler<GetMerchantDashboardQuery, MerchantDashboardDto>
    {
        private readonly IOfferRepository _offerRepo;
        private readonly IPurchaseRepository _purchaseRepo;
        public GetMerchantDashboardHandler(IOfferRepository offerRepository, IPurchaseRepository purchaseRepository)
        {
            _offerRepo = offerRepository;
            _purchaseRepo = purchaseRepository; 
        }
        public async Task<MerchantDashboardDto> Handle(GetMerchantDashboardQuery request, CancellationToken ct)
        {
            var offers = await _offerRepo.GetByMerchantIdAsync(request.MerchantId, ct);
            var revenue = await _purchaseRepo.GetTotalRevenueByMerchantAsync(request.MerchantId, ct);

            return new MerchantDashboardDto(
                ActiveOffers: offers.Count(o => o.Status == OfferStatus.Approved && o.EndsAt > DateTime.UtcNow),
                PendingOffers: offers.Count(o => o.Status == OfferStatus.Pending),
                ExpiredOffers: offers.Count(o => o.Status == OfferStatus.Expired || o.EndsAt <= DateTime.UtcNow),
                TotalVouchersSold: offers.Sum(o => o.SoldQuantity),
                TotalRevenue: revenue
            );
        }
    }
}
