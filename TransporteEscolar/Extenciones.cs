using System;
using System.Collections.Generic;
using System.Text;

namespace TransporteEscolar
{
    public static class Extenciones
    {
        //Calcula la cuota anual de un estudiante multiplicando la cuota mensual por 12.
        public static decimal CalcularCuotaAnual(this Estudiante estudiante)
        {
            if (estudiante == null)
            {
                throw new ArgumentNullException(nameof(estudiante));
            }


            return estudiante.CuotaMensual * 12;
        }

        //Comprueba si un estudiante pago con atraso.
        public static bool TieneAtraso(this Pago pago)
        {

            if (pago == null)
            {
                throw new ArgumentNullException(nameof(pago));
            }

            return pago.Estado == EstadoPago.PagadoConAtraso;
        }

    }
}




    






