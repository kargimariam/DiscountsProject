using Discounts.Application.Common.Exceptions;
using Discounts.Application.Common.Interfaces;
using Discounts.Application.Common.Interfaces.Repositories;
using Discounts.Application.Offers.Commands.ApproveOffer;
using Discounts.Domain.Entities;
using Discounts.Domain.Enums;
using FluentAssertions;
using Moq;

namespace Discounts.Application.Tests.Offers;

public class ApproveOfferHandlerTests
{
    private readonly Mock<IOfferRepository> _offerRepo;
    private readonly Mock<IUnitOfWork> _unitOfWork;
    private readonly ApproveOfferHandler _handler;

    public ApproveOfferHandlerTests()
    {
        _offerRepo = new Mock<IOfferRepository>();
        _unitOfWork = new Mock<IUnitOfWork>();
        _handler = new ApproveOfferHandler(_offerRepo.Object, _unitOfWork.Object);
    }

    [Fact]
    public async Task Handle_ValidOffer_SetsStatusToApproved()
    {
        // Arrange
        var offer = new Offer { Id = 1, Status = OfferStatus.Pending };
        _offerRepo.Setup(x => x.GetByIdAsync(1, It.IsAny<CancellationToken>())).ReturnsAsync(offer);

        var command = new ApproveOfferCommand(1, "admin-1");

        // Act
        await _handler.Handle(command, CancellationToken.None);

        // Assert
        offer.Status.Should().Be(OfferStatus.Approved);
        offer.ModeratedBy.Should().Be("admin-1");
        offer.ModeratedAt.Should().NotBeNull();
        _unitOfWork.Verify(x => x.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Once);
    }

    [Fact]
    public async Task Handle_OfferNotFound_ThrowsNotFoundException()
    {
        // Arrange
        _offerRepo.Setup(x => x.GetByIdAsync(99, It.IsAny<CancellationToken>())).ReturnsAsync((Offer?)null);

        var command = new ApproveOfferCommand(99, "admin-1");

        // Act
        var act = () => _handler.Handle(command, CancellationToken.None);

        // Assert
        await act.Should().ThrowAsync<NotFoundException>();
    }

    [Fact]
    public async Task Handle_SetsModeratedAtToCurrentTime()
    {
        // Arrange
        var offer = new Offer { Id = 1, Status = OfferStatus.Pending };
        _offerRepo.Setup(x => x.GetByIdAsync(1, It.IsAny<CancellationToken>())).ReturnsAsync(offer);

        var before = DateTime.UtcNow;

        // Act
        await _handler.Handle(new ApproveOfferCommand(1, "admin-1"), CancellationToken.None);

        var after = DateTime.UtcNow;

        // Assert
        offer.ModeratedAt.Should().BeOnOrAfter(before);
        offer.ModeratedAt.Should().BeOnOrBefore(after);
    }
}
