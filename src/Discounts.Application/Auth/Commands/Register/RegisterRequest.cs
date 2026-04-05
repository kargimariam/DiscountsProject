using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Discounts.Application.Auth.Commands.Register
{
    public record RegisterRequest(string Email, string Password);
}
