using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Security.Cryptography;

namespace Biblioteca_de_Alexandria.BLL
{
    public class Criptografia
    {
        public static string GerarHash(string senha)
        {
            // Cria o objeto do algoritmo SHA256
            //ele é do tipo SHA256
            using (SHA256 sha256Hash = SHA256.Create())
            {
                // Transforma a senha em bytes
                byte[] bytes = sha256Hash.ComputeHash(Encoding.UTF8.GetBytes(senha));

                // Converte os bytes de volta para uma string hexadecimal
                StringBuilder builder = new StringBuilder();
                for (int i = 0; i < bytes.Length; i++)
                {
                    builder.Append(bytes[i].ToString("x2"));
                }
                return builder.ToString();
            }
        }
    }
}
