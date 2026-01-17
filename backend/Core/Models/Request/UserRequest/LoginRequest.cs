using System.ComponentModel.DataAnnotations;

namespace Core.Models.Request.UserRequest
{
    public class LoginRequest
    {
        [Required(ErrorMessage = "Email là bắt buộc.")]
        public string Email { get; set; } = null!;

        [Required(ErrorMessage = "Mật khẩu là bắt buộc.")]
        public string Password { get; set; } = null!;

    }
}
