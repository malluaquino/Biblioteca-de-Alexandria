namespace Biblioteca_de_Alexandria.UserControls
{
    partial class UC_Cadastro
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
            this.txt_Cadastro = new System.Windows.Forms.Label();
            this.btn_salvarCadastro = new System.Windows.Forms.Button();
            this.btn_voltarLogin = new System.Windows.Forms.Button();
            this.txt_CadastroNome = new System.Windows.Forms.Label();
            this.txtbox_CadastroNome = new System.Windows.Forms.TextBox();
            this.txt_CadastroUser = new System.Windows.Forms.Label();
            this.txtbox_CadastroUser = new System.Windows.Forms.TextBox();
            this.txt_CadastroEmail = new System.Windows.Forms.Label();
            this.txtbox_CadastroEmail = new System.Windows.Forms.TextBox();
            this.txt_CadastroSenha = new System.Windows.Forms.Label();
            this.txtbox_CadastroSenha = new System.Windows.Forms.TextBox();
            this.txt_CadastroTelefone = new System.Windows.Forms.Label();
            this.txtbox_CadastroTelefone = new System.Windows.Forms.TextBox();
            this.txt_CadastroCEP = new System.Windows.Forms.Label();
            this.txtbox_CadastroCEP = new System.Windows.Forms.TextBox();
            this.txt_CadastroEstado = new System.Windows.Forms.Label();
            this.txtbox_CadastroEstado = new System.Windows.Forms.TextBox();
            this.txt_CadastroCidade = new System.Windows.Forms.Label();
            this.txtbox_CadastroCidade = new System.Windows.Forms.TextBox();
            this.txt_CadastroBairro = new System.Windows.Forms.Label();
            this.txtbox_CadastroBairro = new System.Windows.Forms.TextBox();
            this.txt_CadastroRua = new System.Windows.Forms.Label();
            this.txtbox_CadastroRua = new System.Windows.Forms.TextBox();
            this.SuspendLayout();
            // 
            // txt_Cadastro
            // 
            this.txt_Cadastro.AutoSize = true;
            this.txt_Cadastro.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
            this.txt_Cadastro.Font = new System.Drawing.Font("Verdana", 48F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txt_Cadastro.ForeColor = System.Drawing.Color.DarkRed;
            this.txt_Cadastro.Location = new System.Drawing.Point(322, 11);
            this.txt_Cadastro.Name = "txt_Cadastro";
            this.txt_Cadastro.Size = new System.Drawing.Size(401, 97);
            this.txt_Cadastro.TabIndex = 5;
            this.txt_Cadastro.Text = "Cadastro";
            // 
            // btn_salvarCadastro
            // 
            this.btn_salvarCadastro.BackColor = System.Drawing.Color.Maroon;
            this.btn_salvarCadastro.BackgroundImageLayout = System.Windows.Forms.ImageLayout.None;
            this.btn_salvarCadastro.Font = new System.Drawing.Font("Verdana", 18F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btn_salvarCadastro.ForeColor = System.Drawing.SystemColors.HighlightText;
            this.btn_salvarCadastro.Location = new System.Drawing.Point(858, 499);
            this.btn_salvarCadastro.Name = "btn_salvarCadastro";
            this.btn_salvarCadastro.Size = new System.Drawing.Size(167, 57);
            this.btn_salvarCadastro.TabIndex = 6;
            this.btn_salvarCadastro.Text = "Salvar";
            this.btn_salvarCadastro.UseVisualStyleBackColor = false;
            this.btn_salvarCadastro.Click += new System.EventHandler(this.btn_salvarCadastro_Click_1);
            // 
            // btn_voltarLogin
            // 
            this.btn_voltarLogin.BackColor = System.Drawing.Color.Maroon;
            this.btn_voltarLogin.BackgroundImageLayout = System.Windows.Forms.ImageLayout.None;
            this.btn_voltarLogin.Font = new System.Drawing.Font("Verdana", 18F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btn_voltarLogin.ForeColor = System.Drawing.SystemColors.HighlightText;
            this.btn_voltarLogin.Location = new System.Drawing.Point(25, 499);
            this.btn_voltarLogin.Name = "btn_voltarLogin";
            this.btn_voltarLogin.Size = new System.Drawing.Size(167, 57);
            this.btn_voltarLogin.TabIndex = 7;
            this.btn_voltarLogin.Text = "Voltar";
            this.btn_voltarLogin.UseVisualStyleBackColor = false;
            this.btn_voltarLogin.Click += new System.EventHandler(this.btn_voltarLogin_Click);
            // 
            // txt_CadastroNome
            // 
            this.txt_CadastroNome.AutoSize = true;
            this.txt_CadastroNome.Font = new System.Drawing.Font("Verdana", 19.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txt_CadastroNome.ForeColor = System.Drawing.Color.MidnightBlue;
            this.txt_CadastroNome.Location = new System.Drawing.Point(40, 124);
            this.txt_CadastroNome.Name = "txt_CadastroNome";
            this.txt_CadastroNome.Size = new System.Drawing.Size(132, 41);
            this.txt_CadastroNome.TabIndex = 8;
            this.txt_CadastroNome.Text = "Nome:";
            // 
            // txtbox_CadastroNome
            // 
            this.txtbox_CadastroNome.AccessibleRole = System.Windows.Forms.AccessibleRole.None;
            this.txtbox_CadastroNome.BackColor = System.Drawing.SystemColors.ButtonFace;
            this.txtbox_CadastroNome.Font = new System.Drawing.Font("Arial Narrow", 18F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtbox_CadastroNome.Location = new System.Drawing.Point(178, 124);
            this.txtbox_CadastroNome.Name = "txtbox_CadastroNome";
            this.txtbox_CadastroNome.Size = new System.Drawing.Size(295, 42);
            this.txtbox_CadastroNome.TabIndex = 10;
            // 
            // txt_CadastroUser
            // 
            this.txt_CadastroUser.AutoSize = true;
            this.txt_CadastroUser.Font = new System.Drawing.Font("Verdana", 19.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txt_CadastroUser.ForeColor = System.Drawing.Color.MidnightBlue;
            this.txt_CadastroUser.Location = new System.Drawing.Point(623, 125);
            this.txt_CadastroUser.Name = "txt_CadastroUser";
            this.txt_CadastroUser.Size = new System.Drawing.Size(111, 41);
            this.txt_CadastroUser.TabIndex = 11;
            this.txt_CadastroUser.Text = "User:";
            // 
            // txtbox_CadastroUser
            // 
            this.txtbox_CadastroUser.AccessibleRole = System.Windows.Forms.AccessibleRole.None;
            this.txtbox_CadastroUser.BackColor = System.Drawing.SystemColors.ButtonFace;
            this.txtbox_CadastroUser.Font = new System.Drawing.Font("Arial Narrow", 18F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtbox_CadastroUser.Location = new System.Drawing.Point(740, 124);
            this.txtbox_CadastroUser.Name = "txtbox_CadastroUser";
            this.txtbox_CadastroUser.Size = new System.Drawing.Size(295, 42);
            this.txtbox_CadastroUser.TabIndex = 12;
            // 
            // txt_CadastroEmail
            // 
            this.txt_CadastroEmail.AutoSize = true;
            this.txt_CadastroEmail.Font = new System.Drawing.Font("Verdana", 19.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txt_CadastroEmail.ForeColor = System.Drawing.Color.MidnightBlue;
            this.txt_CadastroEmail.Location = new System.Drawing.Point(43, 195);
            this.txt_CadastroEmail.Name = "txt_CadastroEmail";
            this.txt_CadastroEmail.Size = new System.Drawing.Size(126, 41);
            this.txt_CadastroEmail.TabIndex = 13;
            this.txt_CadastroEmail.Text = "Email:";
            // 
            // txtbox_CadastroEmail
            // 
            this.txtbox_CadastroEmail.AccessibleRole = System.Windows.Forms.AccessibleRole.None;
            this.txtbox_CadastroEmail.BackColor = System.Drawing.SystemColors.ButtonFace;
            this.txtbox_CadastroEmail.Font = new System.Drawing.Font("Arial Narrow", 18F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtbox_CadastroEmail.Location = new System.Drawing.Point(178, 195);
            this.txtbox_CadastroEmail.Name = "txtbox_CadastroEmail";
            this.txtbox_CadastroEmail.Size = new System.Drawing.Size(335, 42);
            this.txtbox_CadastroEmail.TabIndex = 14;
            // 
            // txt_CadastroSenha
            // 
            this.txt_CadastroSenha.AutoSize = true;
            this.txt_CadastroSenha.Font = new System.Drawing.Font("Verdana", 19.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txt_CadastroSenha.ForeColor = System.Drawing.Color.MidnightBlue;
            this.txt_CadastroSenha.Location = new System.Drawing.Point(623, 196);
            this.txt_CadastroSenha.Name = "txt_CadastroSenha";
            this.txt_CadastroSenha.Size = new System.Drawing.Size(140, 41);
            this.txt_CadastroSenha.TabIndex = 15;
            this.txt_CadastroSenha.Text = "Senha:";
            // 
            // txtbox_CadastroSenha
            // 
            this.txtbox_CadastroSenha.AccessibleRole = System.Windows.Forms.AccessibleRole.None;
            this.txtbox_CadastroSenha.BackColor = System.Drawing.SystemColors.ButtonFace;
            this.txtbox_CadastroSenha.Font = new System.Drawing.Font("Arial Narrow", 18F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtbox_CadastroSenha.Location = new System.Drawing.Point(782, 202);
            this.txtbox_CadastroSenha.Name = "txtbox_CadastroSenha";
            this.txtbox_CadastroSenha.Size = new System.Drawing.Size(206, 42);
            this.txtbox_CadastroSenha.TabIndex = 16;
            // 
            // txt_CadastroTelefone
            // 
            this.txt_CadastroTelefone.AutoSize = true;
            this.txt_CadastroTelefone.Font = new System.Drawing.Font("Verdana", 19.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txt_CadastroTelefone.ForeColor = System.Drawing.Color.MidnightBlue;
            this.txt_CadastroTelefone.Location = new System.Drawing.Point(40, 265);
            this.txt_CadastroTelefone.Name = "txt_CadastroTelefone";
            this.txt_CadastroTelefone.Size = new System.Drawing.Size(174, 41);
            this.txt_CadastroTelefone.TabIndex = 17;
            this.txt_CadastroTelefone.Text = "Telefone:";
            // 
            // txtbox_CadastroTelefone
            // 
            this.txtbox_CadastroTelefone.AccessibleRole = System.Windows.Forms.AccessibleRole.None;
            this.txtbox_CadastroTelefone.BackColor = System.Drawing.SystemColors.ButtonFace;
            this.txtbox_CadastroTelefone.Font = new System.Drawing.Font("Arial Narrow", 18F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtbox_CadastroTelefone.Location = new System.Drawing.Point(220, 268);
            this.txtbox_CadastroTelefone.Name = "txtbox_CadastroTelefone";
            this.txtbox_CadastroTelefone.Size = new System.Drawing.Size(244, 42);
            this.txtbox_CadastroTelefone.TabIndex = 18;
            // 
            // txt_CadastroCEP
            // 
            this.txt_CadastroCEP.AutoSize = true;
            this.txt_CadastroCEP.Font = new System.Drawing.Font("Verdana", 19.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txt_CadastroCEP.ForeColor = System.Drawing.Color.MidnightBlue;
            this.txt_CadastroCEP.Location = new System.Drawing.Point(623, 266);
            this.txt_CadastroCEP.Name = "txt_CadastroCEP";
            this.txt_CadastroCEP.Size = new System.Drawing.Size(100, 41);
            this.txt_CadastroCEP.TabIndex = 19;
            this.txt_CadastroCEP.Text = "CEP:";
            // 
            // txtbox_CadastroCEP
            // 
            this.txtbox_CadastroCEP.AccessibleRole = System.Windows.Forms.AccessibleRole.None;
            this.txtbox_CadastroCEP.BackColor = System.Drawing.SystemColors.ButtonFace;
            this.txtbox_CadastroCEP.Font = new System.Drawing.Font("Arial Narrow", 18F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtbox_CadastroCEP.Location = new System.Drawing.Point(729, 265);
            this.txtbox_CadastroCEP.Name = "txtbox_CadastroCEP";
            this.txtbox_CadastroCEP.Size = new System.Drawing.Size(225, 42);
            this.txtbox_CadastroCEP.TabIndex = 20;
            this.txtbox_CadastroCEP.Leave += new System.EventHandler(this.txtbox_CadastroCEP_Leave);
            // 
            // txt_CadastroEstado
            // 
            this.txt_CadastroEstado.AutoSize = true;
            this.txt_CadastroEstado.Font = new System.Drawing.Font("Verdana", 19.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txt_CadastroEstado.ForeColor = System.Drawing.Color.MidnightBlue;
            this.txt_CadastroEstado.Location = new System.Drawing.Point(627, 408);
            this.txt_CadastroEstado.Name = "txt_CadastroEstado";
            this.txt_CadastroEstado.Size = new System.Drawing.Size(148, 41);
            this.txt_CadastroEstado.TabIndex = 21;
            this.txt_CadastroEstado.Text = "Estado:";
            // 
            // txtbox_CadastroEstado
            // 
            this.txtbox_CadastroEstado.AccessibleRole = System.Windows.Forms.AccessibleRole.None;
            this.txtbox_CadastroEstado.BackColor = System.Drawing.SystemColors.ButtonFace;
            this.txtbox_CadastroEstado.Font = new System.Drawing.Font("Arial Narrow", 18F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtbox_CadastroEstado.Location = new System.Drawing.Point(781, 407);
            this.txtbox_CadastroEstado.Name = "txtbox_CadastroEstado";
            this.txtbox_CadastroEstado.Size = new System.Drawing.Size(75, 42);
            this.txtbox_CadastroEstado.TabIndex = 22;
            // 
            // txt_CadastroCidade
            // 
            this.txt_CadastroCidade.AutoSize = true;
            this.txt_CadastroCidade.Font = new System.Drawing.Font("Verdana", 19.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txt_CadastroCidade.ForeColor = System.Drawing.Color.MidnightBlue;
            this.txt_CadastroCidade.Location = new System.Drawing.Point(43, 339);
            this.txt_CadastroCidade.Name = "txt_CadastroCidade";
            this.txt_CadastroCidade.Size = new System.Drawing.Size(148, 41);
            this.txt_CadastroCidade.TabIndex = 23;
            this.txt_CadastroCidade.Text = "Cidade:";
            // 
            // txtbox_CadastroCidade
            // 
            this.txtbox_CadastroCidade.AccessibleRole = System.Windows.Forms.AccessibleRole.None;
            this.txtbox_CadastroCidade.BackColor = System.Drawing.SystemColors.ButtonFace;
            this.txtbox_CadastroCidade.Font = new System.Drawing.Font("Arial Narrow", 18F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtbox_CadastroCidade.Location = new System.Drawing.Point(197, 339);
            this.txtbox_CadastroCidade.Name = "txtbox_CadastroCidade";
            this.txtbox_CadastroCidade.Size = new System.Drawing.Size(265, 42);
            this.txtbox_CadastroCidade.TabIndex = 24;
            // 
            // txt_CadastroBairro
            // 
            this.txt_CadastroBairro.AutoSize = true;
            this.txt_CadastroBairro.Font = new System.Drawing.Font("Verdana", 19.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txt_CadastroBairro.ForeColor = System.Drawing.Color.MidnightBlue;
            this.txt_CadastroBairro.Location = new System.Drawing.Point(623, 340);
            this.txt_CadastroBairro.Name = "txt_CadastroBairro";
            this.txt_CadastroBairro.Size = new System.Drawing.Size(136, 41);
            this.txt_CadastroBairro.TabIndex = 25;
            this.txt_CadastroBairro.Text = "Bairro:";
            // 
            // txtbox_CadastroBairro
            // 
            this.txtbox_CadastroBairro.AccessibleRole = System.Windows.Forms.AccessibleRole.None;
            this.txtbox_CadastroBairro.BackColor = System.Drawing.SystemColors.ButtonFace;
            this.txtbox_CadastroBairro.Font = new System.Drawing.Font("Arial Narrow", 18F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtbox_CadastroBairro.Location = new System.Drawing.Point(765, 339);
            this.txtbox_CadastroBairro.Name = "txtbox_CadastroBairro";
            this.txtbox_CadastroBairro.Size = new System.Drawing.Size(260, 42);
            this.txtbox_CadastroBairro.TabIndex = 26;
            // 
            // txt_CadastroRua
            // 
            this.txt_CadastroRua.AutoSize = true;
            this.txt_CadastroRua.Font = new System.Drawing.Font("Verdana", 19.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txt_CadastroRua.ForeColor = System.Drawing.Color.MidnightBlue;
            this.txt_CadastroRua.Location = new System.Drawing.Point(40, 407);
            this.txt_CadastroRua.Name = "txt_CadastroRua";
            this.txt_CadastroRua.Size = new System.Drawing.Size(99, 41);
            this.txt_CadastroRua.TabIndex = 27;
            this.txt_CadastroRua.Text = "Rua:";
            // 
            // txtbox_CadastroRua
            // 
            this.txtbox_CadastroRua.AccessibleRole = System.Windows.Forms.AccessibleRole.None;
            this.txtbox_CadastroRua.BackColor = System.Drawing.SystemColors.ButtonFace;
            this.txtbox_CadastroRua.Font = new System.Drawing.Font("Arial Narrow", 18F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtbox_CadastroRua.Location = new System.Drawing.Point(154, 404);
            this.txtbox_CadastroRua.Name = "txtbox_CadastroRua";
            this.txtbox_CadastroRua.Size = new System.Drawing.Size(378, 42);
            this.txtbox_CadastroRua.TabIndex = 28;
            // 
            // UC_Cadastro
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.Linen;
            this.Controls.Add(this.txtbox_CadastroRua);
            this.Controls.Add(this.txt_CadastroRua);
            this.Controls.Add(this.txtbox_CadastroBairro);
            this.Controls.Add(this.txt_CadastroBairro);
            this.Controls.Add(this.txtbox_CadastroCidade);
            this.Controls.Add(this.txt_CadastroCidade);
            this.Controls.Add(this.txtbox_CadastroEstado);
            this.Controls.Add(this.txt_CadastroEstado);
            this.Controls.Add(this.txtbox_CadastroCEP);
            this.Controls.Add(this.txt_CadastroCEP);
            this.Controls.Add(this.txtbox_CadastroTelefone);
            this.Controls.Add(this.txt_CadastroTelefone);
            this.Controls.Add(this.txtbox_CadastroSenha);
            this.Controls.Add(this.txt_CadastroSenha);
            this.Controls.Add(this.txtbox_CadastroEmail);
            this.Controls.Add(this.txt_CadastroEmail);
            this.Controls.Add(this.txtbox_CadastroUser);
            this.Controls.Add(this.txt_CadastroUser);
            this.Controls.Add(this.txtbox_CadastroNome);
            this.Controls.Add(this.txt_CadastroNome);
            this.Controls.Add(this.btn_voltarLogin);
            this.Controls.Add(this.btn_salvarCadastro);
            this.Controls.Add(this.txt_Cadastro);
            this.Name = "UC_Cadastro";
            this.Size = new System.Drawing.Size(1082, 600);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label txt_Cadastro;
        private System.Windows.Forms.Button btn_salvarCadastro;
        private System.Windows.Forms.Button btn_voltarLogin;
        private System.Windows.Forms.Label txt_CadastroNome;
        private System.Windows.Forms.TextBox txtbox_CadastroNome;
        private System.Windows.Forms.Label txt_CadastroUser;
        private System.Windows.Forms.TextBox txtbox_CadastroUser;
        private System.Windows.Forms.Label txt_CadastroEmail;
        private System.Windows.Forms.TextBox txtbox_CadastroEmail;
        private System.Windows.Forms.Label txt_CadastroSenha;
        private System.Windows.Forms.TextBox txtbox_CadastroSenha;
        private System.Windows.Forms.Label txt_CadastroTelefone;
        private System.Windows.Forms.TextBox txtbox_CadastroTelefone;
        private System.Windows.Forms.Label txt_CadastroCEP;
        private System.Windows.Forms.TextBox txtbox_CadastroCEP;
        private System.Windows.Forms.Label txt_CadastroEstado;
        private System.Windows.Forms.TextBox txtbox_CadastroEstado;
        private System.Windows.Forms.Label txt_CadastroCidade;
        private System.Windows.Forms.TextBox txtbox_CadastroCidade;
        private System.Windows.Forms.Label txt_CadastroBairro;
        private System.Windows.Forms.TextBox txtbox_CadastroBairro;
        private System.Windows.Forms.Label txt_CadastroRua;
        private System.Windows.Forms.TextBox txtbox_CadastroRua;
    }
}
