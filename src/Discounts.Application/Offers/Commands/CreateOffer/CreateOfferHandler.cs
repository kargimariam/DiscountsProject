using Discounts.Application.Common.Exceptions;
using Discounts.Application.Common.Interfaces;
using Discounts.Application.Common.Interfaces.Repositories;
using Discounts.Domain.Entities;
using Discounts.Domain.Enums;
using MediatR;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace Discounts.Application.Offers.Commands.CreateOffer
{

    public class CreateOfferHandler : IRequestHandler<CreateOfferCommand, int>
    {
        private readonly IOfferRepository _offerRepo;
        private readonly ICategoryRepository _categoryRepo;
        private readonly IGlobalSettingsRepository _settingsRepo;
        private readonly IUnitOfWork _unitOfWork;
        private readonly ICurrentUserService _currentUserService;
        private readonly ILogger<CreateOfferHandler> _logger;

        public CreateOfferHandler(
            IOfferRepository offerRepo,
            ICategoryRepository categoryRepo,
            IGlobalSettingsRepository settingsRepo,
            IUnitOfWork unitOfWork,
            ICurrentUserService currentUserService,
            ILogger<CreateOfferHandler> logger)
        {
            _offerRepo = offerRepo;
            _categoryRepo = categoryRepo;
            _settingsRepo = settingsRepo;
            _unitOfWork = unitOfWork;
            _currentUserService = currentUserService;
            _logger = logger;
        }
        public async Task<int> Handle(CreateOfferCommand request, CancellationToken ct)
        {
            var userId = _currentUserService.UserId;
            if (string.IsNullOrEmpty(userId)) throw new UnauthorizedException("Login required.");

            if (!await _categoryRepo.ExistsAsync(request.CategoryId, ct))
                throw new NotFoundException("Category", request.CategoryId);

            var settings = await _settingsRepo.GetAsync(ct);
            int editHours = settings?.MerchantEditPeriodHours ?? 24;

            var offer = new Offer
            {
                MerchantId = userId!,
                Title = request.Title,
                Description = request.Description,
                Terms = request.Terms,
                OriginalPrice = request.OriginalPrice,
                DiscountedPrice = request.DiscountedPrice,
                CategoryId = request.CategoryId,
                TotalQuantity = request.TotalQuantity,
                AvailableQuantity = request.TotalQuantity,
                StartsAt = request.StartsAt,
                EndsAt = request.EndsAt,
                Status = OfferStatus.Pending,
                EditableUntil = DateTime.UtcNow.AddHours(editHours),
                CreatedAt = DateTime.UtcNow
            };

            await _offerRepo.AddAsync(offer, ct);
            await _unitOfWork.SaveChangesAsync(ct);

            _logger.LogInformation("MERCHANT EVENT: Merchant {UserId} created Offer {OfferId}", userId, offer.Id);

            return offer.Id;
        }
    }
}