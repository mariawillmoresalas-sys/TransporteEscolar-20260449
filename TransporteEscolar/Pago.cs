using System;
using System.Collections.Generic;
using System.Text;

namespace TransporteEscolar
{
    public class Pago
    {
        private Estudiante? estudiante = null;
        [MostrarEnReporte("Estudiante")]
        public Estudiante? Estudiante
        {
            get
            {
                return estudiante;
            }
            set
            {
                if (value == null)
                {
                    throw new ArgumentException("Debe seleccionar un estudiante.");
                }

                estudiante = value;
            }
        }


        private string mes = "";
        [MostrarEnReporte("Mes")]
        public string Mes

        {
            get
            {
                return mes;
            }
            set
            {
                if (string.IsNullOrWhiteSpace(value))
                {
                    throw new ArgumentException("Debe seleccionar un mes.");
                }

                mes = value;
            }
        }


        private int año = 0;
        [MostrarEnReporte("Año")]
        public int Año
        {
            get
            {


                return año;

            }
            set
            {
                if (value < 2000 || value > DateTime.Now.Year)
                {
                    throw new ArgumentException("El año es inválido.");
                }
                año = value;
            }
        }

        private decimal monto = 0;
        [MostrarEnReporte("Monto")]
        public decimal Monto
        {
            get
            {
                return monto;
            }
            set
            {
                //Comprueba que el monto sea mayor que cero, si no lo es,
                //lanza una excepción personalizada
                if (value <= 0)
                {
                    throw new PagoInvalidoException("El monto debe ser mayor que cero.");
                }

                monto = value;
            }
        }



        //Indica el estado actual de la mensualidad, si está pendiente,
        //pagada o pagada con atraso.

        [MostrarEnReporte("Estado")]
        public EstadoPago Estado { get; set; } = EstadoPago.Pendiente;

        //Indica si el pago se realizó con atraso.
        public DateTime FechaRegistro { get; set; } = DateTime.Now;


        public override string ToString()
        {
            //Determina el nombre del estudiante,
            //si no hay estudiante asignado, se muestra "Sin estudiante"
            string nombreEstudiante = "Sin estudiante";

            if (Estudiante != null)
            {
                nombreEstudiante = Estudiante.Nombre;
            }

            //Determina el texto dependiendo del estado del pago,
            //si está pendiente, pagado o pagado con atraso.
            string estado = Estado switch
            { EstadoPago.Pendiente => "Pendiente",
                EstadoPago.Pagado => "Pagado",
                EstadoPago.PagadoConAtraso => "Pagado con atraso",
                _ => "Desconocido"
            };


            return nombreEstudiante + " - " + Mes + " " + Año +
                   " - RD$" + Monto.ToString("N2") + " - " + estado;
        }

        //Crea un resumen con la informacion de pago,
        //que se puede usar para mostrar en un reporte o en la interfaz de usuario.
        public ResumenPago CrearResumen()
        {
            //Obtiene el nombre del estudiante, si no hay estudiante asignado,
            //se muestra "sin estudiante"
            string nombre ="sin estudiante";

            if (Estudiante != null)
            {
                nombre = Estudiante.Nombre;
            }


            //Devuelve los datos agrupados en un objeto ResumenPago,
            //que es un record que contiene
            return new ResumenPago(
                nombre,
                Mes,
                Año,
                Monto,
                Estado
            );
        }



    }
           
}
