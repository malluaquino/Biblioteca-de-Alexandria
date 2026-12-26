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
    public partial class UC_UsuarioLista : UserControl
    {
        // variável global na tela para guardar o usuario que logou
        private Usuario usuarioSessao;

        // DataTable global para guardar os livros carregados 
        private DataTable dtLivros;
        public UC_UsuarioLista(Usuario usuario)
        {
            InitializeComponent();
            this.usuarioSessao = usuario; // Guarda o usuário na variável global da tela

        }

        private void UC_UsuarioLista_Load(object sender, EventArgs e)
        {
            PreencherComboBoxLivros();
        }

        private void PreencherComboBoxLivros()
        {
            // busca todos os livros usando a LivroDAL
            dtLivros = LivroDAL.listarTodos();

            if (!Erro.getErro())
            {
                // amarra o DataTable ao ComboBox
                combobox_ListaTitulos.DataSource = dtLivros;
                combobox_ListaTitulos.DisplayMember = "nm_livro";  // O que o usuário vê (Título)
                combobox_ListaTitulos.ValueMember = "cd_livro";    // cd escondido

                // começa sem nada
                combobox_ListaTitulos.SelectedIndex = -1;
                LimparLabels();
            }
            else
            {
                MessageBox.Show(Erro.getMsg(), "Erro ao carregar livros", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void combobox_ListaTitulos_SelectedIndexChanged(object sender, EventArgs e)
        {
            // se não houver nada selecionado ou o DataTable estiver nulo, sai
            if (combobox_ListaTitulos.SelectedIndex == -1 || dtLivros == null)
            {
                LimparLabels();
                return;
            }

            try
            {
                // pega a linha selecionada atualmente no ComboBox
                DataRowView linhaSelecionada = (DataRowView)combobox_ListaTitulos.SelectedItem;

                txtbox_ListaEditora.Text = linhaSelecionada["nm_editora"].ToString();
                txtbox_ListaAno.Text =  linhaSelecionada["aa_ano"].ToString();
                txtbox_ListaAutor.Text = linhaSelecionada["nm_autor"].ToString();
                txtbox_ListaEdicao.Text = linhaSelecionada["qt_edicao"].ToString();
                txtbox_ListaGenero.Text = linhaSelecionada["nm_genero"].ToString();
            }
            catch (Exception)
            {
                
            }
        }

        private void LimparLabels()
        {
            txtbox_ListaEditora.Text = " ---";
            txtbox_ListaAno.Text = " ---";
            txtbox_ListaAutor.Text = "---";
            txtbox_ListaEdicao.Text = " ---";
            txtbox_ListaGenero.Text = "---";
        }

        private void btn_salvarLista_Click(object sender, EventArgs e)
        {
            // se ta vazio
            if (combobox_ListaTitulos.SelectedIndex == -1)
            {
                MessageBox.Show("Por favor, selecione um título no menu antes de salvar!", "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            int idLivro = Convert.ToInt32(combobox_ListaTitulos.SelectedValue);
            int idUsuario = usuarioSessao.getCd_usuario();

            // se já existe (duplicação de livro)
            if (ListaDesejoDAL.existeNaLista(idUsuario, idLivro))
            {
                MessageBox.Show("Este livro já está na sua Lista de Desejos!", "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            // se passou pelas validações, preenche o objeto e salva
            ListaDesejo novaLista = new ListaDesejo();
            novaLista.setCdUsuario(idUsuario);
            novaLista.setCdLivro(idLivro);

            ListaDesejoDAL.salvarDesejo(novaLista);

            if (Erro.getErro())
            {
                MessageBox.Show(Erro.getMsg(), "Erro ao salvar", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            else
            {
                MessageBox.Show("Livro adicionado com sucesso à sua Lista de Desejos!", "Sucesso", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }

        private void btn_ExcluirLista_Click(object sender, EventArgs e)
        {
            if (combobox_ListaTitulos.SelectedIndex == -1)
            {
                MessageBox.Show("Selecione um título para poder removê-lo da sua lista.", "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            int idLivro = Convert.ToInt32(combobox_ListaTitulos.SelectedValue);
            int idUsuario = usuarioSessao.getCd_usuario();

            //se não tem livro não tem oque excluir
            if (!ListaDesejoDAL.existeNaLista(idUsuario, idLivro))
            {
                MessageBox.Show("Este livro não está na sua lista de desejos para poder ser excluído!", "Erro de Validação", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            ListaDesejoDAL.excluirDesejo(idUsuario, idLivro);

            if (Erro.getErro())
            {
                MessageBox.Show(Erro.getMsg(), "Erro ao excluir", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            else
            {
                MessageBox.Show("Livro removido da lista com sucesso!", "Sucesso", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }

        private void btn_ConsultarListaLista_Click(object sender, EventArgs e)
        {
            DataTable dtMinhaLista = ListaDesejoDAL.obterListaPorUtilizador(usuarioSessao.getCd_usuario());

            if (Erro.getErro())
            {
                MessageBox.Show(Erro.getMsg(), "Erro ao buscar lista", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            if (dtMinhaLista.Rows.Count == 0)
            {
                MessageBox.Show("Sua lista de desejos está vazia no momento!", "Lista de Desejos", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            // Usa StringBuilder para montar a lista em formato de texto
            StringBuilder sb = new StringBuilder();
            sb.AppendLine($"--- LISTA DE DESEJOS DE {usuarioSessao.getNome().ToUpper()} ---");
            sb.AppendLine();

            foreach (DataRow linha in dtMinhaLista.Rows)
            { 
                sb.AppendLine($"“{linha["nm_livro"].ToString().ToUpper()} por {linha["nm_autor"].ToString().ToUpper()}”");
            }

            MessageBox.Show(sb.ToString(), "Minha Lista de Desejos", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void btn_voltarLoginLista_Click(object sender, EventArgs e)
        {
            Form1 principal = (Form1)this.FindForm();
            if (principal != null)
            {
                principal.carregarControl(new UC_Login());
            }
        }

        private void btn_sairLista_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }
    }
}
