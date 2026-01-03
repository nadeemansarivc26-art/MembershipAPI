using Microsoft.AspNetCore.Identity;

namespace Membership.Infrastructure.Security
{
    public static class PasswordHasher
    {
        private static readonly PasswordHasher<string> _hasher = new();

        public static string Hash(string password)
            => _hasher.HashPassword(null!, password);

        public static bool Verify(string password, string hash)
            => _hasher.VerifyHashedPassword(null!, hash, password)
               == PasswordVerificationResult.Success;

        public static bool VerifyUserPassword(string hashedPasswordFromDatabase, string providedPassword)
        {
            var result = _hasher.VerifyHashedPassword(null!, hashedPasswordFromDatabase, providedPassword);

            if (result == PasswordVerificationResult.Success || result == PasswordVerificationResult.SuccessRehashNeeded)
            {
                // Password is correct
                // If SuccessRehashNeeded, you should re-hash and update the stored password
                return true;
            }
            return false;
        }
    }
}
