using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data;
using System.Data.SqlClient;
using Biblioteca_de_Alexandria.Models;

namespace Biblioteca_de_Alexandria.DAL
{

    public class EnderecoDAL
    {
        //Insere o endereço no banco e retorna o CD gerado pelo IDENTITY
        public static int cadastrarEndereco(Endereco umEndereco)
        {
            SqlConnection conn = Conexao.conectar();
            int idGerado = 0;
            Erro.setErro(false);

            try
            {
                string sql = "INSERT INTO Endereco (qt_CEP, sg_estado, nm_cidade, nm_rua, nm_bairro) " +
                             "VALUES (@cep, @estado, @cidade, @rua, @bairro); " +
                             "SELECT SCOPE_IDENTITY();"; // Recupera o ID gerado automaticamente

                SqlCommand cmd = new SqlCommand(sql, conn);

                // Limpa hifens do ViaCEP para converter com segurança para int
                string cepLimpo = umEndereco.getCEP().Replace("-", "").Trim();
                cmd.Parameters.AddWithValue("@cep", Convert.ToInt32(cepLimpo));
                cmd.Parameters.AddWithValue("@estado", umEndereco.getEstado());
                cmd.Parameters.AddWithValue("@cidade", umEndereco.getCidade());
                cmd.Parameters.AddWithValue("@rua", umEndereco.getRua());
                cmd.Parameters.AddWithValue("@bairro", umEndereco.getBairro());

                // Executa o comando e captura o CD de retorno
                idGerado = Convert.ToInt32(cmd.ExecuteScalar());
            }
            catch (Exception ex)
            {
                Erro.setErro(true);
                Erro.setMsg("Erro ao salvar endereço: " + ex.Message);
            }
            finally
            {
                Conexao.desconectar();
            }

            return idGerado;
        }

        //  Altera os dados do endereço baseado no cd_endereco (vindo do grid do Admin)
        public static void alterarEndereco(Endereco umEndereco)
        {
            SqlConnection conn = Conexao.conectar();
            Erro.setErro(false);

            try
            {
                string sql = "UPDATE Endereco SET qt_CEP = @cep, sg_estado = @estado, " +
                             "nm_cidade = @cidade, nm_rua = @rua, nm_bairro = @bairro " +
                             "WHERE cd_endereco = @id";

                SqlCommand cmd = new SqlCommand(sql, conn);

                string cepLimpo = umEndereco.getCEP().Replace("-", "").Trim();
                cmd.Parameters.AddWithValue("@cep", Convert.ToInt32(cepLimpo));
                cmd.Parameters.AddWithValue("@estado", umEndereco.getEstado());
                cmd.Parameters.AddWithValue("@cidade", umEndereco.getCidade());
                cmd.Parameters.AddWithValue("@rua", umEndereco.getRua());
                cmd.Parameters.AddWithValue("@bairro", umEndereco.getBairro());
                // Converte o cd_endereco de String (da Model) para int (do Banco)
                cmd.Parameters.AddWithValue("@id", Convert.ToInt32(umEndereco.getCd_endereco()));

                cmd.ExecuteNonQuery();
            }
            catch (Exception ex)
            {
                Erro.setErro(true);
                Erro.setMsg("Erro ao alterar endereço: " + ex.Message);
            }
            finally
            {
                Conexao.desconectar();
            }
        }

        //  Exclui o endereço
        public static void excluirEndereco(int cdEndereco)
        {
            SqlConnection conn = Conexao.conectar();
            Erro.setErro(false);

            try
            {
                string sql = "DELETE FROM Endereco WHERE cd_endereco = @id";

                SqlCommand cmd = new SqlCommand(sql, conn);
                cmd.Parameters.AddWithValue("@id", cdEndereco);

                cmd.ExecuteNonQuery();
            }
            catch (Exception ex)
            {
                Erro.setErro(true);
                Erro.setMsg("Erro ao excluir endereço: " + ex.Message);
            }
            finally
            {
                Conexao.desconectar();
            }
        }
    }
}
