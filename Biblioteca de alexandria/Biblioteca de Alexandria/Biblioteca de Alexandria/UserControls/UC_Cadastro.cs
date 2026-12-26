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
    public partial class UC_Cadastro : UserControl
    {
        public UC_Cadastro()
        {
            InitializeComponent();
        }

        private void txtbox_CadastroCEP_Leave(object sender, EventArgs e)
        {
            // Limpa pontos e traços do CEP
            string cepLimpo = Regex.Replace(txtbox_CadastroCEP.Text, "[^0-9]", "");
            if (cepLimpo.Length != 8)
            {
                MessageBox.Show("Por favor, digite um CEP válido com 8 dígitos.", "Validação", MessageBoxButtons.OK, MessageBoxIcon.Warning);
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

                    txtbox_CadastroRua.Text = logradouro;
                    txtbox_CadastroBairro.Text = bairro;
                    txtbox_CadastroCidade.Text = localidade;
                    txtbox_CadastroEstado.Text = uf;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Erro ao buscar o CEP na internet: " + ex.Message, "Erro de Conexão", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btn_voltarLogin_Click(object sender, EventArgs e)
        {
            Form1 principal = (Form1)this.FindForm();
            if (principal != null)
            {
                principal.carregarControl(new UC_Login());
            }
        }

        private void btn_salvarCadastro_Click_1(object sender, EventArgs e)
        {
            // cria os objetos que vão carregar os dados digitados
            Usuario novoUsuario = new Usuario();
            Endereco novoEndereco = new Endereco();

            novoUsuario.setNome(txtbox_CadastroNome.Text);
            novoUsuario.setEmail(txtbox_CadastroEmail.Text);
            novoUsuario.setTelefone(txtbox_CadastroTelefone.Text);
            novoUsuario.setSenha(txtbox_CadastroSenha.Text);
            novoUsuario.setUser(txtbox_CadastroUser.Text); 

            novoEndereco.setCEP(txtbox_CadastroCEP.Text);
            novoEndereco.setRua(txtbox_CadastroRua.Text);
            novoEndereco.setBairro(txtbox_CadastroBairro.Text);
            novoEndereco.setCidade(txtbox_CadastroCidade.Text);
            novoEndereco.setEstado(txtbox_CadastroEstado.Text);

            // chama a BLL para validar (REGEX, campos vazios, hash da senha)
            UsuarioBLL.validaDados(novoUsuario, novoEndereco);

            //se der ruim vem pra ca
            if (Erro.getErro())
            {
                MessageBox.Show(Erro.getMsg(), "Validação", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            UsuarioDAL.cadastrarUsuario(novoUsuario, novoEndereco);

            if (Erro.getErro())
            {
                MessageBox.Show(Erro.getMsg(), "Erro no Banco", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            else
            {
                MessageBox.Show("Sua conta foi criada com sucesso! Bem-vindo(a)!", "Sucesso", MessageBoxButtons.OK, MessageBoxIcon.Information);

                // Procura o Form1 principal que segura todas as telas
                Form1 principal = (Form1)this.FindForm();

                if (principal != null)
                {
                    // Verifica se o usuário que acabou de ser cadastrado é ADMIN
                    if (novoUsuario.getIc_admin() == true)
                    {
                        // Se for admin, manda para a Home do Admin
                        UC_AdminHome telaAdmin = new UC_AdminHome();
                        principal.carregarControl(telaAdmin);
                    }
                    else
                    {
                        // Se for usuário comum, manda para a lista normal
                        UC_UsuarioLista telaPrincipal = new UC_UsuarioLista(novoUsuario);
                        principal.carregarControl(telaPrincipal);
                    }
                }
            }
        }
    }
}
