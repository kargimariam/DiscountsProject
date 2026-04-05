using Discounts.Application.Auth.Commands.Login;
using Discounts.Application.Common.Exceptions;
using Discounts.Application.Common.Interfaces;
using FluentAssertions;
using Moq;

namespace Discounts.Application.Tests.Auth;

public class LoginHandlerTests
{
    private readonly Mock<IIdentityService> _identityService;
    private readonly LoginHandler _handler;

    public LoginHandlerTests()
    {
        _identityService = new Mock<IIdentityService>();
        _handler = new LoginHandler(_identityService.Object);
    }

    [Fact]
    public async Task Handle_ValidCredentials_ReturnsToken()
    {
        // Arrange
        _identityService.Setup(x => x.LoginAsync("user@test.com", "Pass123!"))
            .ReturnsAsync((true, "jwt-token-here", ""));

        var command = new LoginCommand("user@test.com", "Pass123!");

        // Act
        var token = await _handler.Handle(command, CancellationToken.None);

        // Assert
        token.Should().Be("jwt-token-here");
    }

    [Fact]
    public async Task Handle_InvalidCredentials_ThrowsUnauthorizedException()
    {
        // Arrange
        _identityService.Setup(x => x.LoginAsync("user@test.com", "wrong"))
            .ReturnsAsync((false, "", "Invalid credentials"));

        var command = new LoginCommand("user@test.com", "wrong");

        // Act
        var act = () => _handler.Handle(command, CancellationToken.None);

        // Assert
        await act.Should().ThrowAsync<UnauthorizedException>();
    }

    [Fact]
    public async Task Handle_BlockedUser_ThrowsUnauthorizedException()
    {
        // Arrange
        _identityService.Setup(x => x.LoginAsync("blocked@test.com", "Pass123!"))
            .ReturnsAsync((false, "", "Account is blocked"));

        var command = new LoginCommand("blocked@test.com", "Pass123!");

        // Act
        var act = () => _handler.Handle(command, CancellationToken.None);

        // Assert
        await act.Should().ThrowAsync<UnauthorizedException>()
            .WithMessage("*blocked*");
    }
}

public class LoginValidatorTests
{
    private readonly LoginValidator _validator = new();

    [Fact]
    public void Validate_ValidCommand_Passes()
    {
        var result = _validator.Validate(new LoginCommand("user@test.com", "Pass123!"));
        result.IsValid.Should().BeTrue();
    }

    [Fact]
    public void Validate_EmptyEmail_Fails()
    {
        var result = _validator.Validate(new LoginCommand("", "Pass123!"));
        result.IsValid.Should().BeFalse();
        result.Errors.Should().Contain(e => e.PropertyName == "Email");
    }

    [Fact]
    public void Validate_InvalidEmailFormat_Fails()
    {
        var result = _validator.Validate(new LoginCommand("not-an-email", "Pass123!"));
        result.IsValid.Should().BeFalse();
        result.Errors.Should().Contain(e => e.PropertyName == "Email");
    }

    [Fact]
    public void Validate_EmptyPassword_Fails()
    {
        var result = _validator.Validate(new LoginCommand("user@test.com", ""));
        result.IsValid.Should().BeFalse();
        result.Errors.Should().Contain(e => e.PropertyName == "Password");
    }
}
