namespace Biblioteca_de_Alexandria.UserControls
{
    partial class UC_UsuarioLista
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
            this.txt_Lista = new System.Windows.Forms.Label();
            this.txt_ListaTitulo = new System.Windows.Forms.Label();
            this.combobox_ListaTitulos = new System.Windows.Forms.ComboBox();
            this.txt_ListaAutor = new System.Windows.Forms.Label();
            this.txtbox_ListaAutor = new System.Windows.Forms.TextBox();
            this.txt_ListaEditora = new System.Windows.Forms.Label();
            this.txtbox_ListaEditora = new System.Windows.Forms.TextBox();
            this.txt_ListaAno = new System.Windows.Forms.Label();
            this.txtbox_ListaAno = new System.Windows.Forms.TextBox();
            this.txt_ListaEdicao = new System.Windows.Forms.Label();
            this.txtbox_ListaEdicao = new System.Windows.Forms.TextBox();
            this.txt_ListaGenero = new System.Windows.Forms.Label();
            this.txtbox_ListaGenero = new System.Windows.Forms.TextBox();
            this.btn_voltarLoginLista = new System.Windows.Forms.Button();
            this.btn_salvarLista = new System.Windows.Forms.Button();
            this.btn_ConsultarListaLista = new System.Windows.Forms.Button();
            this.btn_sairLista = new System.Windows.Forms.Button();
            this.btn_ExcluirLista = new System.Windows.Forms.Button();
            this.SuspendLayout();
            // 
            // txt_Lista
            // 
            this.txt_Lista.AutoSize = true;
            this.txt_Lista.Font = new System.Drawing.Font("Verdana", 48F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txt_Lista.ForeColor = System.Drawing.Color.DarkRed;
            this.txt_Lista.Location = new System.Drawing.Point(162, 11);
            this.txt_Lista.Name = "txt_Lista";
            this.txt_Lista.Size = new System.Drawing.Size(662, 97);
            this.txt_Lista.TabIndex = 6;
            this.txt_Lista.Text = "Lista de Leitura";
            // 
            // txt_ListaTitulo
            // 
            this.txt_ListaTitulo.AutoSize = true;
            this.txt_ListaTitulo.Font = new System.Drawing.Font("Verdana", 18F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txt_ListaTitulo.ForeColor = System.Drawing.Color.MidnightBlue;
            this.txt_ListaTitulo.Location = new System.Drawing.Point(44, 144);
            this.txt_ListaTitulo.Name = "txt_ListaTitulo";
            this.txt_ListaTitulo.Size = new System.Drawing.Size(114, 36);
            this.txt_ListaTitulo.TabIndex = 9;
            this.txt_ListaTitulo.Text = "Título:";
            // 
            // combobox_ListaTitulos
            // 
            this.combobox_ListaTitulos.BackColor = System.Drawing.SystemColors.ButtonFace;
            this.combobox_ListaTitulos.Font = new System.Drawing.Font("Arial Narrow", 19.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.combobox_ListaTitulos.FormattingEnabled = true;
            this.combobox_ListaTitulos.Location = new System.Drawing.Point(179, 138);
            this.combobox_ListaTitulos.Name = "combobox_ListaTitulos";
            this.combobox_ListaTitulos.Size = new System.Drawing.Size(563, 48);
            this.combobox_ListaTitulos.TabIndex = 10;
            this.combobox_ListaTitulos.SelectedIndexChanged += new System.EventHandler(this.combobox_ListaTitulos_SelectedIndexChanged);
            // 
            // txt_ListaAutor
            // 
            this.txt_ListaAutor.AutoSize = true;
            this.txt_ListaAutor.Font = new System.Drawing.Font("Verdana", 18F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txt_ListaAutor.ForeColor = System.Drawing.Color.MidnightBlue;
            this.txt_ListaAutor.Location = new System.Drawing.Point(44, 224);
            this.txt_ListaAutor.Name = "txt_ListaAutor";
            this.txt_ListaAutor.Size = new System.Drawing.Size(112, 36);
            this.txt_ListaAutor.TabIndex = 11;
            this.txt_ListaAutor.Text = "Autor:";
            // 
            // txtbox_ListaAutor
            // 
            this.txtbox_ListaAutor.AccessibleRole = System.Windows.Forms.AccessibleRole.None;
            this.txtbox_ListaAutor.BackColor = System.Drawing.SystemColors.ButtonFace;
            this.txtbox_ListaAutor.Font = new System.Drawing.Font("Arial Narrow", 19.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtbox_ListaAutor.Location = new System.Drawing.Point(179, 218);
            this.txtbox_ListaAutor.Name = "txtbox_ListaAutor";
            this.txtbox_ListaAutor.ReadOnly = true;
            this.txtbox_ListaAutor.Size = new System.Drawing.Size(493, 45);
            this.txtbox_ListaAutor.TabIndex = 12;
            // 
            // txt_ListaEditora
            // 
            this.txt_ListaEditora.AutoSize = true;
            this.txt_ListaEditora.Font = new System.Drawing.Font("Verdana", 18F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txt_ListaEditora.ForeColor = System.Drawing.Color.MidnightBlue;
            this.txt_ListaEditora.Location = new System.Drawing.Point(44, 315);
            this.txt_ListaEditora.Name = "txt_ListaEditora";
            this.txt_ListaEditora.Size = new System.Drawing.Size(136, 36);
            this.txt_ListaEditora.TabIndex = 13;
            this.txt_ListaEditora.Text = "Editora:";
            // 
            // txtbox_ListaEditora
            // 
            this.txtbox_ListaEditora.AccessibleRole = System.Windows.Forms.AccessibleRole.None;
            this.txtbox_ListaEditora.BackColor = System.Drawing.SystemColors.ButtonFace;
            this.txtbox_ListaEditora.Font = new System.Drawing.Font("Arial Narrow", 19.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtbox_ListaEditora.Location = new System.Drawing.Point(197, 309);
            this.txtbox_ListaEditora.Name = "txtbox_ListaEditora";
            this.txtbox_ListaEditora.ReadOnly = true;
            this.txtbox_ListaEditora.Size = new System.Drawing.Size(227, 45);
            this.txtbox_ListaEditora.TabIndex = 14;
            // 
            // txt_ListaAno
            // 
            this.txt_ListaAno.AutoSize = true;
            this.txt_ListaAno.Font = new System.Drawing.Font("Verdana", 18F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txt_ListaAno.ForeColor = System.Drawing.Color.MidnightBlue;
            this.txt_ListaAno.Location = new System.Drawing.Point(44, 398);
            this.txt_ListaAno.Name = "txt_ListaAno";
            this.txt_ListaAno.Size = new System.Drawing.Size(87, 36);
            this.txt_ListaAno.TabIndex = 15;
            this.txt_ListaAno.Text = "Ano:";
            // 
            // txtbox_ListaAno
            // 
            this.txtbox_ListaAno.AccessibleRole = System.Windows.Forms.AccessibleRole.None;
            this.txtbox_ListaAno.BackColor = System.Drawing.SystemColors.ButtonFace;
            this.txtbox_ListaAno.Font = new System.Drawing.Font("Arial Narrow", 19.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtbox_ListaAno.Location = new System.Drawing.Point(151, 392);
            this.txtbox_ListaAno.Name = "txtbox_ListaAno";
            this.txtbox_ListaAno.ReadOnly = true;
            this.txtbox_ListaAno.Size = new System.Drawing.Size(129, 45);
            this.txtbox_ListaAno.TabIndex = 16;
            // 
            // txt_ListaEdicao
            // 
            this.txt_ListaEdicao.AutoSize = true;
            this.txt_ListaEdicao.Font = new System.Drawing.Font("Verdana", 18F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txt_ListaEdicao.ForeColor = System.Drawing.Color.MidnightBlue;
            this.txt_ListaEdicao.Location = new System.Drawing.Point(548, 315);
            this.txt_ListaEdicao.Name = "txt_ListaEdicao";
            this.txt_ListaEdicao.Size = new System.Drawing.Size(128, 36);
            this.txt_ListaEdicao.TabIndex = 17;
            this.txt_ListaEdicao.Text = "Edição:";
            // 
            // txtbox_ListaEdicao
            // 
            this.txtbox_ListaEdicao.AccessibleRole = System.Windows.Forms.AccessibleRole.None;
            this.txtbox_ListaEdicao.BackColor = System.Drawing.SystemColors.ButtonFace;
            this.txtbox_ListaEdicao.Font = new System.Drawing.Font("Arial Narrow", 19.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtbox_ListaEdicao.Location = new System.Drawing.Point(701, 307);
            this.txtbox_ListaEdicao.Name = "txtbox_ListaEdicao";
            this.txtbox_ListaEdicao.ReadOnly = true;
            this.txtbox_ListaEdicao.Size = new System.Drawing.Size(64, 45);
            this.txtbox_ListaEdicao.TabIndex = 18;
            // 
            // txt_ListaGenero
            // 
            this.txt_ListaGenero.AutoSize = true;
            this.txt_ListaGenero.Font = new System.Drawing.Font("Verdana", 18F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txt_ListaGenero.ForeColor = System.Drawing.Color.MidnightBlue;
            this.txt_ListaGenero.Location = new System.Drawing.Point(538, 398);
            this.txt_ListaGenero.Name = "txt_ListaGenero";
            this.txt_ListaGenero.Size = new System.Drawing.Size(138, 36);
            this.txt_ListaGenero.TabIndex = 19;
            this.txt_ListaGenero.Text = "Gênero:";
            // 
            // txtbox_ListaGenero
            // 
            this.txtbox_ListaGenero.AccessibleRole = System.Windows.Forms.AccessibleRole.None;
            this.txtbox_ListaGenero.BackColor = System.Drawing.SystemColors.ButtonFace;
            this.txtbox_ListaGenero.Font = new System.Drawing.Font("Arial Narrow", 19.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtbox_ListaGenero.Location = new System.Drawing.Point(691, 392);
            this.txtbox_ListaGenero.Name = "txtbox_ListaGenero";
            this.txtbox_ListaGenero.ReadOnly = true;
            this.txtbox_ListaGenero.Size = new System.Drawing.Size(234, 45);
            this.txtbox_ListaGenero.TabIndex = 20;
            // 
            // btn_voltarLoginLista
            // 
            this.btn_voltarLoginLista.BackColor = System.Drawing.Color.Maroon;
            this.btn_voltarLoginLista.BackgroundImageLayout = System.Windows.Forms.ImageLayout.None;
            this.btn_voltarLoginLista.Font = new System.Drawing.Font("Verdana", 18F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btn_voltarLoginLista.ForeColor = System.Drawing.SystemColors.HighlightText;
            this.btn_voltarLoginLista.Location = new System.Drawing.Point(35, 523);
            this.btn_voltarLoginLista.Name = "btn_voltarLoginLista";
            this.btn_voltarLoginLista.Size = new System.Drawing.Size(167, 57);
            this.btn_voltarLoginLista.TabIndex = 21;
            this.btn_voltarLoginLista.Text = "Voltar";
            this.btn_voltarLoginLista.UseVisualStyleBackColor = false;
            this.btn_voltarLoginLista.Click += new System.EventHandler(this.btn_voltarLoginLista_Click);
            // 
            // btn_salvarLista
            // 
            this.btn_salvarLista.BackColor = System.Drawing.Color.SaddleBrown;
            this.btn_salvarLista.BackgroundImageLayout = System.Windows.Forms.ImageLayout.None;
            this.btn_salvarLista.Font = new System.Drawing.Font("Verdana", 18F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btn_salvarLista.ForeColor = System.Drawing.SystemColors.HighlightText;
            this.btn_salvarLista.Location = new System.Drawing.Point(885, 138);
            this.btn_salvarLista.Name = "btn_salvarLista";
            this.btn_salvarLista.Size = new System.Drawing.Size(167, 57);
            this.btn_salvarLista.TabIndex = 22;
            this.btn_salvarLista.Text = "Salvar";
            this.btn_salvarLista.UseVisualStyleBackColor = false;
            this.btn_salvarLista.Click += new System.EventHandler(this.btn_salvarLista_Click);
            // 
            // btn_ConsultarListaLista
            // 
            this.btn_ConsultarListaLista.BackColor = System.Drawing.Color.Maroon;
            this.btn_ConsultarListaLista.BackgroundImageLayout = System.Windows.Forms.ImageLayout.None;
            this.btn_ConsultarListaLista.Font = new System.Drawing.Font("Verdana", 18F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btn_ConsultarListaLista.ForeColor = System.Drawing.SystemColors.HighlightText;
            this.btn_ConsultarListaLista.Location = new System.Drawing.Point(417, 523);
            this.btn_ConsultarListaLista.Name = "btn_ConsultarListaLista";
            this.btn_ConsultarListaLista.Size = new System.Drawing.Size(204, 57);
            this.btn_ConsultarListaLista.TabIndex = 23;
            this.btn_ConsultarListaLista.Text = "Exibir Lista";
            this.btn_ConsultarListaLista.UseVisualStyleBackColor = false;
            this.btn_ConsultarListaLista.Click += new System.EventHandler(this.btn_ConsultarListaLista_Click);
            // 
            // btn_sairLista
            // 
            this.btn_sairLista.BackColor = System.Drawing.Color.Maroon;
            this.btn_sairLista.BackgroundImageLayout = System.Windows.Forms.ImageLayout.None;
            this.btn_sairLista.Font = new System.Drawing.Font("Verdana", 18F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btn_sairLista.ForeColor = System.Drawing.SystemColors.HighlightText;
            this.btn_sairLista.Location = new System.Drawing.Point(835, 523);
            this.btn_sairLista.Name = "btn_sairLista";
            this.btn_sairLista.Size = new System.Drawing.Size(167, 57);
            this.btn_sairLista.TabIndex = 24;
            this.btn_sairLista.Text = "Sair";
            this.btn_sairLista.UseVisualStyleBackColor = false;
            this.btn_sairLista.Click += new System.EventHandler(this.btn_sairLista_Click);
            // 
            // btn_ExcluirLista
            // 
            this.btn_ExcluirLista.BackColor = System.Drawing.Color.SaddleBrown;
            this.btn_ExcluirLista.BackgroundImageLayout = System.Windows.Forms.ImageLayout.None;
            this.btn_ExcluirLista.Font = new System.Drawing.Font("Verdana", 18F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btn_ExcluirLista.ForeColor = System.Drawing.SystemColors.HighlightText;
            this.btn_ExcluirLista.Location = new System.Drawing.Point(885, 224);
            this.btn_ExcluirLista.Name = "btn_ExcluirLista";
            this.btn_ExcluirLista.Size = new System.Drawing.Size(167, 57);
            this.btn_ExcluirLista.TabIndex = 25;
            this.btn_ExcluirLista.Text = "Excluir";
            this.btn_ExcluirLista.UseVisualStyleBackColor = false;
            this.btn_ExcluirLista.Click += new System.EventHandler(this.btn_ExcluirLista_Click);
            // 
            // UC_UsuarioLista
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.Linen;
            this.Controls.Add(this.btn_ExcluirLista);
            this.Controls.Add(this.btn_sairLista);
            this.Controls.Add(this.btn_ConsultarListaLista);
            this.Controls.Add(this.btn_salvarLista);
            this.Controls.Add(this.btn_voltarLoginLista);
            this.Controls.Add(this.txtbox_ListaGenero);
            this.Controls.Add(this.txt_ListaGenero);
            this.Controls.Add(this.txtbox_ListaEdicao);
            this.Controls.Add(this.txt_ListaEdicao);
            this.Controls.Add(this.txtbox_ListaAno);
            this.Controls.Add(this.txt_ListaAno);
            this.Controls.Add(this.txtbox_ListaEditora);
            this.Controls.Add(this.txt_ListaEditora);
            this.Controls.Add(this.txtbox_ListaAutor);
            this.Controls.Add(this.txt_ListaAutor);
            this.Controls.Add(this.combobox_ListaTitulos);
            this.Controls.Add(this.txt_ListaTitulo);
            this.Controls.Add(this.txt_Lista);
            this.Name = "UC_UsuarioLista";
            this.Size = new System.Drawing.Size(1082, 600);
            this.Load += new System.EventHandler(this.UC_UsuarioLista_Load);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label txt_Lista;
        private System.Windows.Forms.Label txt_ListaTitulo;
        private System.Windows.Forms.ComboBox combobox_ListaTitulos;
        private System.Windows.Forms.Label txt_ListaAutor;
        private System.Windows.Forms.TextBox txtbox_ListaAutor;
        private System.Windows.Forms.Label txt_ListaEditora;
        private System.Windows.Forms.TextBox txtbox_ListaEditora;
        private System.Windows.Forms.Label txt_ListaAno;
        private System.Windows.Forms.TextBox txtbox_ListaAno;
        private System.Windows.Forms.Label txt_ListaEdicao;
        private System.Windows.Forms.TextBox txtbox_ListaEdicao;
        private System.Windows.Forms.Label txt_ListaGenero;
        private System.Windows.Forms.TextBox txtbox_ListaGenero;
        private System.Windows.Forms.Button btn_voltarLoginLista;
        private System.Windows.Forms.Button btn_salvarLista;
        private System.Windows.Forms.Button btn_ConsultarListaLista;
        private System.Windows.Forms.Button btn_sairLista;
        private System.Windows.Forms.Button btn_ExcluirLista;
    }
}
