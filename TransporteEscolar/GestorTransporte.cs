using System;
using System.CodeDom;
using System.Collections.Generic;
using System.Security.Cryptography.X509Certificates;
using System.Text;

namespace TransporteEscolar
{
    public class GestorTransporte
    {
        //Lista de estudiantes que utiliza el servicio de transporte escolar.
        private List<Estudiante> estudiantes = new List<Estudiante>();

        //Las rutas disponibles para el transporte escolar.
        private List<Ruta> rutas = new List<Ruta>();

        //Diccionario que guarda los pagos por estudiante.
        private Dictionary<Estudiante, List<Pago>> pagosPorEstudiante =
            new Dictionary<Estudiante, List<Pago>>();


        //Registra un estudiante en el sistema de transporte escolar.
        public void RegistrarEstudiante(Estudiante estudiante)
        {

            estudiante.Validar();

            if (!estudiantes.Contains(estudiante))
            {
                estudiantes.Add(estudiante);

                throw new ArgumentException("El estudiante ya está registrado.");
            }

            estudiantes.Add(estudiante);

            pagosPorEstudiante.Add(estudiante, new List<Pago>());

        }

        //Busca un estudiante por su nombre. Devuelve null si no se encuentra.
        public Estudiante? BuscarEstudiante(string nombre)
        {
            foreach (Estudiante estudiante in estudiantes)
            {
                if (string.Equals(estudiante.Nombre, nombre,
                    StringComparison.OrdinalIgnoreCase))
                {
                    return estudiante;
                }
            }
            return null;
        }

        //Registra una ruta en el sistema de transporte escolar.
        public void RegistrarRuta(Ruta ruta)

        {
            rutas.Add(ruta);
        }

        //Registra un pago para un estudiante. Lanza una excepción si el pago es inválido.
        public void RegistrarPago(Estudiante estudiante, Pago pago)
        {
            if (pago == null || pago.Estudiante == null)
            {
                throw new PagoInvalidoException("Debe seleccionar un estudiante.");
            }

            if (!pagosPorEstudiante.ContainsKey(pago.Estudiante))
            {
                throw new PagoInvalidoException("El estudiante no está registrado.");
            }

            pagosPorEstudiante[pago.Estudiante].Add(pago);
        }

        //Devuelve todos los pagos registrados en el sistema.
        public List<Pago> ObtenerTodosLosPagos()
        {
            List<Pago> resultado = new List<Pago>();

            // Recorre el diccionario
            foreach (KeyValuePair<Estudiante, List<Pago>> registro in pagosPorEstudiante)
            {
                // Recorre los pagos de cada estudiante
                foreach (Pago pago in registro.Value)
                {
                    resultado.Add(pago);
                }
            }

            return resultado;
        }

        // Devuelve los estudiantes registrados
        public List<Estudiante> ObtenerEstudiantes()
        {
            return new List<Estudiante>(estudiantes);
        }

        // Devuelve las rutas disponibles
        public List<Ruta> ObtenerRutas()
        {
            return new List<Ruta>(rutas);
        }

        // Filtra los estudiantes según una condición proporcionada como parámetro.
        // Filtra los estudiantes según una condición
        public List<Estudiante> FiltrarEstudiantes(Func<Estudiante, bool> condicion)
        {
            // Crea una lista para guardar los resultados
            List<Estudiante> resultado = new List<Estudiante>();

            // Recorre todos los estudiantes registrados
            foreach (Estudiante estudiante in estudiantes)
            {
                // Comprueba si cumple la condición
                if (condicion(estudiante))
                {
                    resultado.Add(estudiante);
                }
            }

            // Devuelve la lista, aunque esté vacía
            return resultado;
        }


        public string GenerarReportePagos()

        {
            GeneradorReporte generador = new GeneradorReporte();

            return generador.GenerarReporte(ObtenerTodosLosPagos());
        }





        
    }
}





