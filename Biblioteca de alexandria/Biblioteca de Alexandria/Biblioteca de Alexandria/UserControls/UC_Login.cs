using Biblioteca_de_Alexandria.BLL;
using Biblioteca_de_Alexandria.DAL;
using Biblioteca_de_Alexandria.Models;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Biblioteca_de_Alexandria.UserControls
{
    public partial class UC_Login : UserControl
    {
        public UC_Login()
        {
            InitializeComponent();
        }

        private void btn_EntrarEntrar_Click(object sender, EventArgs e)
        {
            string username = txtbox_LoginUser.Text.Trim();
            string senhaDigitada = txtbox_LoginSenha.Text;

            if (string.IsNullOrWhiteSpace(username) || string.IsNullOrWhiteSpace(senhaDigitada))
            {
                MessageBox.Show("Por favor, preencha o usuário e a senha!", "Campos Obrigatórios", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            string senhaCriptografada = Criptografia.GerarHash(senhaDigitada);
            Usuario usuarioLogado = UsuarioDAL.consultarLogin(username, senhaCriptografada);

            if (Erro.getErro())
            {
                MessageBox.Show(Erro.getMsg(), "Erro de Autenticação", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            if (usuarioLogado != null)
            {
                Form1 principal = (Form1)this.FindForm();

                if (principal != null)
                {
                    
                    // Se o nm_user começar com "admin_", vai para a AdminHome
                    if (usuarioLogado.getUser().StartsWith("admin_", StringComparison.OrdinalIgnoreCase))
                    {
                        MessageBox.Show($"Bem-vindo ao painel de controle, {usuarioLogado.getNome()}!", "Acesso Administrativo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        principal.carregarControl(new UC_AdminHome());
                    }
                    else
                    {
                        // se não ele vai para a listagem comum de usuários
                        MessageBox.Show($"Olá, {usuarioLogado.getNome()}! Bem-vindo de volta.", "Login Efetuado", MessageBoxButtons.OK, MessageBoxIcon.Information);

                        principal.carregarControl(new UC_UsuarioLista(usuarioLogado));
                    }
                }
            }
        }

        

        private void btn_LoginIrCadastro_Click(object sender, EventArgs e)
        {
            Form1 principal = (Form1)this.FindForm();
            if (principal != null)
            {
                principal.carregarControl(new UC_Cadastro());
            }
        }

      
    }
}
