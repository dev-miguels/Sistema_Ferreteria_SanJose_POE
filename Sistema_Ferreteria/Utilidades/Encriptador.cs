using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Security.Cryptography;

namespace Sistema_Ferreteria.Utilidades
{
    public static class Encriptador
    {
        public static string ConvertirASha256(string textoPlano)
        {
            if (string.IsNullOrEmpty(textoPlano))
                return string.Empty;

            using (SHA256 sha256 = SHA256.Create())
            {
                byte[] bytesEntrada = Encoding.UTF8.GetBytes(textoPlano);
                byte[] bytesHash = sha256.ComputeHash(bytesEntrada);

                StringBuilder constructor = new StringBuilder();
                for (int i = 0; i < bytesHash.Length; i++)
                {
                    // "x2" formatea cada byte en hexadecimal minúscula (64 caracteres en total)
                    constructor.Append(bytesHash[i].ToString("x2"));
                }
                return constructor.ToString();
            }
        }
    }
}
