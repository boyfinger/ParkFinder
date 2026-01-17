using Microsoft.AspNetCore.Identity;

namespace DataAccessLayer.Helpers
{
    public class PasswordHashingHelper
    {
        private static readonly IPasswordHasher<object> _hasher = new PasswordHasher<object>();

        public static string HashPassword(string input)
        {
            return _hasher.HashPassword(null, input);
        }

        public static bool VerifyPassword(string hashedInput, string rawInput)
        {
            var result = _hasher.VerifyHashedPassword(null, hashedInput, rawInput);
            return result == PasswordVerificationResult.Success;
        }
    }
}
