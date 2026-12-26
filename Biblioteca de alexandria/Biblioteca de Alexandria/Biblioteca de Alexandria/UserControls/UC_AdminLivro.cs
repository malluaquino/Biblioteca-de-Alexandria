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
    public partial class UC_AdminLivro : UserControl
    {
        // Variável global para sabermos qual livro está selecionado ao alterar ou excluir
        private int idLivroSelecionado = 0;
        public UC_AdminLivro()
        {
            InitializeComponent();
        }

        private void UC_AdminLivro_Load(object sender, EventArgs e)
        {
            AtualizarGrid();
            
        }
        private void AtualizarGrid()
        {
            // Busca todos os livros cadastrados na nossa LivroDAL
            dgv_Livros.DataSource = LivroDAL.listarTodos();

            if (Erro.getErro())
            {
                MessageBox.Show(Erro.getMsg(), "Erro ao carregar dados", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            else
            {
               
                if (dgv_Livros.Columns.Contains("cd_livro"))
                    dgv_Livros.Columns["cd_livro"].HeaderText = "Código";
            }
        }

        private void dgv_Livros_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            // Garante que o usuário clicou em uma linha válida (e não nos cabeçalhos)
            if (e.RowIndex >= 0)
            {
                DataGridViewRow linha = dgv_Livros.Rows[e.RowIndex];

                // Captura o ID do livro selecionado e guarda na variável global
                idLivroSelecionado = Convert.ToInt32(linha.Cells["cd_livro"].Value);

                // Preenche as TextBoxes com os valores da linha selecionada
                txtbox_LivroTitulo.Text = linha.Cells["nm_livro"].Value.ToString();
                txtbox_LivroEditora.Text = linha.Cells["nm_editora"].Value.ToString();
                txtbox_LivroAno.Text = linha.Cells["aa_ano"].Value.ToString();
                txtbox_LivroAutor.Text = linha.Cells["nm_autor"].Value.ToString();
                txtbox_LivroEdicao.Text = linha.Cells["qt_edicao"].Value.ToString();
                txtbox_LivroGenero.Text = linha.Cells["nm_genero"].Value.ToString();
            }
        }

        private void btn_salvarLivro_Click(object sender, EventArgs e)
        {
            Livro novoLivro = MontarObjetoLivro();

            // Manda para a BLL validar os dados 
            LivroBLL.validaDados(novoLivro);

            if (Erro.getErro())
            {
                MessageBox.Show(Erro.getMsg(), "Erro de Validação", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            else
            {
                // se deu certo ns bll vai cadastrar na dal
                LivroDAL.cadastrarLivro(novoLivro);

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

        private void btn_alterarLvro_Click(object sender, EventArgs e)
        {
            if (idLivroSelecionado == 0)
            {
                MessageBox.Show("Por favor, selecione um livro na tabela antes de tentar alterar!", "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            Livro livroAlterado = MontarObjetoLivro();
            livroAlterado.setCd_livro(idLivroSelecionado); // define qual cd vai prop update

            
            LivroBLL.validaDados(livroAlterado);

            if (Erro.getErro())
            {
                MessageBox.Show(Erro.getMsg(), "Erro de Validação", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            else
            {
                
                LivroDAL.alterarLivro(livroAlterado);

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

        private void btn_deletarLivro_Click(object sender, EventArgs e)
        {
            if (idLivroSelecionado == 0)
            {
                MessageBox.Show("Selecione um livro na tabela antes de tentar excluir!", "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

         
            DialogResult confirmacao = MessageBox.Show("Tem certeza que deseja excluir permanentemente este livro?", "Confirmar Exclusão", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

            if (confirmacao == DialogResult.Yes)
            {
                // vai limpa a lista usuario primeiro
                LivroDAL.excluirLivro(idLivroSelecionado);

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

        private Livro MontarObjetoLivro()
        {
            Livro L = new Livro();
            L.setTitulo(txtbox_LivroTitulo.Text.Trim());
            L.setEditora(txtbox_LivroEditora.Text.Trim());

            // Tratamento básico para não travar na conversão do ano
            int.TryParse(txtbox_LivroAno.Text, out int anoInt);
            L.setAno(anoInt);

            L.setAutor(txtbox_LivroAutor.Text.Trim());
            L.setEdicao(txtbox_LivroEdicao.Text.Trim()); 
            L.setGenero(txtbox_LivroGenero.Text.Trim());
            return L;
        }

        private void LimparCampos()
        {
            idLivroSelecionado = 0;
            txtbox_LivroTitulo.Clear();
            txtbox_LivroEditora.Clear();
            txtbox_LivroAno.Clear();
            txtbox_LivroAutor.Clear();
            txtbox_LivroEdicao.Clear();
            txtbox_LivroGenero.Clear();
        }

        private void btn_voltarHomeLivro_Click(object sender, EventArgs e)
        {
            Form1 principal = (Form1)this.FindForm();
            if (principal != null)
            {
                principal.carregarControl(new UC_AdminHome());
            }
        }

        private void btn_sairLivro_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void btn_limpar_Click(object sender, EventArgs e)
        {
            LimparCampos();
        }
    }
}
