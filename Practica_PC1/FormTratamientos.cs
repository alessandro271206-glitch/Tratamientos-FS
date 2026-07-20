using Practica_PC1.controllers;
using Practica_PC1.entities;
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
    public partial class FormTratamientos : Form
    {
        private TratamientoController tratamientoController = new TratamientoController();

        private string codigoPaciente;
        public FormTratamientos(string codigoPaciente)
        {
            InitializeComponent();
            this.codigoPaciente = codigoPaciente;
            MostrarEnDataGrid(tratamientoController.ListarTodo(codigoPaciente));
        }
        private void MostrarEnDataGrid<T>(List<T> lista)
        {
            dgTratamientos.DataSource = null;
            if (lista.Count > 0)
            {
                dgTratamientos.DataSource = lista;
            }
        }
        private void btnRegistrar_Click(object sender, EventArgs e)
        {
            if(tbCodigo.Text=="" || tbCosto.Text=="" || tbNombreDelTratamiento.Text=="" || cbDuracion.Text=="" || cbEstado.Text == "")
            {
                MessageBox.Show("Ingrese todos los campos");
                return;
            }
            Tratamiento tratamiento = new Tratamiento()
            {
                Codigo = tbCodigo.Text,
                Nombre = tbNombreDelTratamiento.Text,
                Duracion = int.Parse(cbDuracion.Text),
                Costo = double.Parse(tbCosto.Text),
                Estado = cbEstado.Text
            };
            bool registrado = tratamientoController.Registrar(codigoPaciente,tratamiento);
            if (!registrado)
            {
                MessageBox.Show("El código ya existe. Ingrese un código único.");
                return;
            }
            MostrarEnDataGrid(tratamientoController.ListarTodo(codigoPaciente));
        }

        private void btnSalir_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void btnCalcularCostoTotal_Click(object sender, EventArgs e)
        {
           List<Tratamiento> tratamientos = tratamientoController.ListarTodo(codigoPaciente);
            double CostoTotal= tratamientos.Sum(t => t.Costo);
            lblCostoTotal.Text = CostoTotal.ToString();

        }
    }
}
