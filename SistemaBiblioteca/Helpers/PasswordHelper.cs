using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Web;

namespace SistemaBiblioteca.Helpers
{
    public class PasswordHelper
    {
        private const int SaltSize = 16; // 128 bits
        private const int HashSize = 20; // 160 bits
        private const int HashIterations = 10000;

        /// <summary>
        /// Hash una contraseña usando PBKDF2
        /// </summary>
        public static string HashPassword(string password)
        {
            // Generar salt aleatorio
            using (var rng = new RNGCryptoServiceProvider())
            {
                byte[] salt = new byte[SaltSize];
                rng.GetBytes(salt);

                // Hash la contraseña
                using (var pbkdf2 = new Rfc2898DeriveBytes(password, salt, HashIterations))
                {
                    byte[] hash = pbkdf2.GetBytes(HashSize);

                    // Combina salt + hash
                    byte[] hashWithSalt = new byte[SaltSize + HashSize];
                    Array.Copy(salt, 0, hashWithSalt, 0, SaltSize);
                    Array.Copy(hash, 0, hashWithSalt, SaltSize, HashSize);

                    // Retorna como string Base64
                    return Convert.ToBase64String(hashWithSalt);
                }
            }
        }

        /// <summary>
        /// Verifica una contraseña contra un hash
        /// </summary>
        public static bool VerifyPassword(string password, string hash)
        {
            try
            {
                // Decodifica el hash
                byte[] hashWithSalt = Convert.FromBase64String(hash);

                // Extrae el salt
                byte[] salt = new byte[SaltSize];
                Array.Copy(hashWithSalt, 0, salt, 0, SaltSize);

                // Hashea la contraseña con el mismo salt
                using (var pbkdf2 = new Rfc2898DeriveBytes(password, salt, HashIterations))
                {
                    byte[] hash2 = pbkdf2.GetBytes(HashSize);

                    // Compara el hash almacenado con el calculado
                    for (int i = 0; i < HashSize; i++)
                    {
                        if (hashWithSalt[i + SaltSize] != hash2[i])
                            return false;
                    }

                    return true;
                }
            }
            catch
            {
                return false;
            }
        }

        /// <summary>
        /// Valida que la contraseña cumpla requisitos de seguridad
        /// </summary>
        public static bool ValidatePasswordStrength(string password)
        {
            if (string.IsNullOrWhiteSpace(password))
                return false;

            if (password.Length < 4)
                return false;

            return true;
        }

        /// <summary>
        /// Genera mensaje de error si la contraseña no es válida
        /// </summary>
        public static string GetPasswordErrorMessage(string password)
        {
            if (string.IsNullOrWhiteSpace(password))
                return "La contraseña es requerida";

            if (password.Length < 4)
                return "La contraseña debe tener al menos 4 caracteres";

            return "";
        }
    }
}
