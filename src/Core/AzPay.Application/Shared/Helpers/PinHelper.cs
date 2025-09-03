using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;

namespace AzPay.Application.Shared.Helpers
{
    public static class PinHelper
    {
        // PIN hash + salt yaradılır
        public static string HashPin(string pinCode)
        {
            // 16 byte random salt
            byte[] salt = RandomNumberGenerator.GetBytes(16);

            // PBKDF2 ilə hash
            var pbkdf2 = new Rfc2898DeriveBytes(pinCode, salt, 100000, HashAlgorithmName.SHA256);
            byte[] hash = pbkdf2.GetBytes(32);

            // Salt və Hash birlikdə saxlanılır
            return Convert.ToBase64String(salt) + ":" + Convert.ToBase64String(hash);
        }

        // PIN doğrulama
        public static bool VerifyPin(string enteredPin, string storedHash)
        {
            var parts = storedHash.Split(':');
            if (parts.Length != 2)
                return false;

            byte[] salt = Convert.FromBase64String(parts[0]);
            byte[] storedHashBytes = Convert.FromBase64String(parts[1]);

            var pbkdf2 = new Rfc2898DeriveBytes(enteredPin, salt, 100000, HashAlgorithmName.SHA256);
            byte[] enteredHash = pbkdf2.GetBytes(32);

            // FixedTimeEquals -> timing attack qorunması
            return CryptographicOperations.FixedTimeEquals(storedHashBytes, enteredHash);
        }
    }
}
