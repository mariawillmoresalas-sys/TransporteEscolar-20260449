using System;
using System.Collections.Generic;
using System.Text;

namespace TransporteEscolar
{
    // Esta clase representa un resumen de pago para
    // un estudiante en el sistema de transporte escolar.
    public record ResumenPago(
        string NombreEstudiante,
        string Mes,
        int Año,
        decimal Monto,
        EstadoPago Estado
    );

}
