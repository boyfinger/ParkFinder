using System.ComponentModel.DataAnnotations;

namespace Core.Models.Request.UserRequest
{
    public class VerifyCodeRequest
    {
        [Required(ErrorMessage = "Email is required.")]
        public string Email { get; set; } = null!;
        [Required(ErrorMessage = "Code is required.")]
        public string Code { get; set; } = null!;
    }
}
