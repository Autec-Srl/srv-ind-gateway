using System.Security.Cryptography;
using System.Text;

namespace myProjectStartCore.Services
{
    /// <summary>
    /// AES-256-GCM authenticated encryption.
    /// Output format: Base64( nonce[12] | tag[16] | ciphertext )
    /// </summary>
    public static class SecurityService
    {
        private const int NonceSize = 12; // 96-bit nonce — recommended for GCM
        private const int TagSize   = 16; // 128-bit authentication tag

        public static string EncryptString(string plainText, string key)
        {
            byte[] keyBytes   = SHA256.HashData(Encoding.UTF8.GetBytes(key));
            byte[] nonce      = RandomNumberGenerator.GetBytes(NonceSize);
            byte[] plainBytes = Encoding.UTF8.GetBytes(plainText);
            byte[] cipher     = new byte[plainBytes.Length];
            byte[] tag        = new byte[TagSize];

            using var aes = new AesGcm(keyBytes, TagSize);
            aes.Encrypt(nonce, plainBytes, cipher, tag);

            byte[] result = new byte[NonceSize + TagSize + cipher.Length];
            nonce.CopyTo(result, 0);
            tag.CopyTo(result, NonceSize);
            cipher.CopyTo(result, NonceSize + TagSize);

            return Convert.ToBase64String(result);
        }

        public static string DecryptString(string cipherText, string key)
        {
            byte[] keyBytes = SHA256.HashData(Encoding.UTF8.GetBytes(key));
            byte[] data     = Convert.FromBase64String(cipherText);

            byte[] nonce  = data[..NonceSize];
            byte[] tag    = data[NonceSize..(NonceSize + TagSize)];
            byte[] cipher = data[(NonceSize + TagSize)..];
            byte[] plain  = new byte[cipher.Length];

            using var aes = new AesGcm(keyBytes, TagSize);
            aes.Decrypt(nonce, cipher, tag, plain); // throws CryptographicException if tag is invalid

            return Encoding.UTF8.GetString(plain);
        }
    }
}
