

using System.Security.Cryptography;
using System.Text;

namespace ContactlistAPI.Services.Securtiy
{
    public class AesEncryptionService : IEncryptionService
    {
        private readonly byte[] _key;
        private readonly byte[] _iv;


        public AesEncryptionService(IConfiguration configuration)
        {
            _key = Convert.FromBase64String(configuration["Encryption:Key"]);
            _iv = Convert.FromBase64String(configuration["Encryption:IV"]);
        }
        public string Decrypt(string ciphertext)
        {
            using var aes=Aes.Create();
            aes.Key= _key;
            aes.IV= _iv;

            using var decryptor = aes.CreateDecryptor();
            var bytes=Convert.FromBase64String(ciphertext);

            var decryptedBytes = decryptor.TransformFinalBlock(bytes, 0, bytes.Length);
            return Encoding.UTF8.GetString(decryptedBytes);

        }

        public string Encrypt(string plainText)
        {
            using var aes = Aes.Create();
            aes.Key= _key;
            aes.IV= _iv;

            using var encryptor = aes.CreateEncryptor();
            var bytes=Encoding.UTF8.GetBytes(plainText);

            var encryptedBytes=encryptor.TransformFinalBlock(bytes, 0, bytes.Length);
            return Convert.ToBase64String(encryptedBytes);

        }
    }
}
