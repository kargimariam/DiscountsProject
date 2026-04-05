using Discounts.Application.Categories.Commands.CreateCategory;
using Discounts.Application.Common.Interfaces;
using Discounts.Application.Common.Interfaces.Repositories;
using Discounts.Domain.Entities;
using FluentAssertions;
using Moq;

namespace Discounts.Application.Tests.Categories;

public class CreateCategoryHandlerTests
{
    private readonly Mock<ICategoryRepository> _categoryRepo;
    private readonly Mock<IUnitOfWork> _unitOfWork;
    private readonly CreateCategoryHandler _handler;

    public CreateCategoryHandlerTests()
    {
        _categoryRepo = new Mock<ICategoryRepository>();
        _unitOfWork = new Mock<IUnitOfWork>();
        _handler = new CreateCategoryHandler(_categoryRepo.Object, _unitOfWork.Object);
    }

    [Fact]
    public async Task Handle_ValidCommand_CreatesCategoryAndSaves()
    {
        // Arrange
        var command = new CreateCategoryCommand("Food", "Food deals");

        // Act
        await _handler.Handle(command, CancellationToken.None);

        // Assert
        _categoryRepo.Verify(x => x.AddAsync(
            It.Is<Category>(c => c.Name == "Food" && c.Description == "Food deals"),
            It.IsAny<CancellationToken>()), Times.Once);
        _unitOfWork.Verify(x => x.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Once);
    }

    [Fact]
    public async Task Handle_NullDescription_StillCreatesCategory()
    {
        // Arrange
        var command = new CreateCategoryCommand("Travel", null!);

        // Act
        await _handler.Handle(command, CancellationToken.None);

        // Assert
        _categoryRepo.Verify(x => x.AddAsync(
            It.Is<Category>(c => c.Name == "Travel"),
            It.IsAny<CancellationToken>()), Times.Once);
    }
}

public class CreateCategoryValidatorTests
{
    private readonly CreateCategoryValidator _validator = new();

    [Fact]
    public void Validate_ValidCommand_Passes()
    {
        var result = _validator.Validate(new CreateCategoryCommand("Food", "Delicious deals"));
        result.IsValid.Should().BeTrue();
    }

    [Fact]
    public void Validate_EmptyName_Fails()
    {
        var result = _validator.Validate(new CreateCategoryCommand("", "Some description"));
        result.IsValid.Should().BeFalse();
        result.Errors.Should().Contain(e => e.PropertyName == "Name");
    }

    [Fact]
    public void Validate_NameTooLong_Fails()
    {
        var longName = new string('A', 51);
        var result = _validator.Validate(new CreateCategoryCommand(longName, "desc"));
        result.IsValid.Should().BeFalse();
    }

    [Fact]
    public void Validate_DescriptionTooLong_Fails()
    {
        var longDesc = new string('A', 251);
        var result = _validator.Validate(new CreateCategoryCommand("Food", longDesc));
        result.IsValid.Should().BeFalse();
    }

    [Fact]
    public void Validate_DescriptionAtMaxLength_Passes()
    {
        var maxDesc = new string('A', 250);
        var result = _validator.Validate(new CreateCategoryCommand("Food", maxDesc));
        result.IsValid.Should().BeTrue();
    }
}
