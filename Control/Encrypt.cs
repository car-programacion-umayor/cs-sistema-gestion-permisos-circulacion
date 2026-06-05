using System;
using System.Security.Cryptography;
using System.Text;

namespace SistemaPermisosCirculacion.Control
{
    /// <summary>
    /// Proporciona métodos para el cifrado y protección de datos sensibles.
    /// </summary>
    public class Encrypt
    {
        /// <summary>
        /// Genera un hash SHA256 a partir de una cadena de texto de entrada.
        /// </summary>
        /// <param name="str">Cadena de texto plano a procesar.</param>
        /// <returns>Representación hexadecimal del hash generado.</returns>
        public static string GetSHA256(string str)
        {
            // Verificación preventiva para asegurar la integridad de la entrada
            if (string.IsNullOrEmpty(str)) return string.Empty;

            using (SHA256 sha256 = SHA256.Create())
            {
                // Codificación del texto de entrada a bytes mediante UTF8 para su procesamiento
                byte[] stream = sha256.ComputeHash(Encoding.UTF8.GetBytes(str));
                StringBuilder sb = new StringBuilder();

                // Representación de cada byte en formato hexadecimal de dos dígitos
                for (int i = 0; i < stream.Length; i++)
                {
                    sb.AppendFormat("{0:x2}", stream[i]);
                }
                return sb.ToString();
            }
        }
    }
}