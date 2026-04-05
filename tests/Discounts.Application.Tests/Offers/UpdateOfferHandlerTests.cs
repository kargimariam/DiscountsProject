using Discounts.Application.Common.Exceptions;
using Discounts.Application.Common.Interfaces;
using Discounts.Application.Common.Interfaces.Repositories;
using Discounts.Application.Offers.Commands.UpdateOffer;
using Discounts.Domain.Entities;
using Discounts.Domain.Enums;
using FluentAssertions;
using Moq;

namespace Discounts.Application.Tests.Offers;

public class UpdateOfferHandlerTests
{
    private readonly Mock<IOfferRepository> _offerRepo;
    private readonly Mock<IUnitOfWork> _unitOfWork;
    private readonly Mock<ICurrentUserService> _currentUser;
    private readonly UpdateOfferHandler _handler;

    public UpdateOfferHandlerTests()
    {
        _offerRepo = new Mock<IOfferRepository>();
        _unitOfWork = new Mock<IUnitOfWork>();
        _currentUser = new Mock<ICurrentUserService>();
        _handler = new UpdateOfferHandler(_offerRepo.Object, _unitOfWork.Object, _currentUser.Object);
    }

    private Offer CreateEditableOffer(string merchantId = "merchant-1") => new()
    {
        Id = 1,
        MerchantId = merchantId,
        Title = "Old Title",
        Description = "Old Desc",
        Terms = "Old Terms",
        DiscountedPrice = 10m,
        EditableUntil = DateTime.UtcNow.AddHours(24)
    };

    private UpdateOfferCommand CreateValidCommand() => new()
    {
        Id = 1,
        Title = "New Title",
        Description = "New Description",
        Terms = "New Terms",
        DiscountedPrice = 15m
    };

    [Fact]
    public async Task Handle_ValidUpdate_UpdatesOfferFields()
    {
        // Arrange
        var offer = CreateEditableOffer();
        _currentUser.Setup(x => x.UserId).Returns("merchant-1");
        _offerRepo.Setup(x => x.GetByIdAsync(1, It.IsAny<CancellationToken>())).ReturnsAsync(offer);

        // Act
        await _handler.Handle(CreateValidCommand(), CancellationToken.None);

        // Assert
        offer.Title.Should().Be("New Title");
        offer.Description.Should().Be("New Description");
        offer.Terms.Should().Be("New Terms");
        offer.DiscountedPrice.Should().Be(15m);
        _unitOfWork.Verify(x => x.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Once);
    }

    [Fact]
    public async Task Handle_OfferNotFound_ThrowsNotFoundException()
    {
        // Arrange
        _currentUser.Setup(x => x.UserId).Returns("merchant-1");
        _offerRepo.Setup(x => x.GetByIdAsync(99, It.IsAny<CancellationToken>())).ReturnsAsync((Offer?)null);

        var command = CreateValidCommand() with { Id = 99 };

        // Act
        var act = () => _handler.Handle(command, CancellationToken.None);

        // Assert
        await act.Should().ThrowAsync<NotFoundException>();
    }

    [Fact]
    public async Task Handle_NotOwner_ThrowsForbiddenException()
    {
        // Arrange
        var offer = CreateEditableOffer(merchantId: "other-merchant");
        _currentUser.Setup(x => x.UserId).Returns("merchant-1");
        _offerRepo.Setup(x => x.GetByIdAsync(1, It.IsAny<CancellationToken>())).ReturnsAsync(offer);

        // Act
        var act = () => _handler.Handle(CreateValidCommand(), CancellationToken.None);

        // Assert
        await act.Should().ThrowAsync<ForbiddenException>()
            .WithMessage("*Ownership*");
    }

    [Fact]
    public async Task Handle_EditPeriodExpired_ThrowsBusinessException()
    {
        // Arrange
        var offer = CreateEditableOffer();
        offer.EditableUntil = DateTime.UtcNow.AddHours(-1); // expired
        _currentUser.Setup(x => x.UserId).Returns("merchant-1");
        _offerRepo.Setup(x => x.GetByIdAsync(1, It.IsAny<CancellationToken>())).ReturnsAsync(offer);

        // Act
        var act = () => _handler.Handle(CreateValidCommand(), CancellationToken.None);

        // Assert
        await act.Should().ThrowAsync<BusinessException>()
            .WithMessage("*Edit period expired*");
    }
}

public class UpdateOfferValidatorTests
{
    private readonly UpdateOfferValidator _validator = new();

    [Fact]
    public void Validate_ValidCommand_Passes()
    {
        var command = new UpdateOfferCommand
        {
            Id = 1, Title = "Title", Description = "Desc", Terms = "Terms", DiscountedPrice = 10m
        };
        _validator.Validate(command).IsValid.Should().BeTrue();
    }

    [Fact]
    public void Validate_EmptyTitle_Fails()
    {
        var command = new UpdateOfferCommand
        {
            Id = 1, Title = "", Description = "Desc", Terms = "Terms", DiscountedPrice = 10m
        };
        var result = _validator.Validate(command);
        result.IsValid.Should().BeFalse();
        result.Errors.Should().Contain(e => e.PropertyName == "Title");
    }

    [Fact]
    public void Validate_TitleTooLong_Fails()
    {
        var command = new UpdateOfferCommand
        {
            Id = 1, Title = new string('A', 101), Description = "Desc", Terms = "Terms", DiscountedPrice = 10m
        };
        _validator.Validate(command).IsValid.Should().BeFalse();
    }

    [Fact]
    public void Validate_EmptyDescription_Fails()
    {
        var command = new UpdateOfferCommand
        {
            Id = 1, Title = "Title", Description = "", Terms = "Terms", DiscountedPrice = 10m
        };
        _validator.Validate(command).IsValid.Should().BeFalse();
    }

    [Fact]
    public void Validate_ZeroPrice_Fails()
    {
        var command = new UpdateOfferCommand
        {
            Id = 1, Title = "Title", Description = "Desc", Terms = "Terms", DiscountedPrice = 0
        };
        _validator.Validate(command).IsValid.Should().BeFalse();
    }

    [Fact]
    public void Validate_NegativePrice_Fails()
    {
        var command = new UpdateOfferCommand
        {
            Id = 1, Title = "Title", Description = "Desc", Terms = "Terms", DiscountedPrice = -5m
        };
        _validator.Validate(command).IsValid.Should().BeFalse();
    }
}
