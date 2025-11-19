using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows.Forms;
using System.Windows.Forms.DataVisualization.Charting;

namespace Aplicacion_MDI
{
    public partial class Graficos_estu : Form
    {
        public Graficos_estu()
        {
            InitializeComponent();
        }


        private void Graficos_estu_Load(object sender, EventArgs e)
        {
           
        }



        private void chart1_Click(object sender, EventArgs e)
        {

        }



        public class PromedioEstudiante
        {
            public string Nombre { get; set; }
            public double Promedio { get; set; }
        }

        private void Graficos_estu_Load_1(object sender, EventArgs e)
        {
            chart1.Series.Clear();
            chart1.ChartAreas.Clear();
            chart1.Titles.Clear();
            chart1.Legends.Clear();

            ChartArea area = new ChartArea();
            chart1.ChartAreas.Add(area);

            Series serie = new Series("Promedios");
            serie.ChartType = SeriesChartType.Column;
            serie.IsValueShownAsLabel = true;
      
            chart1.Series.Add(serie);

          
            List<Estudiante> listaEstudiantes = DatosCompartidos.Instancia.Estudiantes;
            if (listaEstudiantes.Count == 0)
            {
                MessageBox.Show("No hay estudiantes guardados aún.");
                return;
            }

            foreach (Estudiante est in listaEstudiantes)
            {
                double suma = 0;
                int cantidad = est.Asignaturas.Count;

                if (cantidad > 0)
                {
                    foreach (Asignatura a in est.Asignaturas)
                    {
                        suma += a.Nota;
                    }

                    double promedio = suma / cantidad;

                    serie.Points.AddXY(est.Nombre, promedio);
                }
            }

            chart1.ChartAreas[0].AxisX.Title = "Estudiantes";
           chart1.ChartAreas[0].AxisY.Title = "Promedio";
            chart1.ChartAreas[0].AxisY.Minimum = 0;
           chart1.ChartAreas[0].AxisY.Maximum = 100;
            chart1.Titles.Add("Promedio de Notas por Estudiante");
        }
    }

}
