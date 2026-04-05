using Discounts.Application.Common.Interfaces;
using Discounts.Application.Common.Interfaces.Repositories;
using Discounts.Application.Offers.Dtos;
using Mapster;
using MediatR;
using Microsoft.EntityFrameworkCore;


namespace Discounts.Application.Offers.Queries.GetMerchantOffers
{
    public class GetMerchantOffersHandler : IRequestHandler<GetMerchantOffersQuery, List<OfferDto>>
    {
        private readonly IOfferRepository _offerRepo;
        private readonly ICurrentUserService _currentUser;

        public GetMerchantOffersHandler(IOfferRepository offerRepo, ICurrentUserService currentUser)
        {
            _offerRepo = offerRepo;
            _currentUser = currentUser;
        }

        public async Task<List<OfferDto>> Handle(GetMerchantOffersQuery request, CancellationToken ct)
        {
            var merchantId = _currentUser.UserId;

            var offers = await _offerRepo.GetByMerchantIdAsync(merchantId!, ct);

            return offers.Adapt<List<OfferDto>>();
        }
    }
}
