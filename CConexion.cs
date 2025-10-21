using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Policy;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using MySql.Data.MySqlClient;

namespace crud
{
    internal class CConexion
    {
        MySqlConnection conex = new MySqlConnection();

        static string servidor = "localhost";
        static string bd = "escuela";
        static string usuario = "root";
        static string password = "";
        static string port = "3306";

        //cadena de conexion
        string cadenaConexion = $"Server={servidor};Port={port};Database={bd};User Id={usuario};Password={password};";


        //metodo para establecer la conexion
        public MySqlConnection establecerConexion()
        {
            try
            {
               conex = new MySqlConnection(cadenaConexion);
                conex.Open();
             //   MessageBox.Show("Se conecto ala base de datos");
            } catch (Exception ex) {
                MessageBox.Show("No se conectó a la Base de Datos"+ ex.Message);
            }
            return conex;
        }

        public void cerrarConexion()
        {

            if(conex.State == System.Data.ConnectionState.Open)
            {
                conex.Close();
            }
        }
    }
}
