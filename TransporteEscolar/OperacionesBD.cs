using Microsoft.Data.SqlClient;
using System;
using System.Collections.Generic;
using System.Data;
using System.Text;

namespace TransporteEscolar
{
    public class OperacionesBD
    {
        private Conexiones conexiones = new Conexiones();

        // Guarda un estudiante, su tutor y su ruta
        public void GuardarEstudiante(Estudiante estudiante)
        {
            if (estudiante == null || estudiante.Tutor == null ||
                estudiante.Ruta == null)
            {
                throw new Exception("Faltan datos del estudiante.");
            }

            using (SqlConnection cn = conexiones.ObtenerConexion())
            {
                cn.Open();

                SqlTransaction transaccion = cn.BeginTransaction();

                try
                {
                    // Comprueba si el estudiante ya existe
                    string consulta = "SELECT COUNT(*) FROM Estudiante WHERE Nombre = @Nombre";

                    SqlCommand buscar = new SqlCommand(consulta, cn, transaccion);

                    buscar.Parameters.Add("@Nombre", SqlDbType.VarChar, 100)
                        .Value = estudiante.Nombre;

                    int existe = (int)buscar.ExecuteScalar();

                    if (existe > 0)
                    {
                        throw new Exception("El estudiante ya existe en la base de datos.");
                    }

                    // Busca la ruta
                    string consultaRuta = "SELECT IdRuta FROM Ruta WHERE Nombre = @Nombre";

                    SqlCommand buscarRuta = new SqlCommand(
                        consultaRuta, cn, transaccion);

                    buscarRuta.Parameters.Add("@Nombre", SqlDbType.VarChar, 100)
                        .Value = estudiante.Ruta.Nombre;

                    object resultadoRuta = buscarRuta.ExecuteScalar();

                    int idRuta;

                    if (resultadoRuta == null)
                    {
                        // Registra la ruta si no existe
                        string insertarRuta =
                            "INSERT INTO Ruta (Nombre) VALUES (@Nombre); " +
                            "SELECT CAST(SCOPE_IDENTITY() AS INT);";

                        SqlCommand cmdRuta = new SqlCommand(
                            insertarRuta, cn, transaccion);

                        cmdRuta.Parameters.Add("@Nombre", SqlDbType.VarChar, 100)
                            .Value = estudiante.Ruta.Nombre;

                        idRuta = (int)cmdRuta.ExecuteScalar();
                    }
                    else
                    {
                        idRuta = Convert.ToInt32(resultadoRuta);
                    }

                    // Guarda el tutor
                    string insertarTutor =
                        "INSERT INTO Tutor (Nombre, Telefono, Direccion, Parentesco) " +
                        "VALUES (@Nombre, @Telefono, @Direccion, @Parentesco); " +
                        "SELECT CAST(SCOPE_IDENTITY() AS INT);";

                    SqlCommand cmdTutor = new SqlCommand(
                        insertarTutor, cn, transaccion);

                    cmdTutor.Parameters.Add("@Nombre", SqlDbType.VarChar, 100)
                        .Value = estudiante.Tutor.Nombre;

                    cmdTutor.Parameters.Add("@Telefono", SqlDbType.VarChar, 20)
                        .Value = estudiante.Tutor.Telefono;

                    cmdTutor.Parameters.Add("@Direccion", SqlDbType.VarChar, 200)
                        .Value = estudiante.Tutor.Direccion;

                    cmdTutor.Parameters.Add("@Parentesco", SqlDbType.VarChar, 40)
                        .Value = estudiante.Tutor.Parentesco;

                    int idTutor = (int)cmdTutor.ExecuteScalar();

                    // Guarda el estudiante
                    string insertarEstudiante =
                        "INSERT INTO Estudiante " +
                        "(Nombre, Direccion, Telefono, CuotaMensual, Activo, IdRuta, IdTutor) " +
                        "VALUES " +
                        "(@Nombre, @Direccion, @Telefono, @Cuota, @Activo, @IdRuta, @IdTutor)";

                    SqlCommand cmdEstudiante = new SqlCommand(
                        insertarEstudiante, cn, transaccion);

                    cmdEstudiante.Parameters.Add("@Nombre", SqlDbType.VarChar, 100)
                        .Value = estudiante.Nombre;

                    cmdEstudiante.Parameters.Add("@Direccion", SqlDbType.VarChar, 200)
                        .Value = estudiante.Direccion;

                    cmdEstudiante.Parameters.Add("@Telefono", SqlDbType.VarChar, 20)
                        .Value = estudiante.Telefono;

                    SqlParameter cuota = cmdEstudiante.Parameters.Add(
                        "@Cuota", SqlDbType.Decimal);

                    
                    cuota.Precision = 10;
                    cuota.Scale = 2;
                    cuota.Value = estudiante.CuotaMensual;

                    cmdEstudiante.Parameters.Add("@Activo", SqlDbType.Bit)
                        .Value = estudiante.Activo;

                    cmdEstudiante.Parameters.Add("@IdRuta", SqlDbType.Int)
                        .Value = idRuta;

                    cmdEstudiante.Parameters.Add("@IdTutor", SqlDbType.Int)
                        .Value = idTutor;

                    cmdEstudiante.ExecuteNonQuery();

                    // Confirma todos los registros
                    transaccion.Commit();
                }
                catch
                {
                    transaccion.Rollback();
                    throw;
                }
            }
        }




        // Guarda un pago en SQL Server
        public void GuardarPago(Pago pago)
        {
            // Comprueba que exista el pago
            if (pago == null || pago.Estudiante == null)
            {
                throw new Exception("Debe seleccionar un estudiante.");
            }

            using (SqlConnection cn = conexiones.ObtenerConexion())
            {
                cn.Open();

                // Busca el estudiante en la base de datos
                string consulta =
                    "SELECT IdEstudiante FROM Estudiante " +
                    "WHERE Nombre = @Nombre AND Telefono = @Telefono";

                using (SqlCommand buscar = new SqlCommand(consulta, cn))
                {
                    buscar.Parameters.Add("@Nombre", SqlDbType.VarChar, 100)
                        .Value = pago.Estudiante.Nombre;

                    buscar.Parameters.Add("@Telefono", SqlDbType.VarChar, 20)
                        .Value = pago.Estudiante.Telefono;

                    object resultado = buscar.ExecuteScalar();

                    if (resultado == null)
                    {
                        throw new Exception(
                            "El estudiante no existe en la base de datos.");
                    }

                    int idEstudiante = Convert.ToInt32(resultado);

                    // Inserta el pago
                    string insertar =
                     "INSERT INTO Pago " +
                      "(IdEstudiante, Mes, Anio, Monto, Estado) " +
                         "VALUES (@IdEstudiante, @Mes, @Anio, @Monto, @Estado)";

                    using (SqlCommand guardar = new SqlCommand(insertar, cn))
                    {
                        guardar.Parameters.Add("@IdEstudiante", SqlDbType.Int)
                            .Value = idEstudiante;

                        guardar.Parameters.Add("@Mes", SqlDbType.VarChar, 20)
                            .Value = pago.Mes;

                        guardar.Parameters.Add("@Anio", SqlDbType.Int)
                            .Value = pago.Año;

                        SqlParameter monto = guardar.Parameters.Add(
                            "@Monto", SqlDbType.Decimal);

                        monto.Precision = 10;
                        monto.Scale = 2;
                        monto.Value = pago.Monto;

                        guardar.Parameters.Add("@Estado", SqlDbType.VarChar, 30)
                            .Value = pago.Estado.ToString();

                        guardar.ExecuteNonQuery();
                    }
                }
            }
        }





        // Consulta los estudiantes guardados en SQL Server
        public List<Estudiante> ObtenerEstudiantes()
        {
            List<Estudiante> lista = new List<Estudiante>();

            using (SqlConnection cn = conexiones.ObtenerConexion())
            {
                cn.Open();

                string consulta =
                    "SELECT e.Nombre AS NombreEstudiante, " +
                    "e.Direccion AS DireccionEstudiante, " +
                    "e.Telefono AS TelefonoEstudiante, " +
                    "e.CuotaMensual, e.Activo, " +
                    "r.Nombre AS NombreRuta, " +
                    "t.Nombre AS NombreTutor, " +
                    "t.Telefono AS TelefonoTutor, " +
                    "t.Direccion AS DireccionTutor, " +
                    "t.Parentesco " +
                    "FROM Estudiante e " +
                    "INNER JOIN Ruta r ON e.IdRuta = r.IdRuta " +
                    "INNER JOIN Tutor t ON e.IdTutor = t.IdTutor " +
                    "ORDER BY e.Nombre";

                using (SqlCommand comando = new SqlCommand(consulta, cn))
                using (SqlDataReader lector = comando.ExecuteReader())
                {
                    while (lector.Read())
                    {
                        // Recupera la ruta
                        Ruta ruta = new Ruta();
                        ruta.Nombre = lector["NombreRuta"].ToString();

                        // Recupera el tutor
                        Tutor tutor = new Tutor();
                        tutor.Nombre = lector["NombreTutor"].ToString();
                        tutor.Telefono = lector["TelefonoTutor"].ToString();
                        tutor.Direccion = lector["DireccionTutor"].ToString();
                        tutor.Parentesco = lector["Parentesco"].ToString();

                        // Recupera el estudiante
                        Estudiante estudiante = new Estudiante();

                        estudiante.Nombre = lector["NombreEstudiante"].ToString();
                        estudiante.Direccion = lector["DireccionEstudiante"].ToString();
                        estudiante.Telefono = lector["TelefonoEstudiante"].ToString();
                        estudiante.CuotaMensual = Convert.ToDecimal(lector["CuotaMensual"]);
                        estudiante.Activo = Convert.ToBoolean(lector["Activo"]);
                        estudiante.Ruta = ruta;
                        estudiante.Tutor = tutor;

                        lista.Add(estudiante);
                    }
                }
            }

            return lista;
        }




        // Consulta las rutas guardadas en SQL Server
        public DataTable ObtenerRutasDesdeBD()
        {
            DataTable tabla = new DataTable();

            using (SqlConnection cn = conexiones.ObtenerConexion())
            {
                cn.Open();

                // Consulta únicamente la tabla Ruta
                string consulta =
                    "SELECT IdRuta, Nombre " +
                    "FROM Ruta " +
                    "ORDER BY Nombre";

                using (SqlDataAdapter adaptador =
                    new SqlDataAdapter(consulta, cn))
                {
                    adaptador.Fill(tabla);
                }
            }

            return tabla;
        }







        // Consulta los pagos guardados en SQL Server
        public DataTable ObtenerPagosDesdeBD()
        {
            DataTable tabla = new DataTable();

            using (SqlConnection cn = conexiones.ObtenerConexion())
            {
                cn.Open();

                string consulta =
                    "SELECT p.IdPago, " +
                    "e.Nombre AS Estudiante, " +
                    "p.Mes, " +
                    "p.Anio AS Año, " +
                    "p.Monto, " +
                    "p.Estado " +
                    "FROM Pago p " +
                    "INNER JOIN Estudiante e " +
                    "ON p.IdEstudiante = e.IdEstudiante " +
                    "ORDER BY p.Anio DESC, p.IdPago DESC";

                using (SqlDataAdapter adaptador =
                    new SqlDataAdapter(consulta, cn))
                {
                    adaptador.Fill(tabla);
                }
            }

            return tabla;
        }





        // Obtiene todos los pagos de SQL Server para generar reportes
        public List<Pago> ObtenerPagosParaReporte()
        {
            List<Pago> lista = new List<Pago>();

            using (SqlConnection cn = conexiones.ObtenerConexion())
            {
                cn.Open();

                string consulta =
                    "SELECT p.Mes, p.Anio, p.Monto, p.Estado, " +
                    "e.Nombre AS NombreEstudiante, " +
                    "e.Telefono AS TelefonoEstudiante " +
                    "FROM Pago p " +
                    "INNER JOIN Estudiante e " +
                    "ON p.IdEstudiante = e.IdEstudiante";

                using (SqlCommand comando = new SqlCommand(consulta, cn))
                using (SqlDataReader lector = comando.ExecuteReader())
                {
                    while (lector.Read())
                    {
                        // Recupera los datos del estudiante
                        Estudiante estudiante = new Estudiante();

                        estudiante.Nombre =
                            lector["NombreEstudiante"].ToString();

                        estudiante.Telefono =
                            lector["TelefonoEstudiante"].ToString();

                        // Recupera los datos del pago
                        Pago pago = new Pago();

                        pago.Estudiante = estudiante;
                        pago.Mes = lector["Mes"].ToString();
                        pago.Año = Convert.ToInt32(lector["Anio"]);
                        pago.Monto = Convert.ToDecimal(lector["Monto"]);

                        pago.Estado = (EstadoPago)Enum.Parse(
                            typeof(EstadoPago),
                            lector["Estado"].ToString()
                        );

                        // Agrega el pago a la lista
                        lista.Add(pago);
                    }
                }
            }

            return lista;
        }



        // Obtiene el resumen de pagos desde SQL Server
        public DataTable ObtenerResumenPagosDesdeBD()
        {
            DataTable tabla = new DataTable();

            using (SqlConnection cn = conexiones.ObtenerConexion())
            {
                cn.Open();

                string consulta =
                    "SELECT " +
                    "COUNT(*) AS TotalPagos, " +
                    "SUM(CASE WHEN Estado = 'Pagado' THEN 1 ELSE 0 END) AS Pagados, " +
                    "SUM(CASE WHEN Estado = 'PagadoConAtraso' THEN 1 ELSE 0 END) AS Atrasados, " +
                    "SUM(CASE WHEN Estado = 'Pendiente' THEN 1 ELSE 0 END) AS Pendientes, " +
                    "ISNULL(SUM(CASE WHEN Estado IN ('Pagado', 'PagadoConAtraso') " +
                    "THEN Monto ELSE 0 END), 0) AS TotalRecaudado " +
                    "FROM Pago";

                using (SqlCommand comando = new SqlCommand(consulta, cn))
                using (SqlDataReader lector = comando.ExecuteReader())
                {
                    if (lector.Read())
                    {
                        tabla.Columns.Add("Indicador");
                        tabla.Columns.Add("Resultado");

                        tabla.Rows.Add("Total de pagos registrados",
                            lector["TotalPagos"].ToString());

                        tabla.Rows.Add("Pagos realizados",
                            lector["Pagados"].ToString());

                        tabla.Rows.Add("Pagos con atraso",
                            lector["Atrasados"].ToString());

                        tabla.Rows.Add("Pagos pendientes",
                            lector["Pendientes"].ToString());

                        decimal total = Convert.ToDecimal(
                            lector["TotalRecaudado"]);

                        tabla.Rows.Add("Total recaudado",
                            "RD$ " + total.ToString("N2"));
                    }
                }
            }

            return tabla;
        }


    }
}
