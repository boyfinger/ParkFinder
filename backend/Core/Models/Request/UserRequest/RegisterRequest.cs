using System.ComponentModel.DataAnnotations;

namespace Core.Models.Request.UserRequest
{
    public class RegisterRequest
    {
        [Required(ErrorMessage = "Email là bắt buộc.")]
        [EmailAddress(ErrorMessage = "Định dạng email không hợp lệ.")]
        public string Email { get; set; } = null!;

        [Required(ErrorMessage = "Mật khẩu là bắt buộc.")]
        [Length(6, 24, ErrorMessage = "Mật khẩu phải từ 6 đến 24 ký tự.")]
        public string Password { get; set; } = null!;

        [Required(ErrorMessage = "Họ và tên là bắt buộc.")]
        public string FullName { get; set; } = null!;

        [Phone(ErrorMessage = "Định dạng số điện thoại không hợp lệ.")]
        public string? PhoneNumber { get; set; }

        public string? Role { get; set; }
    }
}
