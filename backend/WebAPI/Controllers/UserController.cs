using System.ComponentModel.DataAnnotations;
using AutoMapper;
using Core.Helpers;
using Core.Interfaces.Services;
using Core.Models.Request.UserRequest;
using FirebaseAdmin.Auth;
using MailKit.Net.Smtp;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Caching.Memory;
using MimeKit;
using Presentation.Helpers;
using Presentation.Models.Presenter.User;

namespace Presentation.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class UserController(IUserService userService, IConfiguration configuration, IMapper mapper, IMemoryCache cache) : ControllerBase
    {

        [AllowAnonymous]
        [HttpPost("register")]
        public async Task<IActionResult> Register(RegisterPresenter pre)
        {
            var model = mapper.Map<RegisterRequest>(pre);

            var validationContext = new ValidationContext(model);
            var validationResults = new List<ValidationResult>();

            if (!Validator.TryValidateObject(model, validationContext, validationResults, true))
            {
                return BadRequest(validationResults);
            }

            var response = await userService.RegisterUserAsync(model);
            if (response.Success)
            {
                return Ok(new { message = response.Message });
            }
            else
            {
                return BadRequest(new { message = response.Message });
            }
        }
        [AllowAnonymous]
        [HttpPost("login")]
        public async Task<IActionResult> Login(LoginPresenter pre)
        {
            var model = mapper.Map<LoginRequest>(pre);

            var validationContext = new ValidationContext(model);
            var validationResults = new List<ValidationResult>();
            if (!Validator.TryValidateObject(model, validationContext, validationResults, true))
            {
                return BadRequest(validationResults);
            }

            var response = await userService.LoginAsync(model);
            if (response.Success)
            {
                return Ok(new { response.Token, response.Message });
            }
            return Unauthorized(new { response.Message });
        }

        [HttpPost("sendEmail")]
        [AllowAnonymous]
        public async Task<IActionResult> SendEmail([FromBody] EmailVerificationRequest req)
        {
            var receiver = req.Email;
            if (string.IsNullOrWhiteSpace(receiver))
            {
                return BadRequest("Email không được để trống.");
            }
            try
            {
                var user = await userService.GetUserByEmailAsync(receiver);
                if (user == null)
                {
                    return NotFound(new { message = "Email không tồn tại trong hệ thống." });
                }

                var random = new Random();
                int code = random.Next(1000, 10000); // Generates a number between 1000 and 9999
                
                await SendMailHelper.SendEmail(
                    configuration["SendMail:sender"],
                    receiver,
                    "Mã xác minh của bạn",
                    configuration["SendMail:password"],
                    $"Mã xác minh của bạn là: {code}"
                );

                SaveCode(receiver, code.ToString());

                return Ok(new { message = "Email đã được gửi thành công." });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = "Đã xảy ra lỗi khi gửi email.", error = ex.Message });
            }
        }

        [HttpPost("verifyCode")]
        [AllowAnonymous]
        public IActionResult VerifyCode([FromBody] VerifyCodeRequest request)
        {
            if (string.IsNullOrWhiteSpace(request.Email) || string.IsNullOrWhiteSpace(request.Code))
            {
                return BadRequest("Email và mã xác minh không được để trống.");
            }
            if (VerifyCode(request.Email, request.Code))
            {
                return Ok(new { message = "Mã xác minh hợp lệ." });
            }
            else
            {
                return BadRequest(new { message = "Mã xác minh không hợp lệ hoặc đã hết hạn." });
            }
        }

        private void SaveCode(string email, string code)
        {
            var cacheEntryOptions = new MemoryCacheEntryOptions()
                .SetAbsoluteExpiration(TimeSpan.FromMinutes(10)); // expires in 10 min

            cache.Set($"reset-code:{email}", code, cacheEntryOptions);
        }

        private bool VerifyCode(string email, string inputCode)
        {
            Console.WriteLine($"email: {email}, inputCode: {inputCode}");
            if (cache.TryGetValue($"reset-code:{email}", out string cachedCode))
            {
                Console.WriteLine($"cachedCode: {cachedCode}");
                return cachedCode == inputCode;
            }
            return false;
        }

        [HttpPost("changePassword")]
        [AllowAnonymous]
        public async Task<IActionResult> ChangePassword([FromBody] ChangePasswordRequest req)
        {
            var email = req.Email;
            var newPassword = req.NewPassword;
            if (string.IsNullOrWhiteSpace(email) || string.IsNullOrWhiteSpace(newPassword))
            {
                return BadRequest(new { message = "Email và mật khẩu mới không được để trống." });
            }

            var isChanged = await userService.ChangePasswordAsync(email, newPassword);
            if (isChanged)
            {
                return Ok(new { message = "Mật khẩu đã được thay đổi thành công." });
            }
            else
            {
                return StatusCode(500, "Đã xảy ra lỗi khi thay đổi mật khẩu.");
            }
        }

        [Authorize]
        [HttpGet("userProfile")]
        public async Task<IActionResult> GetUser()
        {
            var userIdHeader = Request.Headers["userId"].FirstOrDefault();

            if (string.IsNullOrWhiteSpace(userIdHeader) || !Guid.TryParse(userIdHeader, out Guid userId))
            {
                return BadRequest("Invalid or missing userId header.");
            }

            var user = await userService.GetUserByIdAsync(userId);

            if (user == null)
            {
                return NotFound();
            }

            return Ok(user);
        }

        [AllowAnonymous]
        [HttpPost("loginWithGG")]
        public async Task<IActionResult> LoginWithGg([FromBody] TokenModel model)
        {
            try
            {
                // Verify the ID token from Firebase
                var decodedToken = await FirebaseAuth.DefaultInstance
                    .VerifyIdTokenAsync(model.Token);

                var thirdPartyUserId = decodedToken.Uid;

                if (string.IsNullOrEmpty(thirdPartyUserId)) return Unauthorized(new { message = "Invalid token, email is missing." });

                // Create or update the user in the database

                var user = await userService.GetOrCreateUser(thirdPartyUserId, "google");

                // Create a JWT token for the session
                var jwtToken = JwtHelper.GenerateToken(user, configuration);

                // Return the JWT token and user ID
                return Ok(new { Token = jwtToken });
            }
            catch (FirebaseAuthException ex)
            {
                // Handle Firebase token verification error
                return Unauthorized(new { message = "Token is invalid or expired", error = ex.Message });
            }
            catch (Exception ex)
            {
                // Handle any other errors
                return StatusCode(500, new { message = "An error occurred", error = ex.Message });
            }
        }

        [AllowAnonymous]
        [HttpGet("GetAllUsers")]
        public async Task<IActionResult> GetAllUsers()
        {
            var users = await userService.GetAllUsersAsync();
            return Ok(users);
        }
        [Authorize]
        [HttpGet("GetUserById")]
        public async Task<IActionResult> GetUserById(Guid id)
        {
            var user = await userService.GetUserByIdAsync(id);
            return Ok(user);
        }
        [Authorize]
        [HttpPost("UpdateProfile")]
        public async Task<IActionResult> UpdateUserProfile(UpdateProfilePresenter presenter)
        {
            var userIdClaim = User.FindFirst("Id")?.Value;
            if (string.IsNullOrEmpty(userIdClaim))
                return Unauthorized();

            // Validate dữ liệu đầu vào
            if (string.IsNullOrWhiteSpace(presenter.FullName))
                return BadRequest(new { message = "FullName không được để trống." });

            if (string.IsNullOrWhiteSpace(presenter.Email))
                return BadRequest(new { message = "Email không được để trống." });

            if (!string.IsNullOrWhiteSpace(presenter.Email) && !presenter.Email.Contains("@"))
                return BadRequest(new { message = "Email không hợp lệ." });

            if (!string.IsNullOrWhiteSpace(presenter.Phone) && presenter.Phone.Length < 9)
                return BadRequest(new { message = "Số điện thoại không hợp lệ." });

            var request = mapper.Map<UpdateUserProfileRequest>(presenter);
            request.UserId = Guid.Parse(userIdClaim);

            await userService.UpdateUserProfileAsync(request);
            return Ok(new { message = "User profile updated successfully." });
        }
    }

    public class TokenModel
    {
        public string? Token { get; set; }
    }

}