namespace Biblioteca_de_Alexandria.UserControls
{
    partial class UC_AdminLivro
    {
        /// <summary> 
        /// Variável de designer necessária.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary> 
        /// Limpar os recursos que estão sendo usados.
        /// </summary>
        /// <param name="disposing">true se for necessário descartar os recursos gerenciados; caso contrário, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Código gerado pelo Designer de Componentes

        /// <summary> 
        /// Método necessário para suporte ao Designer - não modifique 
        /// o conteúdo deste método com o editor de código.
        /// </summary>
        private void InitializeComponent()
        {
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle3 = new System.Windows.Forms.DataGridViewCellStyle();
            this.btn_sairLivro = new System.Windows.Forms.Button();
            this.btn_deletarLivro = new System.Windows.Forms.Button();
            this.btn_voltarHomeLivro = new System.Windows.Forms.Button();
            this.txtbox_LivroGenero = new System.Windows.Forms.TextBox();
            this.txt_LivroGenero = new System.Windows.Forms.Label();
            this.txtbox_LivroEdicao = new System.Windows.Forms.TextBox();
            this.txt_LivroEdicao = new System.Windows.Forms.Label();
            this.txtbox_LivroAno = new System.Windows.Forms.TextBox();
            this.txt_LivroAno = new System.Windows.Forms.Label();
            this.txtbox_LivroEditora = new System.Windows.Forms.TextBox();
            this.txt_LivroEditora = new System.Windows.Forms.Label();
            this.txtbox_LivroAutor = new System.Windows.Forms.TextBox();
            this.txt_LivroAutor = new System.Windows.Forms.Label();
            this.txt_LivroTitulo = new System.Windows.Forms.Label();
            this.txt_AdminLivros = new System.Windows.Forms.Label();
            this.txtbox_LivroTitulo = new System.Windows.Forms.TextBox();
            this.dgv_Livros = new System.Windows.Forms.DataGridView();
            this.btn_alterarLvro = new System.Windows.Forms.Button();
            this.btn_salvarLivro = new System.Windows.Forms.Button();
            this.btn_limpar = new System.Windows.Forms.Button();
            ((System.ComponentModel.ISupportInitialize)(this.dgv_Livros)).BeginInit();
            this.SuspendLayout();
            // 
            // btn_sairLivro
            // 
            this.btn_sairLivro.BackColor = System.Drawing.Color.Maroon;
            this.btn_sairLivro.BackgroundImageLayout = System.Windows.Forms.ImageLayout.None;
            this.btn_sairLivro.Font = new System.Drawing.Font("Verdana", 18F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btn_sairLivro.ForeColor = System.Drawing.SystemColors.HighlightText;
            this.btn_sairLivro.Location = new System.Drawing.Point(548, 527);
            this.btn_sairLivro.Name = "btn_sairLivro";
            this.btn_sairLivro.Size = new System.Drawing.Size(167, 57);
            this.btn_sairLivro.TabIndex = 41;
            this.btn_sairLivro.Text = "Sair";
            this.btn_sairLivro.UseVisualStyleBackColor = false;
            this.btn_sairLivro.Click += new System.EventHandler(this.btn_sairLivro_Click);
            // 
            // btn_deletarLivro
            // 
            this.btn_deletarLivro.BackColor = System.Drawing.Color.SaddleBrown;
            this.btn_deletarLivro.BackgroundImageLayout = System.Windows.Forms.ImageLayout.None;
            this.btn_deletarLivro.Font = new System.Drawing.Font("Verdana", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btn_deletarLivro.ForeColor = System.Drawing.SystemColors.HighlightText;
            this.btn_deletarLivro.Location = new System.Drawing.Point(942, 160);
            this.btn_deletarLivro.Name = "btn_deletarLivro";
            this.btn_deletarLivro.Size = new System.Drawing.Size(111, 33);
            this.btn_deletarLivro.TabIndex = 39;
            this.btn_deletarLivro.Text = "Deletar";
            this.btn_deletarLivro.UseVisualStyleBackColor = false;
            this.btn_deletarLivro.Click += new System.EventHandler(this.btn_deletarLivro_Click);
            // 
            // btn_voltarHomeLivro
            // 
            this.btn_voltarHomeLivro.BackColor = System.Drawing.Color.Maroon;
            this.btn_voltarHomeLivro.BackgroundImageLayout = System.Windows.Forms.ImageLayout.None;
            this.btn_voltarHomeLivro.Font = new System.Drawing.Font("Verdana", 18F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btn_voltarHomeLivro.ForeColor = System.Drawing.SystemColors.HighlightText;
            this.btn_voltarHomeLivro.Location = new System.Drawing.Point(283, 527);
            this.btn_voltarHomeLivro.Name = "btn_voltarHomeLivro";
            this.btn_voltarHomeLivro.Size = new System.Drawing.Size(167, 57);
            this.btn_voltarHomeLivro.TabIndex = 38;
            this.btn_voltarHomeLivro.Text = "Voltar";
            this.btn_voltarHomeLivro.UseVisualStyleBackColor = false;
            this.btn_voltarHomeLivro.Click += new System.EventHandler(this.btn_voltarHomeLivro_Click);
            // 
            // txtbox_LivroGenero
            // 
            this.txtbox_LivroGenero.AccessibleRole = System.Windows.Forms.AccessibleRole.None;
            this.txtbox_LivroGenero.BackColor = System.Drawing.SystemColors.ButtonFace;
            this.txtbox_LivroGenero.Font = new System.Drawing.Font("Arial Narrow", 13.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtbox_LivroGenero.Location = new System.Drawing.Point(653, 174);
            this.txtbox_LivroGenero.Name = "txtbox_LivroGenero";
            this.txtbox_LivroGenero.Size = new System.Drawing.Size(234, 34);
            this.txtbox_LivroGenero.TabIndex = 37;
            // 
            // txt_LivroGenero
            // 
            this.txt_LivroGenero.AutoSize = true;
            this.txt_LivroGenero.Font = new System.Drawing.Font("Verdana", 18F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txt_LivroGenero.ForeColor = System.Drawing.Color.MidnightBlue;
            this.txt_LivroGenero.Location = new System.Drawing.Point(509, 174);
            this.txt_LivroGenero.Name = "txt_LivroGenero";
            this.txt_LivroGenero.Size = new System.Drawing.Size(138, 36);
            this.txt_LivroGenero.TabIndex = 36;
            this.txt_LivroGenero.Text = "Gênero:";
            // 
            // txtbox_LivroEdicao
            // 
            this.txtbox_LivroEdicao.AccessibleRole = System.Windows.Forms.AccessibleRole.None;
            this.txtbox_LivroEdicao.BackColor = System.Drawing.SystemColors.ButtonFace;
            this.txtbox_LivroEdicao.Font = new System.Drawing.Font("Arial Narrow", 13.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtbox_LivroEdicao.Location = new System.Drawing.Point(669, 224);
            this.txtbox_LivroEdicao.Name = "txtbox_LivroEdicao";
            this.txtbox_LivroEdicao.Size = new System.Drawing.Size(64, 34);
            this.txtbox_LivroEdicao.TabIndex = 35;
            // 
            // txt_LivroEdicao
            // 
            this.txt_LivroEdicao.AutoSize = true;
            this.txt_LivroEdicao.Font = new System.Drawing.Font("Verdana", 18F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txt_LivroEdicao.ForeColor = System.Drawing.Color.MidnightBlue;
            this.txt_LivroEdicao.Location = new System.Drawing.Point(519, 225);
            this.txt_LivroEdicao.Name = "txt_LivroEdicao";
            this.txt_LivroEdicao.Size = new System.Drawing.Size(128, 36);
            this.txt_LivroEdicao.TabIndex = 34;
            this.txt_LivroEdicao.Text = "Edição:";
            // 
            // txtbox_LivroAno
            // 
            this.txtbox_LivroAno.AccessibleRole = System.Windows.Forms.AccessibleRole.None;
            this.txtbox_LivroAno.BackColor = System.Drawing.SystemColors.ButtonFace;
            this.txtbox_LivroAno.Font = new System.Drawing.Font("Arial Narrow", 13.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtbox_LivroAno.Location = new System.Drawing.Point(162, 234);
            this.txtbox_LivroAno.Name = "txtbox_LivroAno";
            this.txtbox_LivroAno.Size = new System.Drawing.Size(129, 34);
            this.txtbox_LivroAno.TabIndex = 33;
            // 
            // txt_LivroAno
            // 
            this.txt_LivroAno.AutoSize = true;
            this.txt_LivroAno.Font = new System.Drawing.Font("Verdana", 18F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txt_LivroAno.ForeColor = System.Drawing.Color.MidnightBlue;
            this.txt_LivroAno.Location = new System.Drawing.Point(52, 237);
            this.txt_LivroAno.Name = "txt_LivroAno";
            this.txt_LivroAno.Size = new System.Drawing.Size(87, 36);
            this.txt_LivroAno.TabIndex = 32;
            this.txt_LivroAno.Text = "Ano:";
            // 
            // txtbox_LivroEditora
            // 
            this.txtbox_LivroEditora.AccessibleRole = System.Windows.Forms.AccessibleRole.None;
            this.txtbox_LivroEditora.BackColor = System.Drawing.SystemColors.ButtonFace;
            this.txtbox_LivroEditora.Font = new System.Drawing.Font("Arial Narrow", 13.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtbox_LivroEditora.Location = new System.Drawing.Point(162, 180);
            this.txtbox_LivroEditora.Name = "txtbox_LivroEditora";
            this.txtbox_LivroEditora.Size = new System.Drawing.Size(227, 34);
            this.txtbox_LivroEditora.TabIndex = 31;
            // 
            // txt_LivroEditora
            // 
            this.txt_LivroEditora.AutoSize = true;
            this.txt_LivroEditora.Font = new System.Drawing.Font("Verdana", 18F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txt_LivroEditora.ForeColor = System.Drawing.Color.MidnightBlue;
            this.txt_LivroEditora.Location = new System.Drawing.Point(31, 183);
            this.txt_LivroEditora.Name = "txt_LivroEditora";
            this.txt_LivroEditora.Size = new System.Drawing.Size(136, 36);
            this.txt_LivroEditora.TabIndex = 30;
            this.txt_LivroEditora.Text = "Editora:";
            // 
            // txtbox_LivroAutor
            // 
            this.txtbox_LivroAutor.AccessibleRole = System.Windows.Forms.AccessibleRole.None;
            this.txtbox_LivroAutor.BackColor = System.Drawing.SystemColors.ButtonFace;
            this.txtbox_LivroAutor.Font = new System.Drawing.Font("Arial Narrow", 13.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtbox_LivroAutor.Location = new System.Drawing.Point(632, 116);
            this.txtbox_LivroAutor.Name = "txtbox_LivroAutor";
            this.txtbox_LivroAutor.Size = new System.Drawing.Size(282, 34);
            this.txtbox_LivroAutor.TabIndex = 29;
            // 
            // txt_LivroAutor
            // 
            this.txt_LivroAutor.AutoSize = true;
            this.txt_LivroAutor.Font = new System.Drawing.Font("Verdana", 18F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txt_LivroAutor.ForeColor = System.Drawing.Color.MidnightBlue;
            this.txt_LivroAutor.Location = new System.Drawing.Point(525, 119);
            this.txt_LivroAutor.Name = "txt_LivroAutor";
            this.txt_LivroAutor.Size = new System.Drawing.Size(112, 36);
            this.txt_LivroAutor.TabIndex = 28;
            this.txt_LivroAutor.Text = "Autor:";
            // 
            // txt_LivroTitulo
            // 
            this.txt_LivroTitulo.AutoSize = true;
            this.txt_LivroTitulo.Font = new System.Drawing.Font("Verdana", 18F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txt_LivroTitulo.ForeColor = System.Drawing.Color.MidnightBlue;
            this.txt_LivroTitulo.Location = new System.Drawing.Point(31, 125);
            this.txt_LivroTitulo.Name = "txt_LivroTitulo";
            this.txt_LivroTitulo.Size = new System.Drawing.Size(114, 36);
            this.txt_LivroTitulo.TabIndex = 26;
            this.txt_LivroTitulo.Text = "Título:";
            // 
            // txt_AdminLivros
            // 
            this.txt_AdminLivros.AutoSize = true;
            this.txt_AdminLivros.Font = new System.Drawing.Font("Verdana", 36F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txt_AdminLivros.ForeColor = System.Drawing.Color.DarkRed;
            this.txt_AdminLivros.Location = new System.Drawing.Point(68, 16);
            this.txt_AdminLivros.Name = "txt_AdminLivros";
            this.txt_AdminLivros.Size = new System.Drawing.Size(889, 73);
            this.txt_AdminLivros.TabIndex = 25;
            this.txt_AdminLivros.Text = "Painel Administrativo- Livros";
            // 
            // txtbox_LivroTitulo
            // 
            this.txtbox_LivroTitulo.BackColor = System.Drawing.SystemColors.ButtonFace;
            this.txtbox_LivroTitulo.Font = new System.Drawing.Font("Arial Narrow", 13.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtbox_LivroTitulo.Location = new System.Drawing.Point(151, 122);
            this.txtbox_LivroTitulo.Name = "txtbox_LivroTitulo";
            this.txtbox_LivroTitulo.Size = new System.Drawing.Size(280, 34);
            this.txtbox_LivroTitulo.TabIndex = 42;
            // 
            // dgv_Livros
            // 
            this.dgv_Livros.BackgroundColor = System.Drawing.SystemColors.ButtonFace;
            dataGridViewCellStyle3.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle3.BackColor = System.Drawing.Color.Silver;
            dataGridViewCellStyle3.Font = new System.Drawing.Font("Arial Narrow", 10.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle3.ForeColor = System.Drawing.SystemColors.Desktop;
            dataGridViewCellStyle3.SelectionBackColor = System.Drawing.Color.Sienna;
            dataGridViewCellStyle3.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle3.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.dgv_Livros.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle3;
            this.dgv_Livros.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgv_Livros.Location = new System.Drawing.Point(58, 303);
            this.dgv_Livros.Name = "dgv_Livros";
            this.dgv_Livros.ReadOnly = true;
            this.dgv_Livros.RowHeadersWidth = 51;
            this.dgv_Livros.RowTemplate.Height = 24;
            this.dgv_Livros.Size = new System.Drawing.Size(995, 218);
            this.dgv_Livros.TabIndex = 43;
            this.dgv_Livros.CellClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgv_Livros_CellClick);
            // 
            // btn_alterarLvro
            // 
            this.btn_alterarLvro.BackColor = System.Drawing.Color.SaddleBrown;
            this.btn_alterarLvro.BackgroundImageLayout = System.Windows.Forms.ImageLayout.None;
            this.btn_alterarLvro.Font = new System.Drawing.Font("Verdana", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btn_alterarLvro.ForeColor = System.Drawing.SystemColors.HighlightText;
            this.btn_alterarLvro.Location = new System.Drawing.Point(942, 120);
            this.btn_alterarLvro.Name = "btn_alterarLvro";
            this.btn_alterarLvro.Size = new System.Drawing.Size(111, 34);
            this.btn_alterarLvro.TabIndex = 44;
            this.btn_alterarLvro.Text = "Alterar";
            this.btn_alterarLvro.UseVisualStyleBackColor = false;
            this.btn_alterarLvro.Click += new System.EventHandler(this.btn_alterarLvro_Click);
            // 
            // btn_salvarLivro
            // 
            this.btn_salvarLivro.BackColor = System.Drawing.Color.SaddleBrown;
            this.btn_salvarLivro.BackgroundImageLayout = System.Windows.Forms.ImageLayout.None;
            this.btn_salvarLivro.Font = new System.Drawing.Font("Verdana", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btn_salvarLivro.ForeColor = System.Drawing.SystemColors.HighlightText;
            this.btn_salvarLivro.Location = new System.Drawing.Point(942, 199);
            this.btn_salvarLivro.Name = "btn_salvarLivro";
            this.btn_salvarLivro.Size = new System.Drawing.Size(111, 34);
            this.btn_salvarLivro.TabIndex = 45;
            this.btn_salvarLivro.Text = "Salvar";
            this.btn_salvarLivro.UseVisualStyleBackColor = false;
            this.btn_salvarLivro.Click += new System.EventHandler(this.btn_salvarLivro_Click);
            // 
            // btn_limpar
            // 
            this.btn_limpar.BackColor = System.Drawing.Color.SaddleBrown;
            this.btn_limpar.BackgroundImageLayout = System.Windows.Forms.ImageLayout.None;
            this.btn_limpar.Font = new System.Drawing.Font("Verdana", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btn_limpar.ForeColor = System.Drawing.SystemColors.HighlightText;
            this.btn_limpar.Location = new System.Drawing.Point(942, 241);
            this.btn_limpar.Name = "btn_limpar";
            this.btn_limpar.Size = new System.Drawing.Size(111, 34);
            this.btn_limpar.TabIndex = 46;
            this.btn_limpar.Text = "Limpar";
            this.btn_limpar.UseVisualStyleBackColor = false;
            this.btn_limpar.Click += new System.EventHandler(this.btn_limpar_Click);
            // 
            // UC_AdminLivro
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.Linen;
            this.Controls.Add(this.btn_limpar);
            this.Controls.Add(this.btn_alterarLvro);
            this.Controls.Add(this.dgv_Livros);
            this.Controls.Add(this.txtbox_LivroTitulo);
            this.Controls.Add(this.btn_sairLivro);
            this.Controls.Add(this.btn_deletarLivro);
            this.Controls.Add(this.btn_voltarHomeLivro);
            this.Controls.Add(this.txtbox_LivroGenero);
            this.Controls.Add(this.txt_LivroGenero);
            this.Controls.Add(this.txtbox_LivroEdicao);
            this.Controls.Add(this.txt_LivroEdicao);
            this.Controls.Add(this.txtbox_LivroAno);
            this.Controls.Add(this.txt_LivroAno);
            this.Controls.Add(this.txtbox_LivroEditora);
            this.Controls.Add(this.txt_LivroEditora);
            this.Controls.Add(this.txtbox_LivroAutor);
            this.Controls.Add(this.txt_LivroAutor);
            this.Controls.Add(this.txt_LivroTitulo);
            this.Controls.Add(this.txt_AdminLivros);
            this.Controls.Add(this.btn_salvarLivro);
            this.Name = "UC_AdminLivro";
            this.Size = new System.Drawing.Size(1082, 600);
            this.Load += new System.EventHandler(this.UC_AdminLivro_Load);
            ((System.ComponentModel.ISupportInitialize)(this.dgv_Livros)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Button btn_sairLivro;
        private System.Windows.Forms.Button btn_deletarLivro;
        private System.Windows.Forms.Button btn_voltarHomeLivro;
        private System.Windows.Forms.TextBox txtbox_LivroGenero;
        private System.Windows.Forms.Label txt_LivroGenero;
        private System.Windows.Forms.TextBox txtbox_LivroEdicao;
        private System.Windows.Forms.Label txt_LivroEdicao;
        private System.Windows.Forms.TextBox txtbox_LivroAno;
        private System.Windows.Forms.Label txt_LivroAno;
        private System.Windows.Forms.TextBox txtbox_LivroEditora;
        private System.Windows.Forms.Label txt_LivroEditora;
        private System.Windows.Forms.TextBox txtbox_LivroAutor;
        private System.Windows.Forms.Label txt_LivroAutor;
        private System.Windows.Forms.Label txt_LivroTitulo;
        private System.Windows.Forms.Label txt_AdminLivros;
        private System.Windows.Forms.TextBox txtbox_LivroTitulo;
        private System.Windows.Forms.DataGridView dgv_Livros;
        private System.Windows.Forms.Button btn_alterarLvro;
        private System.Windows.Forms.Button btn_salvarLivro;
        private System.Windows.Forms.Button btn_limpar;
    }
}
