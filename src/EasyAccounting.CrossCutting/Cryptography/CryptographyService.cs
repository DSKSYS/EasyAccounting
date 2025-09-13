using System.Security.Cryptography;
using Microsoft.Extensions.Configuration;
using System.Text;

namespace EasyAccounting.CrossCutting.Cryptography
{
    public class CryptographyService : ICryptographyService
    {
        private readonly byte[] _aesKey;
        private readonly byte[] _aesIv;

        public CryptographyService(IConfiguration configuration)
        {
            var key = configuration.GetValue<string>("Crypto:AesKey") ?? throw new InvalidOperationException("AesKey missing");
            var iv = configuration.GetValue<string>("Crypto:AesIv") ?? throw new InvalidOperationException("AesIv missing");
            _aesKey = Convert.FromBase64String(key);
            _aesIv = Convert.FromBase64String(iv);
        }

        public string HashPassword(string password)
        {
            var salt = RandomNumberGenerator.GetBytes(16);
            using var pbkdf2 = new Rfc2898DeriveBytes(password, salt, 100_000, HashAlgorithmName.SHA256);
            var hash = pbkdf2.GetBytes(32);
            var result = new byte[1 + salt.Length + hash.Length];
            result[0] = 0x01;
            Buffer.BlockCopy(salt, 0, result, 1, salt.Length);
            Buffer.BlockCopy(hash, 0, result, 1 + salt.Length, hash.Length);
            return Convert.ToBase64String(result);
        }

        public bool VerifyPassword(string hashed, string candidate)
        {
            var data = Convert.FromBase64String(hashed);
            if (data[0] != 0x01) return false;
            var salt = new byte[16];
            Buffer.BlockCopy(data, 1, salt, 0, salt.Length);
            var storedHash = new byte[32];
            Buffer.BlockCopy(data, 1 + salt.Length, storedHash, 0, storedHash.Length);
            using var pbkdf2 = new Rfc2898DeriveBytes(candidate, salt, 100_000, HashAlgorithmName.SHA256);
            var computed = pbkdf2.GetBytes(32);
            return CryptographicOperations.FixedTimeEquals(storedHash, computed);
        }

        public string EncryptString(string plain)
        {
            using var aes = Aes.Create();
            aes.Key = _aesKey;
            aes.IV = _aesIv;
            using var encryptor = aes.CreateEncryptor(aes.Key, aes.IV);
            var plainBytes = Encoding.UTF8.GetBytes(plain);
            var cipher = encryptor.TransformFinalBlock(plainBytes, 0, plainBytes.Length);
            return Convert.ToBase64String(cipher);
        }

        public string DecryptString(string cipher)
        {
            using var aes = Aes.Create();
            aes.Key = _aesKey;
            aes.IV = _aesIv;
            using var decryptor = aes.CreateDecryptor(aes.Key, aes.IV);
            var cipherBytes = Convert.FromBase64String(cipher);
            var plain = decryptor.TransformFinalBlock(cipherBytes, 0, cipherBytes.Length);
            return Encoding.UTF8.GetString(plain);
        }
    }
}
