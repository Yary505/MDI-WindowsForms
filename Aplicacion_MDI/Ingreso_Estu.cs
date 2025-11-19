using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Security.Cryptography.X509Certificates;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Aplicacion_MDI
{
    public partial class Ingreso_Estu : Form
    {
        public Ingreso_Estu()
        {
            InitializeComponent();
        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {

        }

        private void btnGuardar_Click(object sender, EventArgs e)
        {
            string carnet = txtCarnet.Text.Trim();
            string nombre = txtNombre.Text.Trim();

            if (string.IsNullOrWhiteSpace(carnet))
            {
                MessageBox.Show("Debe ingresar un carnet.", "Advertencia",
                                MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // 🔍 Validar que el carnet no exista ya
            bool carnetExiste = DatosCompartidos.Instancia.Estudiantes
                .Any(es => es.Carnet.Equals(carnet, StringComparison.OrdinalIgnoreCase));

            if (carnetExiste)
            {
                MessageBox.Show($"El carnet '{carnet}' ya ha sido ingresado.",
                                "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            Estudiante estudiante = new Estudiante
            {
                Carnet = carnet,
                Nombre = nombre
            };

            foreach (DataGridViewRow fila in Notas.Rows)
            {
                if (fila.Cells[0].Value != null && fila.Cells[1].Value != null)
                {
                    string nombreAsig = fila.Cells[0].Value.ToString();
                    string valorNota = fila.Cells[1].Value.ToString();

                    double notaNum;
                    if (double.TryParse(valorNota, out notaNum))
                    {
                        estudiante.Asignaturas.Add(new Asignatura
                        {
                            Nombre = nombreAsig,
                            Nota = notaNum
                        });
                    }
                    else
                    {
                        MessageBox.Show($"La nota '{valorNota}' no es válida en la materia '{nombreAsig}'.",
                                        "Error de formato",
                                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    }
                }
            }

            if (estudiante.Asignaturas.Count == 0)
            {
                MessageBox.Show("El estudiante no tiene asignaturas válidas.",
                                "Advertencia",
                                MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // ✅ Si todo está bien, agregar
            DatosCompartidos.Instancia.AgregarEstudiante(estudiante);

            MessageBox.Show("Datos guardados correctamente", "Éxito",
                            MessageBoxButtons.OK, MessageBoxIcon.Information);

            txtCarnet.Clear();
            txtNombre.Clear();
            Notas.Rows.Clear();
        }




        private void Notas_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            Estudiante estudiante = new Estudiante 
            { 
            
            };
        }

        private void Ingreso_Estu_Load(object sender, EventArgs e)
        {

        }
    }
}
