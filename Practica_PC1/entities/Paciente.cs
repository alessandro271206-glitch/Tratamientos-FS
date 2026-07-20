using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Practica_PC1.entities
{
    internal class Paciente
    {
        public String Dni  { get; set; }
        public String  Apellido { get; set; }
        public String Nombre { get; set; }
        public  int Edad { get; set; }
        public String Genero { get; set; }
        public List<Tratamiento> tratamientos { get; set; }

        public Paciente()
        {
            tratamientos = new List<Tratamiento>();
        }
    }
}
