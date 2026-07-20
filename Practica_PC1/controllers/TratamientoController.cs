using Practica_PC1.entities;
using Practica_PC1.controllers;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Practica_PC1.controllers
{
    internal class TratamientoController
    {
      private bool Existe(String codigo)
      {
            List<Paciente> pacientes= PacienteController.ListarTodo() ;
            List<Tratamiento> tratamientos= pacientes.SelectMany(p => p.tratamientos).ToList();
            return tratamientos.Exists(e => e.Codigo.Equals(codigo));
      }
      public bool Registrar(String codigoPaciente, Tratamiento tratamiento)
        {
            if (Existe(tratamiento.Codigo))
            {
                return false;
            }
            List<Paciente> pacientes = PacienteController.ListarTodo();
            Paciente paciente = pacientes.Find(p => p.Dni.Equals(codigoPaciente));
            paciente.tratamientos.Add(tratamiento);
            return true;
            
        }
      public List<Tratamiento> ListarTodo(String codigoPaciente)
        {
            List<Paciente> pacientes = PacienteController.ListarTodo();
            Paciente paciente = pacientes.Find(p=> p.Dni.Equals(codigoPaciente));
            return paciente.tratamientos;

        }


    }
}
