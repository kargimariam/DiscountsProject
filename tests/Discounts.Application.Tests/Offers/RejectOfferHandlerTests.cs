using Discounts.Application.Common.Exceptions;
using Discounts.Application.Common.Interfaces;
using Discounts.Application.Common.Interfaces.Repositories;
using Discounts.Application.Offers.Commands.RejectOffer;
using Discounts.Domain.Entities;
using Discounts.Domain.Enums;
using FluentAssertions;
using Moq;

namespace Discounts.Application.Tests.Offers;

public class RejectOfferHandlerTests
{
    private readonly Mock<IOfferRepository> _offerRepo;
    private readonly Mock<IUnitOfWork> _unitOfWork;
    private readonly RejectOfferHandler _handler;

    public RejectOfferHandlerTests()
    {
        _offerRepo = new Mock<IOfferRepository>();
        _unitOfWork = new Mock<IUnitOfWork>();
        _handler = new RejectOfferHandler(_offerRepo.Object, _unitOfWork.Object);
    }

    [Fact]
    public async Task Handle_ValidOffer_SetsStatusToRejectedWithReason()
    {
        // Arrange
        var offer = new Offer { Id = 1, Status = OfferStatus.Pending };
        _offerRepo.Setup(x => x.GetByIdAsync(1, It.IsAny<CancellationToken>())).ReturnsAsync(offer);

        var command = new RejectOfferCommand(1, "Inappropriate content");

        // Act
        await _handler.Handle(command, CancellationToken.None);

        // Assert
        offer.Status.Should().Be(OfferStatus.Rejected);
        offer.RejectionReason.Should().Be("Inappropriate content");
        _unitOfWork.Verify(x => x.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Once);
    }

    [Fact]
    public async Task Handle_OfferNotFound_ThrowsNotFoundException()
    {
        // Arrange
        _offerRepo.Setup(x => x.GetByIdAsync(99, It.IsAny<CancellationToken>())).ReturnsAsync((Offer?)null);

        // Act
        var act = () => _handler.Handle(new RejectOfferCommand(99, "reason"), CancellationToken.None);

        // Assert
        await act.Should().ThrowAsync<NotFoundException>();
    }
}

public class RejectOfferValidatorTests
{
    private readonly RejectOfferValidator _validator = new();

    [Fact]
    public void Validate_ValidCommand_PassesValidation()
    {
        var command = new RejectOfferCommand(1, "This offer violates our terms");
        var result = _validator.Validate(command);

        result.IsValid.Should().BeTrue();
    }

    [Fact]
    public void Validate_EmptyReason_FailsValidation()
    {
        var command = new RejectOfferCommand(1, "");
        var result = _validator.Validate(command);

        result.IsValid.Should().BeFalse();
        result.Errors.Should().Contain(e => e.PropertyName == "Reason");
    }

    [Fact]
    public void Validate_ReasonTooShort_FailsValidation()
    {
        var command = new RejectOfferCommand(1, "bad");
        var result = _validator.Validate(command);

        result.IsValid.Should().BeFalse();
    }

    [Fact]
    public void Validate_InvalidOfferId_FailsValidation()
    {
        var command = new RejectOfferCommand(0, "Valid reason here");
        var result = _validator.Validate(command);

        result.IsValid.Should().BeFalse();
        result.Errors.Should().Contain(e => e.PropertyName == "OfferId");
    }
}
