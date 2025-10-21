using PED_PROYECTO_CATEDRA_GA181200.usercontrol;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace PED_PROYECTO_CATEDRA_GA181200.forms
{
    public partial class FormPrincipal : Form
    {
        public FormPrincipal()
        {
            InitializeComponent();
        }

        private void toolStripMenuItem1_Click(object sender, EventArgs e)
        {

        }

        private void toolStripMenuItem4_Click(object sender, EventArgs e)
        {

        }

        private void crearNuevoUsuarioToolStripMenuItem_Click(object sender, EventArgs e)
        {
            panel1.Controls.Clear();

            var userControl = new CreateUserControl();


            panel1.Dock = DockStyle.Fill;


            panel1.Controls.Add(userControl);
        }

        private void editarInformacionUsuarioToolStripMenuItem_Click(object sender, EventArgs e)
        {
            panel1.Controls.Clear();

            var userControl = new EditUserControl();


            panel1.Dock = DockStyle.Fill;


            panel1.Controls.Add(userControl);
        }

        private void consultarInformacionUsarioToolStripMenuItem_Click(object sender, EventArgs e)
        {
            panel1.Controls.Clear();

            var userControl = new EditUserControl();


            panel1.Dock = DockStyle.Fill;


            panel1.Controls.Add(userControl);
        }
    }
}
