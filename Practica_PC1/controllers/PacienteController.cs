using Practica_PC1.entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Practica_PC1.controllers
{
    internal class PacienteController
    {
        private static List<Paciente> pacientes= new List<Paciente>();
        private bool Existe(String codigoPaciente)
        {

            return pacientes.Exists(e => e.Dni.Equals(codigoPaciente));

        }

        public bool Registrar(Paciente paciente)
        {
            if (Existe(paciente.Dni))
            {
                return false;
            }
            else
            {
                pacientes.Add(paciente);
                return true;
            }
        }
        public static List<Paciente> ListarTodo()
        {
            return pacientes;
        }
        public List<Paciente> ListaPacientesSinTratamientos()
       
        {

            return pacientes.Where(p => p.tratamientos == null || p.tratamientos.Count == 0).ToList();




            
        }
    }
}
