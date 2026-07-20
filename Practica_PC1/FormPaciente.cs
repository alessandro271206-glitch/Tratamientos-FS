using Practica_PC1.entities;
using Practica_PC1.controllers;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Practica_PC1
{
    public partial class FormPaciente : Form
    {
        private PacienteController pacienteController = new PacienteController();
        public FormPaciente()
        {
            InitializeComponent();
        }
        public void MostrarEnDataGrid<T>(List<T> lista)
        {
            dgPacientes.DataSource = null;
            if (lista.Count > 0)
            {
                dgPacientes.DataSource = lista;
            }
        }
        private void btnRegistrar_Click(object sender, EventArgs e)
        {
            if (tbApellido.Text == "" || tbNombre.Text == "" || tbDni.Text == "" || tbEdad.Text=="" || cbGenero.Text == "")
            {
                MessageBox.Show("Ingrese todos los campos");
                return;
            }
            Paciente paciente = new Paciente()
            {
                Apellido = tbApellido.Text,
                Nombre = tbNombre.Text,
                Dni = tbDni.Text,
                Edad = int.Parse(tbEdad.Text),
                Genero = cbGenero.Text
            };
            bool registrado = pacienteController.Registrar(paciente);
            if (!registrado)
            {
                MessageBox.Show("Ya existe un pasiente con el mismo numero de dni ingrese otro");
                return;
            }
            MostrarEnDataGrid(PacienteController.ListarTodo());

        }

        private void btnSalir_Click(object sender, EventArgs e)
        {
            this.Close();

        }

        private void btnVerTratamientos_Click(object sender, EventArgs e)
        {
            if (dgPacientes.CurrentRow == null)
            {
                MessageBox.Show("Seleccione un paciente para ver sus tratamientos");
                return;
            }
            String codigoPaciente= dgPacientes.CurrentRow.Cells["Dni"].Value.ToString();
            Form form = new FormTratamientos(codigoPaciente);
            form.Show();
        }

        private void btnPasientesSinTratamientos_Click(object sender, EventArgs e)
        {
            MostrarEnDataGrid(pacienteController.ListaPacientesSinTratamientos());
        }
    }
}
