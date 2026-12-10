using System;
using System.Collections.Generic;
using System.Text;

namespace TransporteEscolar
{

    // Esta clase representa a un estudiante en el sistema de transporte escolar.
    // Hereda de la clase Persona y implementa la interfaz Ivalidable para asegurar que los datos del estudiante sean válidos.
    public class Estudiante : Persona, Ivalidable, IComparable<Estudiante>
    {
        // Compara dos estudiantes utilizando su nombre.
        public int CompareTo(Estudiante? otro)
        {
            //Compueba que el otro estudiante exista, si no existe,
            //devuelve 1 para indicar que este estudiante es "mayor" que el otro.
            if (otro == null)
            {
                return 1;
            }


            // Compara los nombres de los estudiantes ignorando mayúsculas y minúsculas.
            return string.Compare(
                Nombre,
                otro.Nombre,
                StringComparison.OrdinalIgnoreCase
                );
        }

        public void Validar()
        {
            if (string.IsNullOrWhiteSpace(Nombre))
            {
                throw new ArgumentException("Debe indicar el nombre.");
            }

            if (string.IsNullOrWhiteSpace(Telefono))
            {
                throw new ArgumentException("Debe indicar el teléfono.");
            }

            if (Ruta == null)
            {
                throw new ArgumentException("Debe seleccionar una ruta.");
            }

            if (Tutor == null)
            {
                throw new ArgumentException("Debe registrar un tutor.");
            }

            if (CuotaMensual <= 0)
            {
                throw new ArgumentException("La cuota debe ser mayor que cero.");
            }
        }


        private decimal cuotamensual = 0;
        public decimal CuotaMensual
        {
            get
            {
                return cuotamensual;
            }
            set
            {
                if (value < 0)
                {
                    throw new ArgumentException("La cuota mensual no puede ser negativa.");
                }
                cuotamensual = value;
            }
        }


        public bool Activo { get; set; } = true;

        private Ruta? ruta;
        public Ruta? Ruta
        {
            get
            {
                return ruta;
            }
            set
            {
                if (value == null)
                {
                    throw new ArgumentException("Debe seleccionar una ruta.");
                }

                ruta = value;
            }
        }


        private Tutor? tutor = null;
        public Tutor? Tutor
        {
            get
            {
                return tutor;
            }
            set
            {
                if (value == null)
                {
                    throw new ArgumentException("Debe seleccionar un tutor.");
                }
                tutor = value;
            }
        }





    }
}
