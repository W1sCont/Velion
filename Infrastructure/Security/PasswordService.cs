using Domain;
using Microsoft.AspNetCore.Identity;

namespace Infrastructure.Security
{
    public class PasswordService
    {
        private readonly PasswordHasher<User> _passwordHasher = new();

        // password hash
        public string HashPassword(User user, string password)
        {
            return _passwordHasher.HashPassword(user, password);
        }

        //password check
        public bool VerifyPassword(User user, string hashedPassword, string password)
        {
            var result = _passwordHasher.VerifyHashedPassword(
                user,
                hashedPassword,
                password
            );

            return result == PasswordVerificationResult.Success ||
                   result == PasswordVerificationResult.SuccessRehashNeeded;
        }
    }
}