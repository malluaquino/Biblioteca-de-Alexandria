namespace Biblioteca_de_Alexandria.UserControls
{
    partial class UC_Login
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(UC_Login));
            this.btn_LoginIrCadastro = new System.Windows.Forms.Button();
            this.txt_Login = new System.Windows.Forms.Label();
            this.txt_cadastro = new System.Windows.Forms.Label();
            this.txt_LoginUser = new System.Windows.Forms.Label();
            this.txt_LoginSenha = new System.Windows.Forms.Label();
            this.txtbox_LoginUser = new System.Windows.Forms.TextBox();
            this.txtbox_LoginSenha = new System.Windows.Forms.TextBox();
            this.btn_EntrarEntrar = new System.Windows.Forms.Button();
            this.pictureBox1 = new System.Windows.Forms.PictureBox();
            this.label1 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).BeginInit();
            this.SuspendLayout();
            // 
            // btn_LoginIrCadastro
            // 
            this.btn_LoginIrCadastro.BackColor = System.Drawing.Color.Maroon;
            this.btn_LoginIrCadastro.BackgroundImageLayout = System.Windows.Forms.ImageLayout.None;
            this.btn_LoginIrCadastro.Font = new System.Drawing.Font("Verdana", 16.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btn_LoginIrCadastro.ForeColor = System.Drawing.SystemColors.HighlightText;
            this.btn_LoginIrCadastro.Location = new System.Drawing.Point(775, 505);
            this.btn_LoginIrCadastro.Name = "btn_LoginIrCadastro";
            this.btn_LoginIrCadastro.Size = new System.Drawing.Size(208, 57);
            this.btn_LoginIrCadastro.TabIndex = 3;
            this.btn_LoginIrCadastro.Text = "Cadastre-se";
            this.btn_LoginIrCadastro.UseVisualStyleBackColor = false;
            this.btn_LoginIrCadastro.Click += new System.EventHandler(this.btn_LoginIrCadastro_Click);
            // 
            // txt_Login
            // 
            this.txt_Login.AutoSize = true;
            this.txt_Login.Font = new System.Drawing.Font("Verdana", 48F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txt_Login.ForeColor = System.Drawing.Color.DarkRed;
            this.txt_Login.Location = new System.Drawing.Point(527, 46);
            this.txt_Login.Name = "txt_Login";
            this.txt_Login.Size = new System.Drawing.Size(507, 97);
            this.txt_Login.TabIndex = 4;
            this.txt_Login.Text = "Bem Vinda!";
            // 
            // txt_cadastro
            // 
            this.txt_cadastro.AutoSize = true;
            this.txt_cadastro.Font = new System.Drawing.Font("Verdana", 13.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txt_cadastro.ForeColor = System.Drawing.Color.Black;
            this.txt_cadastro.Location = new System.Drawing.Point(522, 521);
            this.txt_cadastro.Name = "txt_cadastro";
            this.txt_cadastro.Size = new System.Drawing.Size(226, 28);
            this.txt_cadastro.TabIndex = 5;
            this.txt_cadastro.Text = "Primeira vez aqui?";
            // 
            // txt_LoginUser
            // 
            this.txt_LoginUser.AutoSize = true;
            this.txt_LoginUser.Font = new System.Drawing.Font("Verdana", 24F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txt_LoginUser.ForeColor = System.Drawing.Color.MidnightBlue;
            this.txt_LoginUser.Location = new System.Drawing.Point(466, 211);
            this.txt_LoginUser.Name = "txt_LoginUser";
            this.txt_LoginUser.Size = new System.Drawing.Size(129, 48);
            this.txt_LoginUser.TabIndex = 7;
            this.txt_LoginUser.Text = "User:";
            // 
            // txt_LoginSenha
            // 
            this.txt_LoginSenha.AutoSize = true;
            this.txt_LoginSenha.Font = new System.Drawing.Font("Verdana", 24F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txt_LoginSenha.ForeColor = System.Drawing.Color.MidnightBlue;
            this.txt_LoginSenha.Location = new System.Drawing.Point(444, 305);
            this.txt_LoginSenha.Name = "txt_LoginSenha";
            this.txt_LoginSenha.Size = new System.Drawing.Size(163, 48);
            this.txt_LoginSenha.TabIndex = 8;
            this.txt_LoginSenha.Text = "Senha:";
            // 
            // txtbox_LoginUser
            // 
            this.txtbox_LoginUser.AccessibleRole = System.Windows.Forms.AccessibleRole.None;
            this.txtbox_LoginUser.BackColor = System.Drawing.SystemColors.ButtonFace;
            this.txtbox_LoginUser.Font = new System.Drawing.Font("Arial Narrow", 22.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtbox_LoginUser.Location = new System.Drawing.Point(611, 203);
            this.txtbox_LoginUser.Name = "txtbox_LoginUser";
            this.txtbox_LoginUser.Size = new System.Drawing.Size(295, 50);
            this.txtbox_LoginUser.TabIndex = 9;
            // 
            // txtbox_LoginSenha
            // 
            this.txtbox_LoginSenha.AccessibleRole = System.Windows.Forms.AccessibleRole.None;
            this.txtbox_LoginSenha.BackColor = System.Drawing.SystemColors.ButtonFace;
            this.txtbox_LoginSenha.Font = new System.Drawing.Font("Arial Narrow", 22.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtbox_LoginSenha.Location = new System.Drawing.Point(611, 297);
            this.txtbox_LoginSenha.Name = "txtbox_LoginSenha";
            this.txtbox_LoginSenha.Size = new System.Drawing.Size(153, 50);
            this.txtbox_LoginSenha.TabIndex = 10;
            this.txtbox_LoginSenha.UseSystemPasswordChar = true;
            // 
            // btn_EntrarEntrar
            // 
            this.btn_EntrarEntrar.BackColor = System.Drawing.Color.SaddleBrown;
            this.btn_EntrarEntrar.BackgroundImageLayout = System.Windows.Forms.ImageLayout.None;
            this.btn_EntrarEntrar.Font = new System.Drawing.Font("Verdana", 18F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btn_EntrarEntrar.ForeColor = System.Drawing.SystemColors.ButtonHighlight;
            this.btn_EntrarEntrar.Location = new System.Drawing.Point(795, 388);
            this.btn_EntrarEntrar.Name = "btn_EntrarEntrar";
            this.btn_EntrarEntrar.Size = new System.Drawing.Size(167, 57);
            this.btn_EntrarEntrar.TabIndex = 11;
            this.btn_EntrarEntrar.Text = "Entrar";
            this.btn_EntrarEntrar.UseVisualStyleBackColor = false;
            this.btn_EntrarEntrar.Click += new System.EventHandler(this.btn_EntrarEntrar_Click);
            // 
            // pictureBox1
            // 
            this.pictureBox1.BackColor = System.Drawing.Color.Linen;
            this.pictureBox1.Image = ((System.Drawing.Image)(resources.GetObject("pictureBox1.Image")));
            this.pictureBox1.InitialImage = null;
            this.pictureBox1.Location = new System.Drawing.Point(57, 61);
            this.pictureBox1.Name = "pictureBox1";
            this.pictureBox1.Size = new System.Drawing.Size(323, 326);
            this.pictureBox1.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.pictureBox1.TabIndex = 12;
            this.pictureBox1.TabStop = false;
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Verdana", 36F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.ForeColor = System.Drawing.Color.Firebrick;
            this.label1.Location = new System.Drawing.Point(81, 388);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(321, 73);
            this.label1.TabIndex = 13;
            this.label1.Text = "Biblioteca";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Verdana", 36F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label2.ForeColor = System.Drawing.Color.MidnightBlue;
            this.label2.Location = new System.Drawing.Point(24, 461);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(444, 73);
            this.label2.TabIndex = 14;
            this.label2.Text = "de Alexandria";
            // 
            // UC_Login
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.AutoSize = true;
            this.BackColor = System.Drawing.Color.Linen;
            this.Controls.Add(this.label2);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.pictureBox1);
            this.Controls.Add(this.btn_EntrarEntrar);
            this.Controls.Add(this.txtbox_LoginSenha);
            this.Controls.Add(this.txtbox_LoginUser);
            this.Controls.Add(this.txt_LoginSenha);
            this.Controls.Add(this.txt_LoginUser);
            this.Controls.Add(this.txt_cadastro);
            this.Controls.Add(this.txt_Login);
            this.Controls.Add(this.btn_LoginIrCadastro);
            this.Name = "UC_Login";
            this.Size = new System.Drawing.Size(1082, 600);
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Button btn_LoginIrCadastro;
        private System.Windows.Forms.Label txt_Login;
        private System.Windows.Forms.Label txt_cadastro;
        private System.Windows.Forms.Label txt_LoginUser;
        private System.Windows.Forms.Label txt_LoginSenha;
        private System.Windows.Forms.TextBox txtbox_LoginUser;
        private System.Windows.Forms.TextBox txtbox_LoginSenha;
        private System.Windows.Forms.Button btn_EntrarEntrar;
        private System.Windows.Forms.PictureBox pictureBox1;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label2;
    }
}
