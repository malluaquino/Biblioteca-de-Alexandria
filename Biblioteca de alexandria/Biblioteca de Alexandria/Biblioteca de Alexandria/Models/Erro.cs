using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Biblioteca_de_Alexandria.Models
{
    public class Erro
    {
        private static bool erro;
        private static string msg;

        public static void setErro(bool _erro) { erro = _erro; }
        public static bool getErro() { return erro; }
        public static void setMsg(string _msg) { msg = _msg; }
        public static string getMsg() { return msg; }
    }
}
