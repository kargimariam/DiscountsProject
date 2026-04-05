using Discounts.Application.Common.Dtos;
using Discounts.Application.Common.Interfaces;
using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Discounts.Application.Users.Queries.GetUsers
{
    public record GetUsersQuery : IRequest<List<UserDto>>;

}
