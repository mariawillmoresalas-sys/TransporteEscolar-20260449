using System;
using System.Collections.Generic;
using System.Text;

namespace TransporteEscolar
{
    public class Pago
    {
        private Estudiante? estudiante = null;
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
         public decimal Monto
        {
            get
            {
                return monto;
            }
            set
            {
                if (value <= 0)
                {
                    throw new ArgumentException("El monto debe ser mayor que cero.");
                }

                monto = value;
            }
         }




        public bool PagoConAtraso { get; set; } = false;

        public DateTime FechaRegistro { get; set; } = DateTime.Now;


        public override string ToString()
        {
            string nombreEstudiante = "Sin estudiante";

            if (Estudiante != null)
            {
                nombreEstudiante = Estudiante.Nombre;
            }

            string estado = "Pagado";

            if (PagoConAtraso)
            {
                estado = "Pagado con atraso";
            }

            return nombreEstudiante + " - " + Mes + " " + Año +
                   " - RD$" + Monto.ToString("N2") + " - " + estado;
        }

    }
           
}
