using System.ComponentModel.DataAnnotations;

namespace Core.Models.Request.UserRequest
{
    public class ChangePasswordRequest
    {
        [Required(ErrorMessage = "Email is required.")]
        public string Email { get; set; } = null!;
        [Required(ErrorMessage = "New password is required.")]
        [StringLength(24, MinimumLength = 6, ErrorMessage = "Password must be between 6 and 24 characters.")]
        public string NewPassword { get; set; } = null!;
    }
}
