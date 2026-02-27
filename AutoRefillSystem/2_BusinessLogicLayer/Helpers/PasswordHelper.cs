using System;

namespace AutoRefillSystem.BusinessLogicLayer.Helpers
{
    public static class PasswordHelper
    {
        public static string HashPassword(string password)
        {
            try
            {
                // Positional argument for compatibility
                string hashedPassword = BCrypt.Net.BCrypt.HashPassword(password, 11);
                return hashedPassword;
            }
            catch (Exception ex)
            {
                throw new Exception("Error hashing password", ex);
            }
        }

        public static bool VerifyPassword(string password, string passwordHash)
        {
            try
            {
                bool isPasswordCorrect = BCrypt.Net.BCrypt.Verify(password, passwordHash);
                return isPasswordCorrect;
            }
            catch (Exception ex)
            {
                throw new Exception("Error verifying password", ex);
            }
        }
    }
}