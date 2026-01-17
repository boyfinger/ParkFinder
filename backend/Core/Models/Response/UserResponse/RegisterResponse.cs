using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Core.Models.Response.UserResponse
{
    public class RegisterResponse
    {
        public RegisterResponse(bool success, string message)
        {
            Success = success;
            Message = message;
        }

        public bool Success { get; set; }   
        public string Message { get; set; }
    }
}
