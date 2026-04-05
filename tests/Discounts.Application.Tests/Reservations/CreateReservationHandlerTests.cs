using Discounts.Application.Common.Exceptions;
using Discounts.Application.Common.Interfaces;
using Discounts.Application.Common.Interfaces.Repositories;
using Discounts.Application.Reservations.Commands.CreateReservation;
using Discounts.Domain.Entities;
using Discounts.Domain.Enums;
using FluentAssertions;
using Microsoft.Extensions.Logging;
using Moq;

namespace Discounts.Application.Tests.Reservations;

public class CreateReservationHandlerTests
{
    private readonly Mock<IOfferRepository> _offerRepo;
    private readonly Mock<IReservationRepository> _reservationRepo;
    private readonly Mock<IGlobalSettingsRepository> _settingsRepo;
    private readonly Mock<IUnitOfWork> _unitOfWork;
    private readonly Mock<ICurrentUserService> _currentUser;
    private readonly Mock<ILogger<CreateReservationHandler>> _logger;
    private readonly CreateReservationHandler _handler;

    public CreateReservationHandlerTests()
    {
        _offerRepo = new Mock<IOfferRepository>();
        _reservationRepo = new Mock<IReservationRepository>();
        _settingsRepo = new Mock<IGlobalSettingsRepository>();
        _unitOfWork = new Mock<IUnitOfWork>();
        _currentUser = new Mock<ICurrentUserService>();
        _logger = new Mock<ILogger<CreateReservationHandler>>();

        _handler = new CreateReservationHandler(
            _offerRepo.Object,
            _reservationRepo.Object,
            _settingsRepo.Object,
            _currentUser.Object,
            _unitOfWork.Object,
            _logger.Object);
    }

    private Offer CreateApprovedOffer(int available = 50) => new()
    {
        Id = 1,
        Status = OfferStatus.Approved,
        AvailableQuantity = available,
        EndsAt = DateTime.UtcNow.AddDays(7)
    };

    [Fact]
    public async Task Handle_ValidReservation_CreatesAndDeductsQuantity()
    {
        // Arrange
        var offer = CreateApprovedOffer(available: 50);
        _currentUser.Setup(x => x.UserId).Returns("customer-1");
        _offerRepo.Setup(x => x.GetByIdAsync(1, It.IsAny<CancellationToken>())).ReturnsAsync(offer);
        _settingsRepo.Setup(x => x.GetAsync(It.IsAny<CancellationToken>()))
            .ReturnsAsync(new GlobalSetting { BookingDurationMinutes = 15 });

        var command = new CreateReservationCommand { OfferId = 1, Quantity = 3 };

        // Act
        await _handler.Handle(command, CancellationToken.None);

        // Assert
        offer.AvailableQuantity.Should().Be(47);
        _reservationRepo.Verify(x => x.AddAsync(It.IsAny<Reservation>(), It.IsAny<CancellationToken>()), Times.Once);
        _unitOfWork.Verify(x => x.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Once);
    }

    [Fact]
    public async Task Handle_NoLoggedInUser_ThrowsUnauthorizedException()
    {
        // Arrange
        _currentUser.Setup(x => x.UserId).Returns((string?)null);

        var command = new CreateReservationCommand { OfferId = 1, Quantity = 1 };

        // Act
        var act = () => _handler.Handle(command, CancellationToken.None);

        // Assert
        await act.Should().ThrowAsync<UnauthorizedException>();
    }

    [Fact]
    public async Task Handle_QuantityZero_ThrowsBusinessException()
    {
        // Arrange
        _currentUser.Setup(x => x.UserId).Returns("customer-1");

        var command = new CreateReservationCommand { OfferId = 1, Quantity = 0 };

        // Act
        var act = () => _handler.Handle(command, CancellationToken.None);

        // Assert
        await act.Should().ThrowAsync<BusinessException>()
            .WithMessage("*at least 1*");
    }

    [Fact]
    public async Task Handle_OfferNotFound_ThrowsNotFoundException()
    {
        // Arrange
        _currentUser.Setup(x => x.UserId).Returns("customer-1");
        _offerRepo.Setup(x => x.GetByIdAsync(99, It.IsAny<CancellationToken>())).ReturnsAsync((Offer?)null);

        var command = new CreateReservationCommand { OfferId = 99, Quantity = 1 };

        // Act
        var act = () => _handler.Handle(command, CancellationToken.None);

        // Assert
        await act.Should().ThrowAsync<NotFoundException>();
    }

    [Fact]
    public async Task Handle_ExpiredOffer_ThrowsBusinessException()
    {
        // Arrange
        var offer = new Offer
        {
            Id = 1,
            Status = OfferStatus.Approved,
            AvailableQuantity = 10,
            EndsAt = DateTime.UtcNow.AddDays(-1) // expired
        };

        _currentUser.Setup(x => x.UserId).Returns("customer-1");
        _offerRepo.Setup(x => x.GetByIdAsync(1, It.IsAny<CancellationToken>())).ReturnsAsync(offer);

        var command = new CreateReservationCommand { OfferId = 1, Quantity = 1 };

        // Act
        var act = () => _handler.Handle(command, CancellationToken.None);

        // Assert
        await act.Should().ThrowAsync<BusinessException>()
            .WithMessage("*expired*");
    }

    [Fact]
    public async Task Handle_OfferNotApproved_ThrowsBusinessException()
    {
        // Arrange
        var offer = new Offer
        {
            Id = 1,
            Status = OfferStatus.Pending,
            AvailableQuantity = 10,
            EndsAt = DateTime.UtcNow.AddDays(7)
        };

        _currentUser.Setup(x => x.UserId).Returns("customer-1");
        _offerRepo.Setup(x => x.GetByIdAsync(1, It.IsAny<CancellationToken>())).ReturnsAsync(offer);

        var command = new CreateReservationCommand { OfferId = 1, Quantity = 1 };

        // Act
        var act = () => _handler.Handle(command, CancellationToken.None);

        // Assert
        await act.Should().ThrowAsync<BusinessException>()
            .WithMessage("*not approved*");
    }

    [Fact]
    public async Task Handle_NotEnoughStock_ThrowsBusinessException()
    {
        // Arrange
        var offer = CreateApprovedOffer(available: 2);
        _currentUser.Setup(x => x.UserId).Returns("customer-1");
        _offerRepo.Setup(x => x.GetByIdAsync(1, It.IsAny<CancellationToken>())).ReturnsAsync(offer);

        var command = new CreateReservationCommand { OfferId = 1, Quantity = 5 };

        // Act
        var act = () => _handler.Handle(command, CancellationToken.None);

        // Assert
        await act.Should().ThrowAsync<BusinessException>()
            .WithMessage("*2 left*");
    }

    [Fact]
    public async Task Handle_NoSettings_UsesDefault30MinutesDuration()
    {
        // Arrange
        var offer = CreateApprovedOffer();
        _currentUser.Setup(x => x.UserId).Returns("customer-1");
        _offerRepo.Setup(x => x.GetByIdAsync(1, It.IsAny<CancellationToken>())).ReturnsAsync(offer);
        _settingsRepo.Setup(x => x.GetAsync(It.IsAny<CancellationToken>())).ReturnsAsync((GlobalSetting?)null);

        var before = DateTime.UtcNow.AddMinutes(29);

        var command = new CreateReservationCommand { OfferId = 1, Quantity = 1 };

        // Act
        await _handler.Handle(command, CancellationToken.None);

        // Assert
        _reservationRepo.Verify(x => x.AddAsync(
            It.Is<Reservation>(r => r.ExpiresAt > before),
            It.IsAny<CancellationToken>()), Times.Once);
    }
}
