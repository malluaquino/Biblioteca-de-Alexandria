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
   
    public class ListaDesejoDAL
    {
        // 1. CREATE: Adiciona um livro à lista de desejos do utilizador
        public static void salvarDesejo(ListaDesejo umaLista)
        {
            SqlConnection conn = Conexao.conectar();
            Erro.setErro(false);

            try
            {
                string sql = "INSERT INTO Lista_Usuario (cd_usuario, cd_livro) VALUES (@idUsuario, @idLivro)";

                SqlCommand cmd = new SqlCommand(sql, conn);
                cmd.Parameters.AddWithValue("@idUsuario", umaLista.getCdUsuario());
                cmd.Parameters.AddWithValue("@idLivro", umaLista.getCdLivro());

                cmd.ExecuteNonQuery();
            }
            catch (Exception ex)
            {
                Erro.setErro(true);
                Erro.setMsg("Erro ao adicionar o livro à lista: " + ex.Message);
            }
            finally
            {
                Conexao.desconectar();
            }
        }

        // verifica se o livro já existe na lista do usuario
        public static bool existeNaLista(int cdUsuario, int cdLivro)
        {
            SqlConnection conn = Conexao.conectar();
            bool existe = false;
            Erro.setErro(false);

            try
            {
                string sql = "SELECT COUNT(*) FROM Lista_Usuario WHERE cd_usuario = @idUsuario AND cd_livro = @idLivro"; 

                SqlCommand cmd = new SqlCommand(sql, conn);
                cmd.Parameters.AddWithValue("@idUsuario", cdUsuario);
                cmd.Parameters.AddWithValue("@idLivro", cdLivro);

                int registros = Convert.ToInt32(cmd.ExecuteScalar());
                if (registros > 0)
                {
                    existe = true;//se devolver 1 significa que já tem um livro na lista
                }
            }
            catch (Exception ex)
            {
                Erro.setErro(true);
                Erro.setMsg("Erro ao validar duplicados: " + ex.Message);
            }
            finally
            {
                Conexao.desconectar();
            }

            return existe;
        }

        // retorna os títulos e autores dos livros do usuario logado
        public static DataTable obterListaPorUtilizador(int cdUsuario)
        {
            SqlConnection conn = Conexao.conectar();
            DataTable dt = new DataTable();
            Erro.setErro(false);

            try
            {
               
                string sql = "SELECT L.nm_livro, L.nm_autor FROM Lista_Usuario LU " +
                             "INNER JOIN Livro L ON LU.cd_livro = L.cd_livro " +
                             "WHERE LU.cd_usuario = @idUsuario"; 

                SqlCommand cmd = new SqlCommand(sql, conn);

                
                cmd.Parameters.AddWithValue("@idUsuario", cdUsuario);

                SqlDataAdapter da = new SqlDataAdapter(cmd);
                da.Fill(dt);
            }
            catch (Exception ex)
            {
                Erro.setErro(true);
                Erro.setMsg("Erro ao carregar a lista de desejos: " + ex.Message);
            }
            finally
            {
                Conexao.desconectar();
            }

            return dt;
        }

        // removo o livro da lista do usuario
        public static void excluirDesejo(int cdUsuario, int cdLivro)
        {
            SqlConnection conn = Conexao.conectar();
            Erro.setErro(false);

            try
            {
                // Deleta o registro onde o Usuário E o Livro batem com o que foi selecionado
                string sql = "DELETE FROM Lista_Usuario WHERE cd_usuario = @idUsuario AND cd_livro = @idLivro";

                SqlCommand cmd = new SqlCommand(sql, conn);
                cmd.Parameters.AddWithValue("@idUsuario", cdUsuario);
                cmd.Parameters.AddWithValue("@idLivro", cdLivro);

                cmd.ExecuteNonQuery();
            }
            catch (Exception ex)
            {
                Erro.setErro(true);
                Erro.setMsg("Erro ao remover o livro da lista: " + ex.Message);
            }
            finally
            {
                Conexao.desconectar();
            }
        }
    }
}
