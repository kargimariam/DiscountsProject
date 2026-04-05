using Discounts.Application.Common.Exceptions;
using Discounts.Application.Common.Interfaces;
using Discounts.Application.Common.Interfaces.Repositories;
using Discounts.Application.Reservations.Commands.CompletePurchase;
using Discounts.Domain.Entities;
using Discounts.Domain.Enums;
using FluentAssertions;
using Moq;

namespace Discounts.Application.Tests.Reservations;

public class CompletePurchaseHandlerTests
{
    private readonly Mock<IReservationRepository> _reservationRepo;
    private readonly Mock<IPurchaseRepository> _purchaseRepo;
    private readonly Mock<ICouponRepository> _couponRepo;
    private readonly Mock<IUnitOfWork> _unitOfWork;
    private readonly Mock<ICurrentUserService> _currentUser;
    private readonly CompletePurchaseHandler _handler;

    public CompletePurchaseHandlerTests()
    {
        _reservationRepo = new Mock<IReservationRepository>();
        _purchaseRepo = new Mock<IPurchaseRepository>();
        _couponRepo = new Mock<ICouponRepository>();
        _unitOfWork = new Mock<IUnitOfWork>();
        _currentUser = new Mock<ICurrentUserService>();

        _handler = new CompletePurchaseHandler(
            _reservationRepo.Object,
            _purchaseRepo.Object,
            _couponRepo.Object,
            _unitOfWork.Object,
            _currentUser.Object);
    }

    private Reservation CreateActiveReservation(string customerId = "customer-1") => new()
    {
        Id = 1,
        OfferId = 10,
        CustomerId = customerId,
        Quantity = 2,
        Status = ReservationStatus.Active,
        ExpiresAt = DateTime.UtcNow.AddMinutes(15),
        Offer = new Offer
        {
            Id = 10,
            DiscountedPrice = 25m,
            EndsAt = DateTime.UtcNow.AddDays(7)
        }
    };

    [Fact]
    public async Task Handle_ValidPurchase_ReturnsCouponCode()
    {
        // Arrange
        _currentUser.Setup(x => x.UserId).Returns("customer-1");
        _reservationRepo.Setup(x => x.GetByIdAsync(1, It.IsAny<CancellationToken>()))
            .ReturnsAsync(CreateActiveReservation());

        var command = new CompletePurchaseCommand(1);

        // Act
        var couponCode = await _handler.Handle(command, CancellationToken.None);

        // Assert
        couponCode.Should().StartWith("DISC-");
        couponCode.Should().HaveLength(13); // "DISC-" + 8 chars
        _purchaseRepo.Verify(x => x.AddAsync(It.IsAny<Purchase>(), It.IsAny<CancellationToken>()), Times.Once);
        _unitOfWork.Verify(x => x.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Once);
    }

    [Fact]
    public async Task Handle_ValidPurchase_SetsReservationToCompleted()
    {
        // Arrange
        var reservation = CreateActiveReservation();
        _currentUser.Setup(x => x.UserId).Returns("customer-1");
        _reservationRepo.Setup(x => x.GetByIdAsync(1, It.IsAny<CancellationToken>())).ReturnsAsync(reservation);

        // Act
        await _handler.Handle(new CompletePurchaseCommand(1), CancellationToken.None);

        // Assert
        reservation.Status.Should().Be(ReservationStatus.Completed);
    }

    [Fact]
    public async Task Handle_ValidPurchase_IncrementsSoldQuantity()
    {
        // Arrange
        var reservation = CreateActiveReservation();
        reservation.Offer.SoldQuantity = 5;
        _currentUser.Setup(x => x.UserId).Returns("customer-1");
        _reservationRepo.Setup(x => x.GetByIdAsync(1, It.IsAny<CancellationToken>())).ReturnsAsync(reservation);

        // Act
        await _handler.Handle(new CompletePurchaseCommand(1), CancellationToken.None);

        // Assert
        reservation.Offer.SoldQuantity.Should().Be(7); // was 5, added 2
    }

    [Fact]
    public async Task Handle_NoLoggedInUser_ThrowsUnauthorizedException()
    {
        // Arrange
        _currentUser.Setup(x => x.UserId).Returns((string?)null);

        // Act
        var act = () => _handler.Handle(new CompletePurchaseCommand(1), CancellationToken.None);

        // Assert
        await act.Should().ThrowAsync<UnauthorizedException>();
    }

    [Fact]
    public async Task Handle_ReservationNotFound_ThrowsNotFoundException()
    {
        // Arrange
        _currentUser.Setup(x => x.UserId).Returns("customer-1");
        _reservationRepo.Setup(x => x.GetByIdAsync(99, It.IsAny<CancellationToken>())).ReturnsAsync((Reservation?)null);

        // Act
        var act = () => _handler.Handle(new CompletePurchaseCommand(99), CancellationToken.None);

        // Assert
        await act.Should().ThrowAsync<NotFoundException>();
    }

    [Fact]
    public async Task Handle_WrongCustomer_ThrowsNotFoundException()
    {
        // Arrange
        var reservation = CreateActiveReservation(customerId: "other-customer");
        _currentUser.Setup(x => x.UserId).Returns("customer-1");
        _reservationRepo.Setup(x => x.GetByIdAsync(1, It.IsAny<CancellationToken>())).ReturnsAsync(reservation);

        // Act
        var act = () => _handler.Handle(new CompletePurchaseCommand(1), CancellationToken.None);

        // Assert
        await act.Should().ThrowAsync<NotFoundException>();
    }

    [Fact]
    public async Task Handle_AlreadyCompletedReservation_ThrowsBusinessException()
    {
        // Arrange
        var reservation = CreateActiveReservation();
        reservation.Status = ReservationStatus.Completed;
        _currentUser.Setup(x => x.UserId).Returns("customer-1");
        _reservationRepo.Setup(x => x.GetByIdAsync(1, It.IsAny<CancellationToken>())).ReturnsAsync(reservation);

        // Act
        var act = () => _handler.Handle(new CompletePurchaseCommand(1), CancellationToken.None);

        // Assert
        await act.Should().ThrowAsync<BusinessException>()
            .WithMessage("*no longer active*");
    }

    [Fact]
    public async Task Handle_ExpiredReservation_ThrowsBusinessException()
    {
        // Arrange
        var reservation = CreateActiveReservation();
        reservation.ExpiresAt = DateTime.UtcNow.AddMinutes(-5); // expired
        _currentUser.Setup(x => x.UserId).Returns("customer-1");
        _reservationRepo.Setup(x => x.GetByIdAsync(1, It.IsAny<CancellationToken>())).ReturnsAsync(reservation);

        // Act
        var act = () => _handler.Handle(new CompletePurchaseCommand(1), CancellationToken.None);

        // Assert
        await act.Should().ThrowAsync<BusinessException>()
            .WithMessage("*expired*");
    }
}
