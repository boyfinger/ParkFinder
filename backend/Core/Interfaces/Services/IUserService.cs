using Core.Entities;
using Core.Models.Request.UserRequest;
using Core.Models.Response.UserResponse;
namespace Core.Interfaces.Services
{
    public interface IUserService
    {
        Task<RegisterResponse> RegisterUserAsync(RegisterRequest req);
        Task<User?> GetUserByIdAsync(Guid id);
        Task<bool> IsAdminRequest(Guid? userId);
        Task<IEnumerable<User?>> GetAllUsersAsync();

        Task<bool> IsAdmin(User user); 
        Task<User?> GetOrCreateUser(string thirdPartyUserId, string loginMethod);
        Task<bool> ValidateTokenAsync(string token);
        Task<LoginResponse> LoginAsync(LoginRequest req);
        Task UpdateUserProfileAsync(UpdateUserProfileRequest u);
        Task<User?> GetUserByEmailAsync(string email);
        Task<bool> ChangePasswordAsync(string email, string newPassword);
    }
}
