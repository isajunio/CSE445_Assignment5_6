using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;

namespace PitWallSecurity
{
    //This section is Ayomide Oshilaja
    public static partial class PitWallCrypto
    {
        /// Encrypts text with AES-256.
        /// Input: plain text string. Output: Base64 ciphertext string.
        
        //==================== Section: Ayomide oshilaja ================================
        public static string Encrypt(string plainText)
        {
            if (plainText == null) throw new ArgumentNullException(nameof(plainText));

            using (Aes aes = Aes.Create())
            {
                aes.Key = CryptoKeys.Key;
                aes.IV = CryptoKeys.IV;
                aes.Mode = CipherMode.CBC;
                aes.Padding = PaddingMode.PKCS7;

                using (ICryptoTransform encryptor = aes.CreateEncryptor())
                {

                    byte[] input = Encoding.UTF8.GetBytes(plainText);
                    byte[] output = encryptor.TransformFinalBlock(input, 0, input.Length);
                    return Convert.ToBase64String(output);

                }
            }
        }

        //==================== Section:Decrypt by Gabriela Martinez ================================
        /// Input: Base64 ciphertext string
        /// Output: original plain text string.
        public static string Decrypt(string cipherText)
        {
            if (cipherText == null) throw new ArgumentNullException(nameof(cipherText));

            byte[] input = Convert.FromBase64String(cipherText.Trim());

            using (Aes aes = Aes.Create())
            {
           
                aes.Key = CryptoKeys.Key;
                aes.IV = CryptoKeys.IV;
                aes.Mode = CipherMode.CBC;
                aes.Padding = PaddingMode.PKCS7;

                using (ICryptoTransform decryptor = aes.CreateDecryptor())
                { 
                    byte[] output = decryptor.TransformFinalBlock(input, 0, input.Length);
                    return Encoding.UTF8.GetString(output);
                }
            }
        }


        //==================== Section: HashPassword by Gabriela Martinez ================================
        ///Every user gets their own salt,
        /// so two users with the same password still get different hashes.
        public static string NewSalt()
        {
            byte[] salt = new byte[16];
            using (RandomNumberGenerator rng = RandomNumberGenerator.Create())
            {
                rng.GetBytes(salt);
            }
            return Convert.ToBase64String(salt);
        }

        // SHA-256 of (salt + password).
        // Input: password string, salt string. 
        //Output: 64-character hex string.
        public static string HashPassword(string password, string salt)
        {
            if (password == null) throw new ArgumentNullException(nameof(password));
            if (salt == null) throw new ArgumentNullException(nameof(salt));

            using (SHA256 sha = SHA256.Create())
            {
                byte[] hash = sha.ComputeHash(Encoding.UTF8.GetBytes(salt + password));
                StringBuilder hex = new StringBuilder(64);
                foreach (byte b in hash)
                {
                    hex.Append(b.ToString("x2"));
                }
                return hex.ToString();
            }
        }

        public static bool VerifyPassword(string password, string salt, string storedHash)
        {
            if (password == null || salt == null || storedHash == null) return false;

            string computed = HashPassword(password, salt);

            int diff = computed.Length ^ storedHash.Length;
            for (int i = 0; i < computed.Length && i < storedHash.Length; i++)
            {
                diff |= computed[i] ^ storedHash[i];
            }
            return diff == 0;
        }

    }
}
