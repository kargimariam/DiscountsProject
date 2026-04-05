using Discounts.Application.Common.Exceptions;
using Discounts.Application.Common.Interfaces;
using Discounts.Application.Common.Interfaces.Repositories;
using Discounts.Domain.Entities;
using Discounts.Domain.Enums;
using MediatR;


namespace Discounts.Application.Offers.Commands.ApproveOffer
{
   

    public class ApproveOfferHandler : IRequestHandler<ApproveOfferCommand, Unit>
    {
        private readonly IOfferRepository _repository;
        private readonly IUnitOfWork _unitOfWork;

        public ApproveOfferHandler(IOfferRepository repository, IUnitOfWork unitOfWork)
        {
            _repository = repository;
            _unitOfWork = unitOfWork;
        }

        public async Task<Unit> Handle(ApproveOfferCommand request, CancellationToken ct)
        {
            var offer = await _repository.GetByIdAsync(request.Id, ct);

            if (offer == null) throw new NotFoundException(nameof(Offer), request.Id);

            offer.Status = OfferStatus.Approved;
            offer.ModeratedAt = DateTime.UtcNow;
            offer.ModeratedBy = request.AdminId;

            await _unitOfWork.SaveChangesAsync(ct);
            return Unit.Value;
        }
    }
}
