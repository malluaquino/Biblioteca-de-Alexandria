using Biblioteca_de_Alexandria.BLL;
using Biblioteca_de_Alexandria.DAL;
using Biblioteca_de_Alexandria.Models; 
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Net;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Biblioteca_de_Alexandria.UserControls
{
    public partial class UC_AdminUsuario : UserControl
    {
        //controlar quem ta sendo selecionado no grid
        private int idUsuarioSelecionado = 0;
        private int idEnderecoSelecionado = 0;
        public UC_AdminUsuario()
        {
            InitializeComponent();
        }

        private void UC_AdminUsuario_Load(object sender, EventArgs e)
        {
            AtualizarGrid();
        }

        private void AtualizarGrid()
        {
            dgv_Usuario.DataSource = null;
            
            dgv_Usuario.DataSource = UsuarioDAL.listarTodos();

            if (Erro.getErro())
            {
                MessageBox.Show(Erro.getMsg(), "Erro ao carregar dados", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void dgv_Usuario_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                DataGridViewRow linha = dgv_Usuario.Rows[e.RowIndex];

                //guarda os cds pra alterar e excluir
                idUsuarioSelecionado = Convert.ToInt32(linha.Cells["cd_usuario"].Value);
                idEnderecoSelecionado = Convert.ToInt32(linha.Cells["cd_endereco"].Value);

                txtbox_AdminNome.Text = linha.Cells["nm_usuario"].Value.ToString();
                txtbox_AdminUser.Text = linha.Cells["nm_user"].Value.ToString();
                txtbox_AdminEmail.Text = linha.Cells["ds_email"].Value.ToString();
                txtbox_AdminSenha.Text = linha.Cells["ds_senha"].Value.ToString();
                txtbox_AdminTelefone.Text = linha.Cells["qt_telefone"].Value.ToString();
                
                txtbox_AdminCEP.Text = linha.Cells["qt_cep"].Value.ToString();
                txtbox_AdminRua.Text = linha.Cells["nm_rua"].Value.ToString();
                txtbox_AdminBairro.Text = linha.Cells["nm_bairro"].Value.ToString();
                txtbox_AdminCidade.Text = linha.Cells["nm_cidade"].Value.ToString();
                txtbox_AdminEstado.Text = linha.Cells["sg_estado"].Value.ToString();
            }
        }

        private void txtbox_AdminCEP_Leave(object sender, EventArgs e)
        {
            string cepLimpo = Regex.Replace(txtbox_AdminCEP.Text, "[^0-9]", "");

            
            if (cepLimpo.Length != 8)
            {
                MessageBox.Show("Por favor, digite un CEP válido com 8 dígitos.", "Validação", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            try
            {
                ServicePointManager.SecurityProtocol = SecurityProtocolType.Tls12;

                string url = $"https://viacep.com.br/ws/{cepLimpo}/json/";
                HttpWebRequest request = (HttpWebRequest)WebRequest.Create(url);
                request.Method = "GET";

                using (HttpWebResponse response = (HttpWebResponse)request.GetResponse())
                using (Stream stream = response.GetResponseStream())
                using (StreamReader reader = new StreamReader(stream))
                {
                    string jsonResult = reader.ReadToEnd();

                    if (jsonResult.Contains("\"erro\": true"))
                    {
                        MessageBox.Show("CEP não encontrado na base de dados do ViaCEP!", "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        return;
                    }

                    string logradouro = Regex.Match(jsonResult, "\"logradouro\": \"(.*?)\"").Groups[1].Value;
                    string bairro = Regex.Match(jsonResult, "\"bairro\": \"(.*?)\"").Groups[1].Value;
                    string localidade = Regex.Match(jsonResult, "\"localidade\": \"(.*?)\"").Groups[1].Value;
                    string uf = Regex.Match(jsonResult, "\"uf\": \"(.*?)\"").Groups[1].Value;

                    txtbox_AdminRua.Text = logradouro;
                    txtbox_AdminBairro.Text = bairro;
                    txtbox_AdminCidade.Text = localidade;
                    txtbox_AdminEstado.Text = uf;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Erro ao buscar o CEP na internet: " + ex.Message, "Erro de Conexão", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }

        }
        

        private void btn_salvarUsuario_Click(object sender, EventArgs e)
        {
            Usuario novoUsuario = new Usuario();
            Endereco novoEndereco = new Endereco();
            MontarObjetos(novoUsuario, novoEndereco);

            UsuarioBLL.validaDados(novoUsuario, novoEndereco);

            if (Erro.getErro())
            {
                MessageBox.Show(Erro.getMsg(), "Erro de Validação", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            else
            {
                
                UsuarioDAL.cadastrarUsuario(novoUsuario, novoEndereco);

                if (Erro.getErro())
                {
                    MessageBox.Show(Erro.getMsg(), "Erro no Banco", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
                else
                {
                    MessageBox.Show("Dados salvos com sucesso!", "Sucesso", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    LimparCampos();
                    AtualizarGrid();
                }
            }
        }

        private void MontarObjetos(Usuario U, Endereco E)
        {
            U.setNome(txtbox_AdminNome.Text.Trim());
            U.setUser(txtbox_AdminUser.Text.Trim());
            U.setEmail(txtbox_AdminEmail.Text.Trim());
            U.setSenha(txtbox_AdminSenha.Text);

            // remove espaços e traços antes de guardar o telefone
            string fone = txtbox_AdminTelefone.Text.Replace("-", "").Replace(" ", "").Trim();
            U.setTelefone(fone);
            if (U.getUser().StartsWith("admin_", StringComparison.OrdinalIgnoreCase))
            {
                U.setIc_admin(true);
            }
            else
            {
                U.setIc_admin(false);
            }

            E.setCEP(txtbox_AdminCEP.Text);
            E.setRua(txtbox_AdminRua.Text.Trim());
            E.setBairro(txtbox_AdminBairro.Text.Trim());
            E.setCidade(txtbox_AdminCidade.Text.Trim());
            E.setEstado(txtbox_AdminEstado.Text.Trim());
        }

        private void LimparCampos()
        {
            idUsuarioSelecionado = 0;
            idEnderecoSelecionado = 0;
            txtbox_AdminNome.Clear();
            txtbox_AdminUser.Clear();
            txtbox_AdminEmail.Clear();
            txtbox_AdminSenha.Clear();
            txtbox_AdminTelefone.Clear();
            txtbox_AdminCEP.Clear();
            txtbox_AdminRua.Clear();
            txtbox_AdminBairro.Clear();
            txtbox_AdminCidade.Clear();
            txtbox_AdminEstado.Clear();
        }

        private void btn_alterarUsuario_Click(object sender, EventArgs e)
        {
            if (idUsuarioSelecionado == 0 || idEnderecoSelecionado == 0)
            {
                MessageBox.Show("Por favor, selecione um usuário na tabela para alterar!", "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            Usuario usuarioAlterado = new Usuario();
            Endereco enderecoAlterado = new Endereco();

            MontarObjetos(usuarioAlterado, enderecoAlterado);
            usuarioAlterado.setCd_usuario(idUsuarioSelecionado);
            usuarioAlterado.setCd_end(idEnderecoSelecionado);//passa a cd endereço

            UsuarioBLL.validaDados(usuarioAlterado, enderecoAlterado);

            if (Erro.getErro())
            {
                MessageBox.Show(Erro.getMsg(), "Erro de Validação", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            else
            {
                
                UsuarioDAL.alterarUsuario(usuarioAlterado, enderecoAlterado);

                if (Erro.getErro())
                {
                    MessageBox.Show(Erro.getMsg(), "Erro ao Alterar", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
                else
                {
                    MessageBox.Show("Dados alterados com sucesso!", "Sucesso", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    LimparCampos();
                    AtualizarGrid();
                }
            }
        }

        private void btn_deletarUsuario_Click(object sender, EventArgs e)
        {
            if (idUsuarioSelecionado == 0 || idEnderecoSelecionado == 0)
            {
                MessageBox.Show("Selecione um usuário na tabela antes de tentar excluir!", "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            DialogResult confirmacao = MessageBox.Show("Tem certeza que deseja excluir permanentemente este usuário e seu endereço?", "Confirmar Exclusão", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

            if (confirmacao == DialogResult.Yes)
            {
                
                UsuarioDAL.excluirUsuario(idUsuarioSelecionado, idEnderecoSelecionado);

                if (Erro.getErro())
                {
                    MessageBox.Show(Erro.getMsg(), "Erro ao Excluir", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
                else
                {
                    MessageBox.Show("Dados excluídos com sucesso!", "Sucesso", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    LimparCampos();
                    AtualizarGrid();
                }
            }
        }

        private void btn_voltarHomeUsuario_Click(object sender, EventArgs e)
        {
            Form1 principal = (Form1)this.FindForm();
            if (principal != null)
            {
                principal.carregarControl(new UC_AdminHome());
            }
        }

        private void btn_sairUsuario_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void btn_limpar_Click(object sender, EventArgs e)
        {
            LimparCampos();
        }
    }
}
    
