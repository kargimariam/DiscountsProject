using Discounts.Application.Common.Exceptions;
using Discounts.Application.Common.Interfaces;
using Discounts.Application.Common.Interfaces.Repositories;
using Discounts.Domain.Enums;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Discounts.Application.Offers.Commands.RejectOffer
{
    public class RejectOfferHandler : IRequestHandler<RejectOfferCommand>
    {
        private readonly IOfferRepository _offerRepo;
        private readonly IUnitOfWork _unitOfWork;
        public RejectOfferHandler(IOfferRepository offerRepo, IUnitOfWork unitOfWork)
        {
            _offerRepo = offerRepo;
            _unitOfWork = unitOfWork;
        }

        public async Task Handle(RejectOfferCommand request, CancellationToken ct)
        {
            var offer = await _offerRepo.GetByIdAsync(request.OfferId, ct);
            if (offer == null) throw new NotFoundException("Offer", request.OfferId);

            offer.Status = OfferStatus.Rejected;
            offer.RejectionReason = request.Reason;

            await _unitOfWork.SaveChangesAsync(ct);
        }
    }
}
