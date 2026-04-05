using Discounts.Application.Common.Exceptions;
using Discounts.Application.Common.Interfaces;
using Discounts.Application.Common.Interfaces.Repositories;
using MediatR;
using Microsoft.EntityFrameworkCore;


namespace Discounts.Application.Offers.Commands.UpdateOffer
{
    public class UpdateOfferHandler : IRequestHandler<UpdateOfferCommand>
    {
        private readonly IOfferRepository _offerRepo;
        private readonly IUnitOfWork _unitOfWork;
        private readonly ICurrentUserService _currentUser;


        public UpdateOfferHandler(IOfferRepository offerRepo, IUnitOfWork unitOfWork, ICurrentUserService currentUser)
        {
            _offerRepo = offerRepo;
            _unitOfWork = unitOfWork;
            _currentUser = currentUser;
        }

        public async Task Handle(UpdateOfferCommand request, CancellationToken ct)
        {
            var offer = await _offerRepo.GetByIdAsync(request.Id, ct);
            if (offer == null) throw new NotFoundException("Offer", request.Id);

            if (offer.MerchantId != _currentUser.UserId)
                throw new ForbiddenException("Ownership required.");

            if (DateTime.UtcNow > offer.EditableUntil)
                throw new BusinessException("Edit period expired.");

            offer.Title = request.Title;
            offer.Description = request.Description;
            offer.Terms = request.Terms;
            offer.DiscountedPrice = request.DiscountedPrice;

            await _unitOfWork.SaveChangesAsync(ct);
        }
    }
}
