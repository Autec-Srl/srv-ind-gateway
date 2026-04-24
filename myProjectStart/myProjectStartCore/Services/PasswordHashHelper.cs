namespace myProjectStartCore.Services
{
    /// <summary>
    /// Static helper for hashing and verifying passwords (external users, not in AD).
    /// Uses BCrypt for one-way hashing with salt.
    /// </summary>
    public static class PasswordHashHelper
    {
        public static string HashPassword(string password)
        {
            return BCrypt.Net.BCrypt.HashPassword(password, BCrypt.Net.BCrypt.GenerateSalt());
        }

        public static bool VerifyPassword(string password, string hash)
        {
            if (string.IsNullOrEmpty(hash)) return false;
            try
            {
                return BCrypt.Net.BCrypt.Verify(password, hash);
            }
            catch
            {
                return false;
            }
        }
    }
}
