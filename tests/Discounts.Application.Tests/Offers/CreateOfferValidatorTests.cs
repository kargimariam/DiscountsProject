using Discounts.Application.Offers.Commands.CreateOffer;
using FluentAssertions;

namespace Discounts.Application.Tests.Offers;

public class CreateOfferValidatorTests
{
    private readonly CreateOfferValidator _validator = new();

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
    public void Validate_ValidCommand_PassesValidation()
    {
        var result = _validator.Validate(CreateValidCommand());
        result.IsValid.Should().BeTrue();
    }

    [Fact]
    public void Validate_EmptyTitle_FailsValidation()
    {
        var command = CreateValidCommand() with { Title = "" };
        var result = _validator.Validate(command);

        result.IsValid.Should().BeFalse();
        result.Errors.Should().Contain(e => e.PropertyName == "Title");
    }

    [Fact]
    public void Validate_OriginalPriceZero_FailsValidation()
    {
        var command = CreateValidCommand() with { OriginalPrice = 0 };
        var result = _validator.Validate(command);

        result.IsValid.Should().BeFalse();
        result.Errors.Should().Contain(e => e.PropertyName == "OriginalPrice");
    }

    [Fact]
    public void Validate_NegativeOriginalPrice_FailsValidation()
    {
        var command = CreateValidCommand() with { OriginalPrice = -5m };
        var result = _validator.Validate(command);

        result.IsValid.Should().BeFalse();
    }

    [Fact]
    public void Validate_DiscountedPriceHigherThanOriginal_FailsValidation()
    {
        var command = CreateValidCommand() with { OriginalPrice = 10m, DiscountedPrice = 15m };
        var result = _validator.Validate(command);

        result.IsValid.Should().BeFalse();
        result.Errors.Should().Contain(e => e.PropertyName == "DiscountedPrice");
    }

    [Fact]
    public void Validate_DiscountedPriceEqualToOriginal_FailsValidation()
    {
        var command = CreateValidCommand() with { OriginalPrice = 10m, DiscountedPrice = 10m };
        var result = _validator.Validate(command);

        result.IsValid.Should().BeFalse();
    }

    [Fact]
    public void Validate_QuantityZero_FailsValidation()
    {
        var command = CreateValidCommand() with { TotalQuantity = 0 };
        var result = _validator.Validate(command);

        result.IsValid.Should().BeFalse();
        result.Errors.Should().Contain(e => e.PropertyName == "TotalQuantity");
    }

    [Fact]
    public void Validate_NegativeQuantity_FailsValidation()
    {
        var command = CreateValidCommand() with { TotalQuantity = -1 };
        var result = _validator.Validate(command);

        result.IsValid.Should().BeFalse();
    }
}
