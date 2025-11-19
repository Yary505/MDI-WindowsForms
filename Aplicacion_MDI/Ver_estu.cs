using System;
using System.Linq;
using System.Windows.Forms;

namespace Aplicacion_MDI
{
    public partial class Ver_estu : Form
    {
        public Ver_estu()
        {
            InitializeComponent();
        }

        private void Ver_estu_Load(object sender, EventArgs e)
        {
            CargarEstudiantes();
        }

        public void CargarEstudiantes()
        {
            DvgVer.Rows.Clear();

            if (DatosCompartidos.Instancia != null && DatosCompartidos.Instancia.Estudiantes.Count > 0)
            {
                foreach (var estudiante in DatosCompartidos.Instancia.Estudiantes)
                {
                    
                    DvgVer.Rows.Add(estudiante.Carnet, estudiante.Nombre);

                    


                    foreach (var asig in estudiante.Asignaturas)
                    {
                        DvgVer.Rows.Add("   " + asig.Nombre, asig.Nota);
                    }
                }
            }
            else
            {
                MessageBox.Show("No hay datos de estudiantes cargados.");
            }
        }

        private void BtnBuscar_Click(object sender, EventArgs e)
        {
            string textoBuscar = txtCarnet.Text.Trim();

            if (string.IsNullOrEmpty(textoBuscar))
            {
                MessageBox.Show("Ingrese un carnet o nombre para buscar.");
                return;


            }

            Estudiante estudianteEncontrado = null;

          
            foreach (var est in DatosCompartidos.Instancia.Estudiantes)
            {
                if (est.Carnet.Equals(textoBuscar, StringComparison.OrdinalIgnoreCase) ||
                    est.Nombre.Equals(textoBuscar, StringComparison.OrdinalIgnoreCase))
                {
                    estudianteEncontrado = est;
                    break; 
                }
            }

            if (estudianteEncontrado != null)
            {
                txtCarnet.Text = estudianteEncontrado.Carnet;
                txtNombre.Text = estudianteEncontrado.Nombre;

                DvgVer.Rows.Clear();
                foreach (var asig in estudianteEncontrado.Asignaturas)
                {
                    DvgVer.Rows.Add(asig.Nombre, asig.Nota);
                }
            }
            else
            {
                MessageBox.Show("No se encontró un estudiante con ese carnet o nombre.");
                DvgVer.Rows.Clear();
                txtCarnet.Clear();
                txtNombre.Clear();
            }
        }

        private void DvgVer_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void txtCarnet_TextChanged(object sender, EventArgs e)
        {
            
        }
    }
}
