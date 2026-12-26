namespace Biblioteca_de_Alexandria.UserControls
{
    partial class UC_AdminHome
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(UC_AdminHome));
            this.txt_AdminHome = new System.Windows.Forms.Label();
            this.btn_VoltarLogin = new System.Windows.Forms.Button();
            this.btn_SairHome = new System.Windows.Forms.Button();
            this.label1 = new System.Windows.Forms.Label();
            this.link_IrAdminLivro = new System.Windows.Forms.LinkLabel();
            this.link_IrAdminUser = new System.Windows.Forms.LinkLabel();
            this.label2 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.pictureBox1 = new System.Windows.Forms.PictureBox();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).BeginInit();
            this.SuspendLayout();
            // 
            // txt_AdminHome
            // 
            this.txt_AdminHome.AutoSize = true;
            this.txt_AdminHome.Font = new System.Drawing.Font("Verdana", 36F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txt_AdminHome.ForeColor = System.Drawing.Color.DarkRed;
            this.txt_AdminHome.Location = new System.Drawing.Point(153, 19);
            this.txt_AdminHome.Name = "txt_AdminHome";
            this.txt_AdminHome.Size = new System.Drawing.Size(663, 73);
            this.txt_AdminHome.TabIndex = 26;
            this.txt_AdminHome.Text = "Painel Administrativo";
            // 
            // btn_VoltarLogin
            // 
            this.btn_VoltarLogin.BackColor = System.Drawing.Color.Maroon;
            this.btn_VoltarLogin.BackgroundImageLayout = System.Windows.Forms.ImageLayout.None;
            this.btn_VoltarLogin.Font = new System.Drawing.Font("Verdana", 13.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btn_VoltarLogin.ForeColor = System.Drawing.SystemColors.HighlightText;
            this.btn_VoltarLogin.Location = new System.Drawing.Point(463, 395);
            this.btn_VoltarLogin.Name = "btn_VoltarLogin";
            this.btn_VoltarLogin.Size = new System.Drawing.Size(110, 44);
            this.btn_VoltarLogin.TabIndex = 48;
            this.btn_VoltarLogin.Text = "Voltar";
            this.btn_VoltarLogin.UseVisualStyleBackColor = false;
            this.btn_VoltarLogin.Click += new System.EventHandler(this.btn_VoltarLogin_Click);
            // 
            // btn_SairHome
            // 
            this.btn_SairHome.BackColor = System.Drawing.Color.Maroon;
            this.btn_SairHome.BackgroundImageLayout = System.Windows.Forms.ImageLayout.None;
            this.btn_SairHome.Font = new System.Drawing.Font("Verdana", 13.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btn_SairHome.ForeColor = System.Drawing.SystemColors.HighlightText;
            this.btn_SairHome.Location = new System.Drawing.Point(643, 395);
            this.btn_SairHome.Name = "btn_SairHome";
            this.btn_SairHome.Size = new System.Drawing.Size(110, 44);
            this.btn_SairHome.TabIndex = 49;
            this.btn_SairHome.Text = "Sair";
            this.btn_SairHome.UseVisualStyleBackColor = false;
            this.btn_SairHome.Click += new System.EventHandler(this.btn_SairHome_Click);
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Verdana", 25.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.ForeColor = System.Drawing.Color.DimGray;
            this.label1.Location = new System.Drawing.Point(450, 145);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(284, 53);
            this.label1.TabIndex = 52;
            this.label1.Text = "Olá, Admin!";
            // 
            // link_IrAdminLivro
            // 
            this.link_IrAdminLivro.AutoSize = true;
            this.link_IrAdminLivro.Font = new System.Drawing.Font("Verdana", 18F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.link_IrAdminLivro.LinkColor = System.Drawing.Color.MidnightBlue;
            this.link_IrAdminLivro.Location = new System.Drawing.Point(470, 245);
            this.link_IrAdminLivro.Name = "link_IrAdminLivro";
            this.link_IrAdminLivro.Size = new System.Drawing.Size(264, 36);
            this.link_IrAdminLivro.TabIndex = 53;
            this.link_IrAdminLivro.TabStop = true;
            this.link_IrAdminLivro.Text = "Gerenciar Livros";
            this.link_IrAdminLivro.LinkClicked += new System.Windows.Forms.LinkLabelLinkClickedEventHandler(this.link_IrAdminLivro_LinkClicked);
            // 
            // link_IrAdminUser
            // 
            this.link_IrAdminUser.AutoSize = true;
            this.link_IrAdminUser.Font = new System.Drawing.Font("Verdana", 18F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.link_IrAdminUser.LinkColor = System.Drawing.Color.MidnightBlue;
            this.link_IrAdminUser.Location = new System.Drawing.Point(470, 310);
            this.link_IrAdminUser.Name = "link_IrAdminUser";
            this.link_IrAdminUser.Size = new System.Drawing.Size(304, 36);
            this.link_IrAdminUser.TabIndex = 54;
            this.link_IrAdminUser.TabStop = true;
            this.link_IrAdminUser.Text = "Gerenciar Usuários";
            this.link_IrAdminUser.LinkClicked += new System.Windows.Forms.LinkLabelLinkClickedEventHandler(this.link_IrAdminUser_LinkClicked);
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Verdana", 30F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label2.ForeColor = System.Drawing.Color.MidnightBlue;
            this.label2.Location = new System.Drawing.Point(44, 416);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(372, 60);
            this.label2.TabIndex = 57;
            this.label2.Text = "de Alexandria";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Font = new System.Drawing.Font("Verdana", 30F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label3.ForeColor = System.Drawing.Color.Firebrick;
            this.label3.Location = new System.Drawing.Point(74, 356);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(271, 60);
            this.label3.TabIndex = 56;
            this.label3.Text = "Biblioteca";
            // 
            // pictureBox1
            // 
            this.pictureBox1.BackColor = System.Drawing.Color.Linen;
            this.pictureBox1.Image = ((System.Drawing.Image)(resources.GetObject("pictureBox1.Image")));
            this.pictureBox1.InitialImage = null;
            this.pictureBox1.Location = new System.Drawing.Point(84, 83);
            this.pictureBox1.Name = "pictureBox1";
            this.pictureBox1.Size = new System.Drawing.Size(250, 270);
            this.pictureBox1.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.pictureBox1.TabIndex = 55;
            this.pictureBox1.TabStop = false;
            // 
            // UC_AdminHome
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.AutoSize = true;
            this.BackColor = System.Drawing.Color.Linen;
            this.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D;
            this.Controls.Add(this.label2);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.pictureBox1);
            this.Controls.Add(this.link_IrAdminUser);
            this.Controls.Add(this.link_IrAdminLivro);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.btn_SairHome);
            this.Controls.Add(this.btn_VoltarLogin);
            this.Controls.Add(this.txt_AdminHome);
            this.Font = new System.Drawing.Font("Verdana", 7.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Name = "UC_AdminHome";
            this.Size = new System.Drawing.Size(1082, 600);
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label txt_AdminHome;
        private System.Windows.Forms.Button btn_VoltarLogin;
        private System.Windows.Forms.Button btn_SairHome;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.LinkLabel link_IrAdminLivro;
        private System.Windows.Forms.LinkLabel link_IrAdminUser;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.PictureBox pictureBox1;
    }
}
