using Discounts.Application.Common.Dtos;
using Discounts.Application.Common.Interfaces;
using MediatR;

namespace Discounts.Application.Users.Queries.GetUsers
{
    public class GetUsersHandler : IRequestHandler<GetUsersQuery, List<UserDto>>
    {
        private readonly IIdentityService _identityService;
        public GetUsersHandler(IIdentityService identityService) => _identityService = identityService;

        public async Task<List<UserDto>> Handle(GetUsersQuery request, CancellationToken ct)
        {
            return await _identityService.GetUsersAsync();
        }
    }
}
