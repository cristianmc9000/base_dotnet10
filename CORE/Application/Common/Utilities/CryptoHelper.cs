using System.Security.Cryptography;
using System.Text;

namespace Application.Common.Utilities;

public static class CryptoHelper
{
    /// <summary>
    /// Genera un hash MD5 de la cadena proporcionada
    /// </summary>
    /// <param name="input">Cadena a hashear</param>
    /// <returns>Hash MD5 en formato hexadecimal</returns>
    public static string MD5Hash(string input)
    {
        if (string.IsNullOrEmpty(input))
            return string.Empty;

        using (var md5 = MD5.Create())
        {
            byte[] inputBytes = Encoding.UTF8.GetBytes(input);
            byte[] hashBytes = md5.ComputeHash(inputBytes);

            // Convertir el array de bytes a string hexadecimal
            StringBuilder sb = new StringBuilder();
            for (int i = 0; i < hashBytes.Length; i++)
            {
                sb.Append(hashBytes[i].ToString("x2"));
            }
            return sb.ToString();
        }
    }

    /// <summary>
    /// Verifica si una contraseña coincide con su hash MD5
    /// </summary>
    /// <param name="password">Contraseña en texto plano</param>
    /// <param name="hash">Hash MD5 almacenado</param>
    /// <returns>True si coinciden, False en caso contrario</returns>
    public static bool VerifyMD5Hash(string password, string hash)
    {
        if (string.IsNullOrEmpty(password) || string.IsNullOrEmpty(hash))
            return false;

        string hashOfInput = MD5Hash(password);
        return string.Equals(hashOfInput, hash, StringComparison.OrdinalIgnoreCase);
    }
}