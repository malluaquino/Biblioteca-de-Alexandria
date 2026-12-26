using Biblioteca_de_Alexandria.Models;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;


namespace Biblioteca_de_Alexandria.DAL
{
public class UsuarioDAL
    {
        // bate usuario e senha0
        public static Usuario consultarLogin(string username, string senhaCriptografada)
        {
            SqlConnection conn = Conexao.conectar();
            Usuario usuarioLogado = null;
            Erro.setErro(false);

            try
            {
                // Busca o usuário baseado no nome de usuário (nm_user) e na senha criptografada
                string sql = "SELECT cd_usuario, nm_usuario, nm_user, ic_admin FROM Usuario " +
                             "WHERE nm_user = @user AND ds_senha = @senha";

                SqlCommand cmd = new SqlCommand(sql, conn);
                cmd.Parameters.AddWithValue("@user", username);
                cmd.Parameters.AddWithValue("@senha", senhaCriptografada);

                SqlDataReader dr = cmd.ExecuteReader();

                if (dr.Read())
                {
                    usuarioLogado = new Usuario();
                    // Preenche o objeto com o que veio do banco para usar na navegação das telas
                    usuarioLogado.setCd_usuario(Convert.ToInt32(dr["cd_usuario"]));
                    usuarioLogado.setNome(dr["nm_usuario"].ToString());
                    usuarioLogado.setUser(dr["nm_user"].ToString());
                    usuarioLogado.setIc_admin(Convert.ToBoolean(dr["ic_admin"]));
                }
                else
                {
                    Erro.setErro(true);
                    Erro.setMsg("Usuário ou senha incorretos!");
                }
                dr.Close();
            }
            catch (Exception ex)
            {
                Erro.setErro(true);
                Erro.setMsg("Erro ao validar login: " + ex.Message);
            }
            finally
            {
                Conexao.desconectar();
            }

            return usuarioLogado;
        }

        // salva endereço pego o cd e salva no usuario
        public static void cadastrarUsuario(Usuario umUsuario, Endereco umEndereco)
        {
            SqlConnection conn = Conexao.conectar();
            Erro.setErro(false);

            try
            {
                
                string sqlEndereco = "INSERT INTO Endereco (qt_CEP, sg_estado, nm_cidade, nm_rua, nm_bairro) " +
                                     "VALUES (@cep, @estado, @cidade, @rua, @bairro); " +
                                     "SELECT SCOPE_IDENTITY();"; // Pega o cd que acabou de ser gerado

                SqlCommand cmdE = new SqlCommand(sqlEndereco, conn);
                string cepApenasNumeros = umEndereco.getCEP().Replace("-", "").Replace(".", "").Trim();
                cmdE.Parameters.AddWithValue("@cep", Convert.ToInt32(cepApenasNumeros));
                cmdE.Parameters.AddWithValue("@estado", umEndereco.getEstado());
                cmdE.Parameters.AddWithValue("@cidade", umEndereco.getCidade());
                cmdE.Parameters.AddWithValue("@rua", umEndereco.getRua());
                cmdE.Parameters.AddWithValue("@bairro", umEndereco.getBairro());

                // Executa e guarda o cd do endereço gerado
                int idEnderecoGerado = Convert.ToInt32(cmdE.ExecuteScalar());

              
                string sqlUsuario = "INSERT INTO Usuario (nm_usuario, nm_user, ds_email, ds_senha, qt_telefone, ic_admin, cd_endereco) " +
                                    "VALUES (@nome, @user, @email, @senha, @telefone, @admin, @id_end); " +
                                    "SELECT SCOPE_IDENTITY();"; //pega o cd usuario

                SqlCommand cmdU = new SqlCommand(sqlUsuario, conn);
                cmdU.Parameters.AddWithValue("@nome", umUsuario.getNome());
                cmdU.Parameters.AddWithValue("@user", umUsuario.getUser());
                cmdU.Parameters.AddWithValue("@email", umUsuario.getEmail());
                cmdU.Parameters.AddWithValue("@senha", umUsuario.getSenha());

                string telefoneLimpo = umUsuario.getTelefone().ToString().Trim();
                // Limpa qualquer formatação que venha da tela
                telefoneLimpo = telefoneLimpo.Replace(" ", "").Replace("-", "").Replace("(", "").Replace(")", "");
                cmdU.Parameters.AddWithValue("@telefone", Convert.ToInt64(telefoneLimpo));
                cmdU.Parameters.AddWithValue("@admin", umUsuario.getIc_admin());
                cmdU.Parameters.AddWithValue("@id_end", idEnderecoGerado);

                
                int idUsuarioGerado = Convert.ToInt32(cmdU.ExecuteScalar());
               
                umUsuario.setCd_usuario(idUsuarioGerado);
            }
            catch (Exception ex)
            {
                Erro.setErro(true);
                Erro.setMsg("Erro ao cadastrar: " + ex.Message);
            }
            finally
            {
                Conexao.desconectar();
            }
        }

        // Lista usuários e endereços juntos
        public static DataTable listarTodos()
        {
            SqlConnection conn = Conexao.conectar();
            DataTable dt = new DataTable();
            Erro.setErro(false);

            try
            {
                
                string sql = "SELECT u.cd_usuario, u.nm_usuario, u.nm_user, u.ds_email, u.ds_senha, u.qt_telefone, u.ic_admin, " +
                             "e.cd_endereco, e.qt_CEP, e.sg_estado, e.nm_cidade, e.nm_rua, e.nm_bairro " +
                             "FROM Usuario u " +
                             "INNER JOIN Endereco e ON u.cd_endereco = e.cd_endereco";

                SqlDataAdapter da = new SqlDataAdapter(sql, conn);
                da.Fill(dt);
            }
            catch (Exception ex)
            {
                Erro.setErro(true);
                Erro.setMsg("Erro ao listar usuários: " + ex.Message);
            }
            finally
            {
                Conexao.desconectar();
            }

            return dt;
        }

        //(Admin): Altera os dados do Usuário e do Endereço correspondente
        public static void alterarUsuario(Usuario umUsuario, Endereco umEndereco)
        {
            SqlConnection conn = Conexao.conectar();
            Erro.setErro(false);

            try
            {
              
                string sqlEndereco = "UPDATE Endereco SET qt_CEP = @cep, sg_estado = @estado, " +
                                     "nm_cidade = @cidade, nm_rua = @rua, nm_bairro = @bairro " +
                                     "WHERE cd_endereco = @id_end";

                SqlCommand cmdE = new SqlCommand(sqlEndereco, conn);

                string cepApenasNumeros = umEndereco.getCEP().Replace("-", "").Replace(".", "").Trim();
                cmdE.Parameters.AddWithValue("@cep", Convert.ToInt32(cepApenasNumeros));
                cmdE.Parameters.AddWithValue("@estado", umEndereco.getEstado());
                cmdE.Parameters.AddWithValue("@cidade", umEndereco.getCidade());
                cmdE.Parameters.AddWithValue("@rua", umEndereco.getRua());
                cmdE.Parameters.AddWithValue("@bairro", umEndereco.getBairro());
                cmdE.Parameters.AddWithValue("@id_end", umUsuario.getCd_end());

                cmdE.ExecuteNonQuery();

                
                string sqlUsuario = "UPDATE Usuario SET nm_usuario = @nome, nm_user = @user, " +
                                     "ds_email = @email, qt_telefone = @telefone, ic_admin = @admin " +
                                     "WHERE cd_usuario = @id_user";

                SqlCommand cmdU = new SqlCommand(sqlUsuario, conn);
                cmdU.Parameters.AddWithValue("@nome", umUsuario.getNome());
                cmdU.Parameters.AddWithValue("@user", umUsuario.getUser());
                cmdU.Parameters.AddWithValue("@email", umUsuario.getEmail());
                string telefoneLimpo = umUsuario.getTelefone().ToString().Trim();
                telefoneLimpo = telefoneLimpo.Replace(" ", "").Replace("-", "").Replace("(", "").Replace(")", "");
                cmdU.Parameters.AddWithValue("@telefone", Convert.ToInt64(telefoneLimpo));
                cmdU.Parameters.AddWithValue("@admin", umUsuario.getIc_admin());
                cmdU.Parameters.AddWithValue("@id_user", umUsuario.getCd_usuario());

                cmdU.ExecuteNonQuery();
            }
            catch (Exception ex)
            {
                Erro.setErro(true);
                Erro.setMsg("Erro ao alterar dados: " + ex.Message);
            }
            finally
            {
                Conexao.desconectar();
            }
        }

        // remove lista, usuario e endereço
        public static void excluirUsuario(int cdUsuario, int cdEndereco)
        {
            SqlConnection conn = Conexao.conectar();
            Erro.setErro(false);

            try
            {
                // remove lista
                string sqlLista = "DELETE FROM Lista_Usuario WHERE cd_usuario = @id_user";
                SqlCommand cmdL = new SqlCommand(sqlLista, conn);
                cmdL.Parameters.AddWithValue("@id_user", cdUsuario);
                cmdL.ExecuteNonQuery();

                //remove usuário
                string sqlUsuario = "DELETE FROM Usuario WHERE cd_usuario = @id_user";
                SqlCommand cmdU = new SqlCommand(sqlUsuario, conn);
                cmdU.Parameters.AddWithValue("@id_user", cdUsuario);
                cmdU.ExecuteNonQuery();

                // remove endereço
                string sqlEndereco = "DELETE FROM Endereco WHERE cd_endereco = @id_end";
                SqlCommand cmdE = new SqlCommand(sqlEndereco, conn);
                cmdE.Parameters.AddWithValue("@id_end", cdEndereco);
                cmdE.ExecuteNonQuery();
            }
            catch (Exception ex)
            {
                Erro.setErro(true);
                Erro.setMsg("Erro ao excluir registro: " + ex.Message);
            }
            finally
            {
                Conexao.desconectar();
            }
        }
    }
}


