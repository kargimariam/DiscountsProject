using Discounts.Application.Common.Exceptions;
using Discounts.Application.Common.Interfaces;
using Discounts.Application.Common.Interfaces.Repositories;
using Discounts.Application.Offers.Commands.CreateOffer;
using Discounts.Domain.Entities;
using FluentAssertions;
using Microsoft.Extensions.Logging;
using Moq;

namespace Discounts.Application.Tests.Offers;

public class CreateOfferHandlerTests
{
    private readonly Mock<IOfferRepository> _offerRepo;
    private readonly Mock<ICategoryRepository> _categoryRepo;
    private readonly Mock<IGlobalSettingsRepository> _settingsRepo;
    private readonly Mock<IUnitOfWork> _unitOfWork;
    private readonly Mock<ICurrentUserService> _currentUser;
    private readonly Mock<ILogger<CreateOfferHandler>> _logger;
    private readonly CreateOfferHandler _handler;

    public CreateOfferHandlerTests()
    {
        _offerRepo = new Mock<IOfferRepository>();
        _categoryRepo = new Mock<ICategoryRepository>();
        _settingsRepo = new Mock<IGlobalSettingsRepository>();
        _unitOfWork = new Mock<IUnitOfWork>();
        _currentUser = new Mock<ICurrentUserService>();
        _logger = new Mock<ILogger<CreateOfferHandler>>();

        _handler = new CreateOfferHandler(
            _offerRepo.Object,
            _categoryRepo.Object,
            _settingsRepo.Object,
            _unitOfWork.Object,
            _currentUser.Object,
            _logger.Object);
    }

    private CreateOfferCommand CreateValidCommand() => new()
    {
        Title = "50% Off Pizza",
        Description = "Half price on all pizzas",
        Terms = "Valid weekdays only",
        OriginalPrice = 20m,
        DiscountedPrice = 10m,
        CategoryId = 1,
        TotalQuantity = 100,
        StartsAt = DateTime.UtcNow,
        EndsAt = DateTime.UtcNow.AddDays(7)
    };

    [Fact]
    public async Task Handle_ValidCommand_CreatesOfferAndReturnsId()
    {
        // Arrange
        _currentUser.Setup(x => x.UserId).Returns("merchant-1");
        _categoryRepo.Setup(x => x.ExistsAsync(1, It.IsAny<CancellationToken>())).ReturnsAsync(true);
        _settingsRepo.Setup(x => x.GetAsync(It.IsAny<CancellationToken>()))
            .ReturnsAsync(new GlobalSetting { MerchantEditPeriodHours = 48 });

        var command = CreateValidCommand();

        // Act
        var result = await _handler.Handle(command, CancellationToken.None);

        // Assert
        _offerRepo.Verify(x => x.AddAsync(It.IsAny<Offer>(), It.IsAny<CancellationToken>()), Times.Once);
        _unitOfWork.Verify(x => x.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Once);
    }

    [Fact]
    public async Task Handle_NoLoggedInUser_ThrowsUnauthorizedException()
    {
        // Arrange
        _currentUser.Setup(x => x.UserId).Returns((string?)null);
        var command = CreateValidCommand();

        // Act
        var act = () => _handler.Handle(command, CancellationToken.None);

        // Assert
        await act.Should().ThrowAsync<UnauthorizedException>();
    }

    [Fact]
    public async Task Handle_InvalidCategory_ThrowsNotFoundException()
    {
        // Arrange
        _currentUser.Setup(x => x.UserId).Returns("merchant-1");
        _categoryRepo.Setup(x => x.ExistsAsync(1, It.IsAny<CancellationToken>())).ReturnsAsync(false);

        var command = CreateValidCommand();

        // Act
        var act = () => _handler.Handle(command, CancellationToken.None);

        // Assert
        await act.Should().ThrowAsync<NotFoundException>();
    }

    [Fact]
    public async Task Handle_NoSettings_UsesDefaultEditPeriod()
    {
        // Arrange
        _currentUser.Setup(x => x.UserId).Returns("merchant-1");
        _categoryRepo.Setup(x => x.ExistsAsync(1, It.IsAny<CancellationToken>())).ReturnsAsync(true);
        _settingsRepo.Setup(x => x.GetAsync(It.IsAny<CancellationToken>())).ReturnsAsync((GlobalSetting?)null);

        var command = CreateValidCommand();

        // Act
        await _handler.Handle(command, CancellationToken.None);

        // Assert — should not throw, uses default 24h
        _offerRepo.Verify(x => x.AddAsync(
            It.Is<Offer>(o => o.EditableUntil > DateTime.UtcNow.AddHours(23)),
            It.IsAny<CancellationToken>()), Times.Once);
    }

    [Fact]
    public async Task Handle_SetsCorrectOfferProperties()
    {
        // Arrange
        _currentUser.Setup(x => x.UserId).Returns("merchant-1");
        _categoryRepo.Setup(x => x.ExistsAsync(1, It.IsAny<CancellationToken>())).ReturnsAsync(true);
        _settingsRepo.Setup(x => x.GetAsync(It.IsAny<CancellationToken>()))
            .ReturnsAsync(new GlobalSetting { MerchantEditPeriodHours = 24 });

        var command = CreateValidCommand();
        Offer? savedOffer = null;
        _offerRepo.Setup(x => x.AddAsync(It.IsAny<Offer>(), It.IsAny<CancellationToken>()))
            .Callback<Offer, CancellationToken>((o, _) => savedOffer = o);

        // Act
        await _handler.Handle(command, CancellationToken.None);

        // Assert
        savedOffer.Should().NotBeNull();
        savedOffer!.MerchantId.Should().Be("merchant-1");
        savedOffer.Title.Should().Be("50% Off Pizza");
        savedOffer.OriginalPrice.Should().Be(20m);
        savedOffer.DiscountedPrice.Should().Be(10m);
        savedOffer.TotalQuantity.Should().Be(100);
        savedOffer.AvailableQuantity.Should().Be(100);
        savedOffer.Status.Should().Be(Domain.Enums.OfferStatus.Pending);
    }
}
