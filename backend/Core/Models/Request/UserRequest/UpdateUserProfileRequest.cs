using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Core.Models.Request.UserRequest
{
    public class UpdateUserProfileRequest
    {
        public Guid UserId { get; set; }

        public string? FullName { get; set; }

        public string Email { get; set; } = null!;

        public string PasswordHash { get; set; } = null!;

        public string? Phone { get; set; }

    }
}
