using Konscious.Security.Cryptography;
using System.Security.Cryptography;
using System.Text;

namespace ContactlistAPI.Services
{
    public class SecurityService
    {
        public static string HashPassword(string password)
        {
            byte[] salt=RandomNumberGenerator.GetBytes(16);
            var argon2 = new Argon2id(Encoding.UTF8.GetBytes(password))
            {
                Salt = salt,
                DegreeOfParallelism = 1,
                Iterations = 4,
                MemorySize = 1024 * 64
            };
            byte[] hash = argon2.GetBytes(32);
            //store as:salt.hash
            return $"{Convert.ToBase64String(salt)}.{Convert.ToBase64String(hash)}";
        }
        public static bool VerifyPassword(string password,string storedHash)
        {
            var parts = storedHash.Split(".");
            var salt = Convert.FromBase64String(parts[0]);
            var hash=Convert.FromBase64String(parts[1]);

            var argon2 = new Argon2id(Encoding.UTF8.GetBytes(password))
            {
                Salt = salt,
                DegreeOfParallelism = 1,
                Iterations = 4,
                MemorySize = 1024 * 64
            };
            var computedHash=argon2.GetBytes(32);
            return computedHash.SequenceEqual(hash);

        }
    }
}
