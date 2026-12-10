using System;
using System.Collections.Generic;
using System.Text;

namespace TransporteEscolar
{
    // Esta clase representa una excepción personalizada que se lanza cuando se detecta
    // un pago inválido en el sistema de transporte escolar.
    public class PagoInvalidoException : Exception
    {
        public PagoInvalidoException(string message) : base(message)
        {
        }
    }
}
