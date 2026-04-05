using Discounts.Application.Common.Exceptions;
using Discounts.Application.Common.Interfaces;
using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Discounts.Application.Auth.Commands.Register
{
    public class RegisterHandler : IRequestHandler<RegisterCommand, bool>
    {
        private readonly IIdentityService _identityService;

        public RegisterHandler(IIdentityService _identityService)
        {
            this._identityService = _identityService;
        }

        public async Task<bool> Handle(RegisterCommand request, CancellationToken ct)
        {
            if (request.Role == AppRoles.Admin)
                throw new BusinessException("Cannot register as an Admin.");

            var allowedRoles = new[] { AppRoles.Merchant, AppRoles.Customer };
            if (!allowedRoles.Contains(request.Role))
            {
                throw new BusinessException("Invalid role assignment.");
            }

            var (success, errors) = await _identityService.RegisterAsync(
                request.Email,
                request.Password,
                request.Role);

            if (!success)
            {
                throw new BusinessException(string.Join(", ", errors));
            }

            return true;
        }
    }
}
