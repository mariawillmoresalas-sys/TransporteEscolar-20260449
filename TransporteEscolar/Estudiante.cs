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

    }
}
