using LostAndFound.Models;
using Microsoft.AspNetCore.Identity;

namespace LostAndFound.Services
{
    // Hashes and verifies user passwords with ASP.NET Core's PasswordHasher (PBKDF2).
    public class PasswordService
    {
        private readonly PasswordHasher<User> _hasher = new();

        public string Hash(User user, string password)
        {
            return _hasher.HashPassword(user, password);
        }

        // Returns true if the password matches. needsRehash is true when the stored
        // value is an old plain-text password, so the caller can replace it with a hash.
        public bool Verify(User user, string password, out bool needsRehash)
        {
            needsRehash = false;

            try
            {
                var result = _hasher.VerifyHashedPassword(user, user.Password, password);

                if (result == PasswordVerificationResult.SuccessRehashNeeded)
                {
                    needsRehash = true;
                    return true;
                }

                if (result == PasswordVerificationResult.Success)
                {
                    return true;
                }
            }
            catch (FormatException)
            {
                // Stored value is not a hash (old plain-text password).
            }

            // Support accounts created before hashing was added.
            if (user.Password == password)
            {
                needsRehash = true;
                return true;
            }

            return false;
        }
    }
}
