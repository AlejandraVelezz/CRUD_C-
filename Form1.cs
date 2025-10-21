using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using MySql.Data.MySqlClient;

namespace crud
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        public void prueba_Click(object sender, EventArgs e)
        {
            CConexion objetoConexion = new CConexion();

            objetoConexion.establecerConexion();

        }

        private void Form1_Load(object sender, EventArgs e)
        {
            dgvTotalAlumnos.CellClick += dgvTotalAlumnos_CellClick;
            txtid.ReadOnly = true; // El id no se debe editar


            dgvTotalAlumnos.CellDoubleClick += dgvTotalAlumnos_CellDoubleClick; // 🔹 evento doble clic
        }

        private void btnGuardar_Click(object sender, EventArgs e)
        {
            CConexion conn = new CConexion();

            CAlumnos.guardarAlumnos( txtid, txtnombres, txtapellidos);
           

        }

        //seleccionar al hacer doble click

        private void dgvTotalAlumnos_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            // Llamamos al método que ya tienes en CAlumnos
            CAlumnos.seleccionarRegistros(dgvTotalAlumnos, txtid, txtnombres, txtapellidos, e);
        }

        //mostrar los registros
        private void button1_Click(object sender, EventArgs e)
        {
            CConexion conn = new CConexion();
            CAlumnos.mostrarAlumnos(dgvTotalAlumnos);
        }

        private void btnModificar_Click(object sender, EventArgs e)
        {
            CConexion conexion = new CConexion();
            CAlumnos.actualizarAlumnos(txtid, txtnombres, txtapellidos);
            CAlumnos.mostrarAlumnos(dgvTotalAlumnos);
        }

        private void dgvTotalAlumnos_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            CAlumnos.seleccionarRegistros(dgvTotalAlumnos, txtid, txtnombres, txtapellidos, e);
            

        }

        private void dgvTotalAlumnos_CellClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void btnEliminar_Click(object sender, EventArgs e)
        {
            CAlumnos.eliminarRegistros(txtid);
            CAlumnos.mostrarAlumnos(dgvTotalAlumnos);
        }
    }
}
