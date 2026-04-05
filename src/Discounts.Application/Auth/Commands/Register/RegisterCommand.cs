using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Discounts.Application.Auth.Commands.Register
{
    public record RegisterCommand(string Email, string Password, string Role) : IRequest<bool>;
}
