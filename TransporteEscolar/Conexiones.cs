using System;
using System.Collections.Generic;
using System.Text;
using Microsoft.Data.SqlClient;

namespace TransporteEscolar
{
   public class Conexiones
    {
        // Cadena de conexión
        private string cadenaConexion =
            "Server=localhost;" +
            "Database=TransporteEscolar;" +
            "Integrated Security=True;" +
            "TrustServerCertificate=True;";

        // Devuelve la conexión
        public SqlConnection ObtenerConexion()
        {
            return new SqlConnection(cadenaConexion);
        }



        // Comprueba si la conexión funciona
        public bool ProbarConexion(out string mensaje)
        {
            try
            {
                using (SqlConnection conexion = ObtenerConexion())
                {
                    conexion.Open();

                    mensaje = "Conexión exitosa con TransporteEscolar.";
                    return true;
                }
            }
            catch (Exception ex)
            {
                mensaje = "Error de conexión: " + ex.Message;
                return false;
            }
        }


    }

}
