using Discounts.Application.Common.Interfaces;
using Discounts.Application.Common.Exceptions;
using MediatR;


namespace Discounts.Application.Auth.Commands.Login
{
    public class LoginHandler : IRequestHandler<LoginCommand, string>
    {
        private readonly IIdentityService _identityService;

        public LoginHandler(IIdentityService identityService) => _identityService = identityService;

        public async Task<string> Handle(LoginCommand request, CancellationToken ct)
        {
            var result = await _identityService.LoginAsync(request.Email, request.Password);

            if (!result.Success)
            {
                throw new UnauthorizedException(result.Error);
            }

            return result.Token;
        }
    }
}
