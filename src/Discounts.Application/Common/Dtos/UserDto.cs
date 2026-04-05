using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Discounts.Application.Common.Dtos
{
    public record UserDto(string Id, string Email, string UserName, IList<string> Roles, bool IsBlocked);
}
