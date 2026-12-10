using System;
using System.Collections.Generic;
using System.Text;

namespace TransporteEscolar
{


    public class Estudiante : Persona
    {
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
