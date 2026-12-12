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

        // Notifica cuando se registra un nuevo pago
        public event EventHandler<PagoRegistradoEventArgs>? PagoRegistrado;





        //Registra un estudiante en el sistema de transporte escolar.
        public void RegistrarEstudiante(Estudiante estudiante)
        {

            // Comprueba que los datos sean correctos
            estudiante.Validar();

            // Comprueba si ya existe otro estudiante con el mismo nombre
            foreach (Estudiante registrado in estudiantes)
            {
                if (string.Equals(
                    registrado.Nombre,
                    estudiante.Nombre,
                    StringComparison.OrdinalIgnoreCase))
                {
                    throw new ArgumentException("El estudiante ya está registrado.");
                }
            }




            // Guarda el estudiante en la lista
            estudiantes.Add(estudiante);

            // Crea su lista de pagos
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
            // Comprueba que la ruta no sea nula
            if (ruta == null)
            {
                throw new ArgumentNullException(nameof(ruta));
            }

            // Comprueba que tenga un nombre
            if (string.IsNullOrWhiteSpace(ruta.Nombre))
            {
                throw new ArgumentException("Debe indicar el nombre de la ruta.");
            }




            // Comprueba si la ruta ya existe
            foreach (Ruta rutaRegistrada in rutas)
            {
                if (string.Equals(
                    rutaRegistrada.Nombre,
                    ruta.Nombre,
                    StringComparison.OrdinalIgnoreCase))
                {
                    throw new ArgumentException("Esta ruta ya está registrada.");
                }
            }





            // Guarda la ruta en la lista
            rutas.Add(ruta);
        }







        //Registra un pago para un estudiante. Lanza una excepción si el pago es inválido.
        public void RegistrarPago( Pago pago)
        {
            if (pago == null)
            {
                throw new PagoInvalidoException("El pago no es válido.");
            }

            // Comprueba que tenga un estudiante asignado
            if (pago.Estudiante == null)
            {
                throw new PagoInvalidoException("Debe seleccionar un estudiante.");
            }

            // Comprueba que el estudiante esté registrado
            if (!pagosPorEstudiante.ContainsKey(pago.Estudiante))
            {
                throw new PagoInvalidoException("El estudiante no está registrado.");
            }

            // Guarda el pago del estudiante
            pagosPorEstudiante[pago.Estudiante].Add(pago);

            // Notifica que el pago fue registrado
            PagoRegistrado?.Invoke(
                this,
                new PagoRegistradoEventArgs(pago)
            );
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





