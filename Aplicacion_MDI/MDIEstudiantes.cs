using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Aplicacion_MDI
{
    public class Estudiante
    {
        public string Carnet { get; set; }
        public string Nombre { get; set; }
        public List<Asignatura> Asignaturas { get; set; } = new List<Asignatura>();
    }

    public class Asignatura
    {
        public string Nombre { get; set; }
        public double Nota { get; set; }
    }

   
    public class DatosCompartidos
    {
        private static DatosCompartidos _instancia;

        public static DatosCompartidos Instancia
        {
            get
            {
                if (_instancia == null)
                    _instancia = new DatosCompartidos();
                return _instancia;
            }
        }
        public List<Estudiante> Estudiantes { get; set; } = new List<Estudiante>();

        public void AgregarEstudiante(Estudiante estudiante)
        {
            Estudiantes.Add(estudiante);
        }

        public Estudiante BuscarEstudiante(string carnet)
        {
            return Estudiantes.FirstOrDefault(e => e.Carnet == carnet);
        }

        public bool EliminarEstudiante(string carnet)
        {
            var estudiante = BuscarEstudiante(carnet);
            if (estudiante != null)
            {
                Estudiantes.Remove(estudiante);
                return true;
            }
            return false;
        }
    }
}
