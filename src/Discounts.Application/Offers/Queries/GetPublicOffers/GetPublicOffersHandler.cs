using Discounts.Application.Common.Interfaces;
using Discounts.Application.Common.Interfaces.Repositories;
using Discounts.Application.Offers.Dtos;
using Discounts.Domain.Enums;
using Mapster;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Discounts.Application.Offers.Queries.GetPublicOffers
{
    public class GetPublicOffersHandler : IRequestHandler<GetPublicOffersQuery, List<OfferDto>>
    {
         private readonly IOfferRepository _offerRepo;
        public GetPublicOffersHandler(  IOfferRepository offerRepo) => 
            _offerRepo = offerRepo;

        public async Task<List<OfferDto>> Handle(GetPublicOffersQuery request, CancellationToken ct)
        {
            var offers = await _offerRepo.GetPublicOffersAsync(request.CategoryId, request.MinPrice, request.MaxPrice, ct);
            return offers.Adapt<List<OfferDto>>();
        }
    }
}
