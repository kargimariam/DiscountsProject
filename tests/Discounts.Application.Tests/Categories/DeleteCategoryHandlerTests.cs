using Discounts.Application.Categories.Commands.DeleteCategory;
using Discounts.Application.Common.Exceptions;
using Discounts.Application.Common.Interfaces;
using Discounts.Application.Common.Interfaces.Repositories;
using Discounts.Domain.Entities;
using FluentAssertions;
using Moq;

namespace Discounts.Application.Tests.Categories;

public class DeleteCategoryHandlerTests
{
    private readonly Mock<ICategoryRepository> _categoryRepo;
    private readonly Mock<IOfferRepository> _offerRepo;
    private readonly Mock<IUnitOfWork> _unitOfWork;
    private readonly DeleteCategoryHandler _handler;

    public DeleteCategoryHandlerTests()
    {
        _categoryRepo = new Mock<ICategoryRepository>();
        _offerRepo = new Mock<IOfferRepository>();
        _unitOfWork = new Mock<IUnitOfWork>();
        _handler = new DeleteCategoryHandler(_categoryRepo.Object, _offerRepo.Object, _unitOfWork.Object);
    }

    [Fact]
    public async Task Handle_ExistingCategory_SoftDeletes()
    {
        // Arrange
        var category = new Category { Id = 1, Name = "Food", IsDeleted = false };
        _categoryRepo.Setup(x => x.GetByIdAsync(1, It.IsAny<CancellationToken>())).ReturnsAsync(category);

        // Act
        await _handler.Handle(new DeleteCategoryCommand(1), CancellationToken.None);

        // Assert
        category.IsDeleted.Should().BeTrue();
        _unitOfWork.Verify(x => x.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Once);
    }

    [Fact]
    public async Task Handle_CategoryNotFound_ThrowsNotFoundException()
    {
        // Arrange
        _categoryRepo.Setup(x => x.GetByIdAsync(99, It.IsAny<CancellationToken>())).ReturnsAsync((Category?)null);

        // Act
        var act = () => _handler.Handle(new DeleteCategoryCommand(99), CancellationToken.None);

        // Assert
        await act.Should().ThrowAsync<NotFoundException>();
    }
}

public class DeleteCategoryValidatorTests
{
    private readonly DeleteCategoryValidator _validator = new();

    [Fact]
    public void Validate_ValidId_Passes()
    {
        var result = _validator.Validate(new DeleteCategoryCommand(1));
        result.IsValid.Should().BeTrue();
    }

    [Fact]
    public void Validate_ZeroId_Fails()
    {
        var result = _validator.Validate(new DeleteCategoryCommand(0));
        result.IsValid.Should().BeFalse();
    }

    [Fact]
    public void Validate_NegativeId_Fails()
    {
        var result = _validator.Validate(new DeleteCategoryCommand(-1));
        result.IsValid.Should().BeFalse();
    }
}
