using Discounts.Application.Auth;
using Discounts.Application.Auth.Commands.Register;
using Discounts.Application.Common.Exceptions;
using Discounts.Application.Common.Interfaces;
using FluentAssertions;
using Moq;

namespace Discounts.Application.Tests.Auth;

public class RegisterHandlerTests
{
    private readonly Mock<IIdentityService> _identityService;
    private readonly RegisterHandler _handler;

    public RegisterHandlerTests()
    {
        _identityService = new Mock<IIdentityService>();
        _handler = new RegisterHandler(_identityService.Object);
    }

    [Fact]
    public async Task Handle_ValidCustomerRegistration_ReturnsTrue()
    {
        // Arrange
        _identityService.Setup(x => x.RegisterAsync("customer@test.com", "Pass123!", AppRoles.Customer))
            .ReturnsAsync((true, Array.Empty<string>()));

        var command = new RegisterCommand("customer@test.com", "Pass123!", AppRoles.Customer);

        // Act
        var result = await _handler.Handle(command, CancellationToken.None);

        // Assert
        result.Should().BeTrue();
        _identityService.Verify(x => x.RegisterAsync("customer@test.com", "Pass123!", AppRoles.Customer), Times.Once);
    }

    [Fact]
    public async Task Handle_ValidMerchantRegistration_ReturnsTrue()
    {
        // Arrange
        _identityService.Setup(x => x.RegisterAsync("merchant@test.com", "Pass123!", AppRoles.Merchant))
            .ReturnsAsync((true, Array.Empty<string>()));

        var command = new RegisterCommand("merchant@test.com", "Pass123!", AppRoles.Merchant);

        // Act
        var result = await _handler.Handle(command, CancellationToken.None);

        // Assert
        result.Should().BeTrue();
    }

    [Fact]
    public async Task Handle_AdminRole_ThrowsBusinessException()
    {
        // Arrange
        var command = new RegisterCommand("admin@test.com", "Pass123!", AppRoles.Admin);

        // Act
        var act = () => _handler.Handle(command, CancellationToken.None);

        // Assert
        await act.Should().ThrowAsync<BusinessException>()
            .WithMessage("*Admin*");
    }

    [Fact]
    public async Task Handle_InvalidRole_ThrowsBusinessException()
    {
        // Arrange
        var command = new RegisterCommand("user@test.com", "Pass123!", "SuperUser");

        // Act
        var act = () => _handler.Handle(command, CancellationToken.None);

        // Assert
        await act.Should().ThrowAsync<BusinessException>()
            .WithMessage("*Invalid role*");
    }

    [Fact]
    public async Task Handle_RegistrationFails_ThrowsBusinessExceptionWithErrors()
    {
        // Arrange
        _identityService.Setup(x => x.RegisterAsync("dup@test.com", "Pass123!", AppRoles.Customer))
            .ReturnsAsync((false, new[] { "Email already taken" }));

        var command = new RegisterCommand("dup@test.com", "Pass123!", AppRoles.Customer);

        // Act
        var act = () => _handler.Handle(command, CancellationToken.None);

        // Assert
        await act.Should().ThrowAsync<BusinessException>()
            .WithMessage("*Email already taken*");
    }
}

public class RegisterValidatorTests
{
    private readonly RegisterValidator _validator = new();

    [Fact]
    public void Validate_ValidRequest_Passes()
    {
        var result = _validator.Validate(new RegisterRequest("user@test.com", "Pass123!"));
        result.IsValid.Should().BeTrue();
    }

    [Fact]
    public void Validate_EmptyEmail_Fails()
    {
        var result = _validator.Validate(new RegisterRequest("", "Pass123!"));
        result.IsValid.Should().BeFalse();
    }

    [Fact]
    public void Validate_InvalidEmail_Fails()
    {
        var result = _validator.Validate(new RegisterRequest("not-email", "Pass123!"));
        result.IsValid.Should().BeFalse();
    }

    [Fact]
    public void Validate_EmptyPassword_Fails()
    {
        var result = _validator.Validate(new RegisterRequest("user@test.com", ""));
        result.IsValid.Should().BeFalse();
    }

    [Fact]
    public void Validate_PasswordTooShort_Fails()
    {
        var result = _validator.Validate(new RegisterRequest("user@test.com", "12345"));
        result.IsValid.Should().BeFalse();
    }

    [Fact]
    public void Validate_PasswordExactlyMinLength_Passes()
    {
        var result = _validator.Validate(new RegisterRequest("user@test.com", "123456"));
        result.IsValid.Should().BeTrue();
    }
}
