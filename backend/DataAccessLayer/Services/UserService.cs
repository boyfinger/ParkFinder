using Core.Interfaces;
using Core.Interfaces.Services;
using System.Security.Claims;
using System.Text;
using Microsoft.Extensions.Configuration;
using System.IdentityModel.Tokens.Jwt;
using Core.Constants;
using Microsoft.IdentityModel.Tokens;
using Core.Entities;
using FirebaseAdmin.Auth;
using Core.Models.Request.UserRequest;
using Core.Models.Response.UserResponse;
using Core.Interfaces.Repositories;
using Microsoft.Extensions.DependencyInjection;
using DataAccessLayer.Helpers;
using Core.Helpers;

namespace DataAccessLayer.Services
{
    [Service(ServiceLifetime.Scoped)]
    public class UserService(IUnitOfWork uow, IConfiguration configuration) : IUserService
    {
        public async Task<RegisterResponse> RegisterUserAsync(RegisterRequest req)
        {

            var existingUser = await uow.GetRepository<IUserRepository>().GetUserByEmailAsync(req.Email);

            if (existingUser != null)
            {
                return new RegisterResponse(false, "Email đã tồn tại");
            }

            var user = new User
            {
                UserId = Guid.NewGuid(),
                FullName = req.FullName,
                Email = req.Email,
                Phone = req.PhoneNumber,
                Role = string.IsNullOrEmpty(req.Role) ? UserConstants.Customer : req.Role, // Default to "Customer" if no role is provided,
                PasswordHash = PasswordHashingHelper.HashPassword(req.Password),
                CreatedAt = DateTime.UtcNow
            };

            var createdUser = await uow.GetRepository<IUserRepository>().CreateUserAsync(user);

            if (createdUser != null)
            {
                return new RegisterResponse(true, "Đăng kí thành công");
            }
            return new RegisterResponse(false, "Đăng kí thất bại");

        }

        public async Task<LoginResponse> LoginAsync(LoginRequest req)
        {
            var user = await uow.GetRepository<IUserRepository>().GetUserByEmailAsync(req.Email);

            if (user == null || !PasswordHashingHelper.VerifyPassword(user.PasswordHash, req.Password))
            {
                return new LoginResponse("Email hoặc mật khẩu không đúng", null, false);
            }

            var token = JwtHelper.GenerateToken(user, configuration);

            return new LoginResponse("Đăng nhập thành công", token, true);
        }

        public Task<bool> IsAdmin(User user)
        {
            return Task.FromResult(user.Role == UserConstants.ADMIN);
        }

        public async Task<bool> IsAdminRequest(Guid? userId)
        {
            if (userId == null) return false;
            var user = await GetUserByIdAsync((Guid)userId);
            return await IsAdmin(user);
        }

        public async Task<User?> GetOrCreateUser(string thirdPartyUserId, string loginMethod)
        {
            var user = await uow.GetRepository<IUserRepository>().GetUserByThirdPartyIdAsync(thirdPartyUserId, loginMethod);
            if (user == null)
            {
                user = new User
                {
                    UserId = Guid.NewGuid(),
                    Role = UserConstants.Customer,
                    ThirdPartyUserId = thirdPartyUserId,
                    LoginMethod = loginMethod,
                };
                return await uow.GetRepository<IUserRepository>().CreateUserAsync(user);
            }
            else
            {
                return user;
            }
        }

        public async Task<bool> ValidateTokenAsync(string token)
        {
            try
            {
                var decodedToken = await FirebaseAuth.DefaultInstance.VerifyIdTokenAsync(token);
                return true;
            }
            catch (FirebaseAuthException)
            {
                return false;
            }
        }

        public async Task<IEnumerable<User?>> GetAllUsersAsync()
        {
            return await uow.GetRepository<IUserRepository>().GetAllUsersAsync();
        }

        public async Task<User?> GetUserByIdAsync(Guid id)
        {
            return await uow.GetRepository<IUserRepository>().GetUserByIdAsync(id);
        }

        public async Task UpdateUserProfileAsync(UpdateUserProfileRequest u)
        {
            var user = await uow.GetRepository<IUserRepository>().GetUserByIdAsync(u.UserId);
            if (user == null)
                throw new Exception("User not found");

            if (!string.IsNullOrWhiteSpace(u.FullName))
                user.FullName = u.FullName;

            if (!string.IsNullOrWhiteSpace(u.Email))
            {
                if (!u.Email.Contains("@"))
                    throw new Exception("Email không hợp lệ.");

                user.Email = u.Email;
            }

            if (!string.IsNullOrWhiteSpace(u.Phone))
            {
                if (u.Phone.Length < 9)
                    throw new Exception("Số điện thoại không hợp lệ.");
                user.Phone = u.Phone;
            }

            if (!string.IsNullOrEmpty(u.PasswordHash))
            {
                user.PasswordHash = PasswordHashingHelper.HashPassword(u.PasswordHash);
            }

            uow.GetRepository<IUserRepository>().UpdateAsync(user);
            await uow.SaveAsync();
        }

        public Task<User?> GetUserByEmailAsync(string email)
        {
            return uow.GetRepository<IUserRepository>().GetUserByEmailAsync(email);
        }

        public async Task<bool> ChangePasswordAsync(string email, string newPassword)
        {
            var passwordHash = PasswordHashingHelper.HashPassword(newPassword);
            try
            {
                var user = await uow.GetRepository<IUserRepository>().GetUserByEmailAsync(email);
                await uow.GetRepository<IUserRepository>().UpdatePasswordAsync(user.UserId, passwordHash);
                return true;
            }
            catch (Exception ex)
            {
                return false;

            }
        }
    }
}