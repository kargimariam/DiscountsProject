using Discounts.Application.Common.Dtos;


namespace Discounts.Application.Common.Interfaces
{
    public interface IIdentityService
    {
        Task<string?> GetUserNameAsync(string userId);
        Task<bool> IsInRoleAsync(string userId, string role);
        Task<(bool Success, string UserId, string[] Errors)> CreateUserAsync(string userName, string email, string password);
        Task<bool> AddToRoleAsync(string userId, string role);
        Task<List<UserDto>> GetUsersAsync();
        Task<(bool Success, string[] Errors)> RegisterAsync(string email, string password, string role);

        Task<bool> ToggleUserBlockAsync(string userId);
        Task<bool> UpdateUserAsync(string userId, string email, string role);

        Task<(bool Success, string Token, string Error)> LoginAsync(string email, string password);
    }

}
