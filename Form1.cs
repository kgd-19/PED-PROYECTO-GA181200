using PED_PROYECTO_CATEDRA_GA181200.forms;

namespace PED_PROYECTO_CATEDRA_GA181200
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            var form = new FormPrincipal();

            this.Hide();
            form.Show();
        }
    }
}
