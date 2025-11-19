using System;
using System.Linq;
using System.Windows.Forms;

namespace Aplicacion_MDI
{
    public partial class MDI_PADRE : Form
    {
        public MDI_PADRE()
        {
            InitializeComponent();
            this.IsMdiContainer = true; 
        }

        private void btnfrom2_Click(object sender, EventArgs e)
        {
            AbrirFormulario(typeof(Ingreso_Estu));
        }

        private void btnfrom3_Click(object sender, EventArgs e)
        {
            AbrirFormulario(typeof(Ver_estu));
        }

        private void toolStripButton1_Click(object sender, EventArgs e)
        {
            AbrirFormulario(typeof(Graficos_estu));
        }

        private void MDI_PADRE_Load(object sender, EventArgs e)
        {

        }

        private void AbrirFormulario(Type tipoFormulario)
        {

            Form formExistente = this.MdiChildren
                .FirstOrDefault(f => f.GetType() == tipoFormulario);

            if (formExistente != null)
            {
                formExistente.BringToFront(); 
            }
            else
            {
                Form nuevoFormulario = (Form)Activator.CreateInstance(tipoFormulario);
                nuevoFormulario.MdiParent = this;
                nuevoFormulario.WindowState = FormWindowState.Maximized; 
                nuevoFormulario.Show();
            }
        }
    }
}
