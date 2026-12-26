using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data.SqlClient;

namespace Biblioteca_de_Alexandria.DAL
{
    class Conexao
    {
        private static string strConn = @"Data Source=.\SQLEXPRESS;Initial Catalog=dbBIBLIOTECA;Integrated Security=True";

        private static SqlConnection conn = null;

        public static SqlConnection conectar()
        {
            try
            {
                conn = new SqlConnection(strConn);
                conn.Open();
                return conn;
            }
            catch (Exception ex)
            {
                // Se der erro  avisa aqui
                throw new Exception("Erro ao conectar no banco: " + ex.Message);
            }
        }

        public static void desconectar()
        {
            if (conn != null && conn.State == System.Data.ConnectionState.Open)
            {
                conn.Close();
            }
        }
    }
}