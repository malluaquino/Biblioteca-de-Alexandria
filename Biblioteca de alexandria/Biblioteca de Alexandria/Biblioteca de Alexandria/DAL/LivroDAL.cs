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
   
    public class LivroDAL
    {
        // Adiciona um novo livro na tabela Livro
        public static void cadastrarLivro(Livro umLivro)
        {
            SqlConnection conn = Conexao.conectar();
            Erro.setErro(false);

            try
            {
                string sql = "INSERT INTO Livro (nm_livro, nm_editora, aa_ano, nm_autor, qt_edicao, nm_genero) " +
                             "VALUES (@titulo, @editora, @ano, @autor, @edicao, @genero)";

                SqlCommand cmd = new SqlCommand(sql, conn);
                cmd.Parameters.AddWithValue("@titulo", umLivro.getTitulo());
                cmd.Parameters.AddWithValue("@editora", umLivro.getEditora());
                cmd.Parameters.AddWithValue("@ano", umLivro.getAno());
                cmd.Parameters.AddWithValue("@autor", umLivro.getAutor());
                // Converte a String da Model para o int que o banco espera
                cmd.Parameters.AddWithValue("@edicao", Convert.ToInt32(umLivro.getEdicao()));
                cmd.Parameters.AddWithValue("@genero", umLivro.getGenero());

                cmd.ExecuteNonQuery();
            }
            catch (Exception ex)
            {
                Erro.setErro(true);
                Erro.setMsg("Erro ao cadastrar o livro: " + ex.Message);
            }
            finally
            {
                Conexao.desconectar();
            }
        }

        // Retorna todos os livros para alimentar o DataGridView (Admin) e o ComboBox (Usuário)
        public static DataTable listarTodos()
        {
            SqlConnection conn = Conexao.conectar();
            DataTable dt = new DataTable();
            Erro.setErro(false);

            try
            {
                string sql = "SELECT cd_livro, nm_livro, nm_editora, aa_ano, nm_autor, qt_edicao, nm_genero FROM Livro";
                SqlDataAdapter da = new SqlDataAdapter(sql, conn);
                da.Fill(dt);
            }
            catch (Exception ex)
            {
                Erro.setErro(true);
                Erro.setMsg("Erro ao listar livros: " + ex.Message);
            }
            finally
            {
                Conexao.desconectar();
            }

            return dt;
        }

        // Altera os dados de um livro existente baseado no cd_livro
        public static void alterarLivro(Livro umLivro)
        {
            SqlConnection conn = Conexao.conectar();
            Erro.setErro(false);

            try
            {
                string sql = "UPDATE Livro SET nm_livro = @titulo, nm_editora = @editora, aa_ano = @ano, " +
                             "nm_autor = @autor, qt_edicao = @edicao, nm_genero = @genero " +
                             "WHERE cd_livro = @id";

                SqlCommand cmd = new SqlCommand(sql, conn);
                cmd.Parameters.AddWithValue("@titulo", umLivro.getTitulo());
                cmd.Parameters.AddWithValue("@editora", umLivro.getEditora());
                cmd.Parameters.AddWithValue("@ano", umLivro.getAno());
                cmd.Parameters.AddWithValue("@autor", umLivro.getAutor());
                cmd.Parameters.AddWithValue("@edicao", Convert.ToInt32(umLivro.getEdicao()));
                cmd.Parameters.AddWithValue("@genero", umLivro.getGenero());
                cmd.Parameters.AddWithValue("@id", umLivro.getCd_livro());

                cmd.ExecuteNonQuery();
            }
            catch (Exception ex)
            {
                Erro.setErro(true);
                Erro.setMsg("Erro ao alterar o livro: " + ex.Message);
            }
            finally
            {
                Conexao.desconectar();
            }
        }

        //  remove o livro (e limpa na lista de desejos tbm)
        public static void excluirLivro(int cdLivro)
        {
            SqlConnection conn = Conexao.conectar();
            Erro.setErro(false);

            try
            {
                // remove da lista de todos os usuarios
                string sqlLista = "DELETE FROM Lista_Usuario WHERE cd_livro = @id";
                SqlCommand cmdL = new SqlCommand(sqlLista, conn);
                cmdL.Parameters.AddWithValue("@id", cdLivro);
                cmdL.ExecuteNonQuery();

                // remove da tabela livros
                string sqlLivro = "DELETE FROM Livro WHERE cd_livro = @id";
                SqlCommand cmdV = new SqlCommand(sqlLivro, conn);
                cmdV.Parameters.AddWithValue("@id", cdLivro);
                cmdV.ExecuteNonQuery();
            }
            catch (Exception ex)
            {
                Erro.setErro(true);
                Erro.setMsg("Erro ao excluir o livro: " + ex.Message);
            }
            finally
            {
                Conexao.desconectar();
            }
        }
    }
}
