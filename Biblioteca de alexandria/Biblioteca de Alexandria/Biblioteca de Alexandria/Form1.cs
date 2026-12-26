using Biblioteca_de_Alexandria.UserControls;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Biblioteca_de_Alexandria
{
    public partial class Form1 : Form
    {
        public void carregarControl(UserControl uc)
        {
            pnConteudo.Controls.Clear(); // Remove a tela que estava antes
            uc.Dock = DockStyle.Fill;     // Faz a tela nova ocupar o espaço todo
            pnConteudo.Controls.Add(uc); // Adiciona a tela nova no painel
        }
        public Form1()
        {
            InitializeComponent();
            carregarControl(new UC_Login()); // Começa pela tela de login
        
        }

        private void pnConteudo_Paint(object sender, PaintEventArgs e)
        {

        }
    }
}
