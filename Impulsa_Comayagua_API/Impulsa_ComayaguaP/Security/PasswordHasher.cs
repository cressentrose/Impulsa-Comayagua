using System;
using System.Security.Cryptography;

namespace Impulsa_ComayaguaP.Security
{
    public static class PasswordHasher
    {
        private const int Iteraciones = 100000;

        public static string GenerarSalt()
        {
            var bytes = new byte[16];
            using (var rng = RandomNumberGenerator.Create())
            {
                rng.GetBytes(bytes);
            }
            return Convert.ToBase64String(bytes);
        }

        public static string Hash(string password, string salt)
        {
            using (var pbkdf2 = new Rfc2898DeriveBytes(
                password, Convert.FromBase64String(salt), Iteraciones, HashAlgorithmName.SHA256))
            {
                return Convert.ToBase64String(pbkdf2.GetBytes(32));
            }
        }

        public static bool Verificar(string password, string salt, string hashGuardado)
        {
            var a = Convert.FromBase64String(Hash(password, salt));
            var b = Convert.FromBase64String(hashGuardado);
            if (a.Length != b.Length) return false;

            int diff = 0;
            for (int i = 0; i < a.Length; i++) diff |= a[i] ^ b[i];
            return diff == 0;
        }
    }
}
