
using Core.Entities;

namespace Core.Interfaces.Repositories
{
    public interface IUserRepository : IGeneralRepository<User>
    {
        Task<User?> GetUserByEmailAsync(string email);
        User? GetUserByEmail(string email);
        Task<User?> GetUserByIdAsync(Guid id);
        Task<User?> CreateUserAsync(User user);
        Task<User?> GetByIdAsync(int id);
        Task<IEnumerable<User?>> GetAllUsersAsync();
        Task<User?> GetUserByThirdPartyIdAsync(string thirdPartyUserId, string loginMethod);
        Task UpdatePasswordAsync(Guid userId, string newPasswordHash);
    }
}
