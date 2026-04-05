using Discounts.Application.Common.Dtos;
using Discounts.Application.Common.Interfaces;


namespace Discounts.Worker.Services
{
    public class WorkerFakeIdentityService : IIdentityService
    {
        public Task<string?> GetUserNameAsync(string userId) => Task.FromResult<string?>(null);
        public Task<bool> IsInRoleAsync(string userId, string role) => Task.FromResult(false);
        public Task<(bool Success, string UserId, string[] Errors)> CreateUserAsync(string userName, string email, string password)
            => Task.FromResult((false, string.Empty, Array.Empty<string>()));
        public Task<bool> AddToRoleAsync(string userId, string role) => Task.FromResult(false);
        public Task<List<UserDto>> GetUsersAsync() => Task.FromResult(new List<UserDto>());
        public Task<(bool Success, string[] Errors)> RegisterAsync(string email, string password, string role)
            => Task.FromResult((false, Array.Empty<string>()));
        public Task<bool> ToggleUserBlockAsync(string userId)
        {
            return Task.FromResult(false);
        }
        public Task<bool> UpdateUserAsync(string u, string e, string r) => Task.FromResult(false);

        public Task<(bool Success, string Token, string Error)> LoginAsync(string email, string password)
        {
            return Task.FromResult((false, string.Empty, "Login not supported in worker context."));
        }
    }
}
