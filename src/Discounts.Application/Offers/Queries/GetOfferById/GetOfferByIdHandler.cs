using Discounts.Application.Common.Exceptions;
using Discounts.Application.Common.Interfaces;
using Discounts.Application.Common.Interfaces.Repositories;
using Discounts.Application.Offers.Dtos;
using Discounts.Domain.Entities;
using Mapster;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Discounts.Application.Offers.Queries.GetOfferById
{

    public class GetOfferByIdHandler : IRequestHandler<GetOfferByIdQuery, OfferDto>
    {
        private readonly IOfferRepository _offerRepo;
        public GetOfferByIdHandler(IOfferRepository offerRepo)
        {
            _offerRepo = offerRepo;
        }

        public async Task<OfferDto> Handle(GetOfferByIdQuery request, CancellationToken ct)
        {
            var offer = await _offerRepo.GetByIdAsync(request.Id, ct);

            if (offer == null)
                throw new NotFoundException(nameof(Offer), request.Id);

            return offer.Adapt<OfferDto>();
        }
    }
}
