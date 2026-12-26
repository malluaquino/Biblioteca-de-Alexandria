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
    public partial class UC_AdminHome : UserControl
    {
        public UC_AdminHome()
        {
            InitializeComponent();
        }

       

     

        private void btn_VoltarLogin_Click(object sender, EventArgs e)
        {
            Form1 principal = (Form1)this.FindForm();
            if (principal != null)
            {
                principal.carregarControl(new UC_Login());
            }
        }

        private void btn_SairHome_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void link_IrAdminLivro_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            Form1 principal = (Form1)this.FindForm();
            if (principal != null)
            {
                principal.carregarControl(new UC_AdminLivro());
            }

        }

        private void link_IrAdminUser_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            Form1 principal = (Form1)this.FindForm();
            if (principal != null)
            {
                principal.carregarControl(new UC_AdminUsuario());
            }

        }
    }
}
