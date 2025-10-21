using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Linq.Expressions;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using MySql.Data.MySqlClient;

namespace crud
{
    internal class CAlumnos

    {
        //mostrar alumnos
        public static void mostrarAlumnos(DataGridView dgvTotalAlumnos)
        {
            try
            {

                CConexion objetoConexion = new CConexion();
                MySqlConnection conexion = objetoConexion.establecerConexion();
                string query = "SELECT * FROM alumnos";
                dgvTotalAlumnos.DataSource = null;
                MySqlDataAdapter adapter = new MySqlDataAdapter(query, conexion);
                DataTable dt = new DataTable();
                adapter.Fill(dt);
                dgvTotalAlumnos.DataSource = dt;
                objetoConexion.cerrarConexion();
            }
            catch (Exception ex)
            {
                MessageBox.Show("no se mostraron los datos" + ex.Message);

            }
        }

        //guardar alumnos
        public static void guardarAlumnos(TextBox txtid, TextBox txtnombres, TextBox txtapellidos)
        {
            try
            {
                CConexion objetoConexion = new CConexion();
                MySqlConnection conexion = objetoConexion.establecerConexion();

                string query = "INSERT INTO alumnos(id,nombres,apellidos) VALUES (@txtid, @txtnombres,@txtapellidos)";
                MySqlCommand cmd = new MySqlCommand(query,conexion);

                //asignar parametros
                cmd.Parameters.AddWithValue("@txtid", txtid.Text);
                cmd.Parameters.AddWithValue("@txtnombres", txtnombres.Text);
                cmd.Parameters.AddWithValue("@txtapellidos", txtapellidos.Text);

                //ejecutar
                cmd.ExecuteNonQuery();
                MessageBox.Show("Datos insertados correctamente");
              
            }
            catch (Exception ex)
            {
                MessageBox.Show("No se insertaron los registros" + ex.Message
                    );
            }
        }


        //actualizar alumnos
        public static void actualizarAlumnos(TextBox txtid, TextBox txtnombres,  TextBox txtapellidos)
        {

            try
            {

                // Validar que no estén vacíos
                if (string.IsNullOrWhiteSpace(txtid.Text) ||
                    string.IsNullOrWhiteSpace(txtnombres.Text) ||
                    string.IsNullOrWhiteSpace(txtapellidos.Text))
                {
                    MessageBox.Show("Por favor, completa todos los campos antes de actualizar.");
                    return;
                }
                //objeto de conexion

                CConexion objetoConexion = new CConexion();
                MySqlConnection conexion = objetoConexion.establecerConexion();

                string query = "UPDATE alumnos SET nombres=@nombres, apellidos=@apellidos WHERE  id=@id";

                MySqlCommand cmd = new MySqlCommand(query, conexion);

                cmd.Parameters.AddWithValue("@id", txtid.Text);
                cmd.Parameters.AddWithValue("@nombres", txtnombres.Text);
                cmd.Parameters.AddWithValue("@apellidos", txtapellidos.Text);

                int filasAfectadas = cmd.ExecuteNonQuery();

                if (filasAfectadas > 0)
                {
                    MessageBox.Show("Registro actualizado correctamente");
                }
                else
                {
                    MessageBox.Show("No se encontró el registro para actualizar los datos");
                    objetoConexion.cerrarConexion();
                }
            }catch (Exception ex)
            {
                MessageBox.Show("No se actualizaron los registros: "+ex.Message);
            }

        }

        //seleccionar
      public static void seleccionarRegistros(DataGridView dgvTotalAlumnos, TextBox txtid, TextBox txtnombres, TextBox txtapellidos, DataGridViewCellEventArgs e)
        {
            try
            {
                if (e.RowIndex >= 0)
                {
                    DataGridViewRow fila = dgvTotalAlumnos.Rows[e.RowIndex];
                    //pasar los valores de las celdas a textbox
                    txtid.Text = fila.Cells["id"].Value.ToString();
                    txtnombres.Text = fila.Cells["nombres"].Value.ToString();
                    txtapellidos.Text = fila.Cells["apellidos"].Value.ToString();


                }

            }   
            catch (Exception ex)
            {
                MessageBox.Show("Error al seleccionar los datos"+ex.Message);
            }
       }

        public static void eliminarRegistros(TextBox txtid)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(txtid.Text))
                {
                    MessageBox.Show("Selecciona un registro");
                    return;
                }
                //confirmacion
                DialogResult resultado = MessageBox.Show("Estas seguro de eliminar el registro?", "¿Confirmar eliminación?", MessageBoxButtons.YesNo, MessageBoxIcon.Question);


                if (resultado == DialogResult.No)
                    return;

                //crear conexion

                CConexion objetoConexion = new CConexion();
                MySqlConnection conexion = objetoConexion.establecerConexion();

                string query = "DELETE FROM alumnos WHERE id = @id";

                MySqlCommand cmd = new MySqlCommand(query, conexion);
                cmd.Parameters.AddWithValue("@id", txtid.Text);

                int filasAfectadas = cmd.ExecuteNonQuery();

                if (filasAfectadas > 0)
                {
                    MessageBox.Show("El registro se ha eliminado correctamente");
                }
                else
                {
                    MessageBox.Show("No se ha podido  eliminar el registro ");

                }
                objetoConexion.cerrarConexion();
            } catch(Exception ex)
            {
                MessageBox.Show("Error al eliminar registro: "+ex.Message);
            }
        }


    }

}


