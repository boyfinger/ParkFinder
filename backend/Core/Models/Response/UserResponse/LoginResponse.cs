using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Core.Models.Response.UserResponse
{
    public class LoginResponse
    {
        public LoginResponse(string message, string? token, bool success)
        {
            Message = message;
            Token = token;
            Success = success;
        }

        public string Message { get; set; }
        public string? Token { get; set; }
        public bool Success { get; set; }
    }
}
