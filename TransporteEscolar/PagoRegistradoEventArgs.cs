using System;
using System.Collections.Generic;
using System.Text;

namespace TransporteEscolar
{
    //Clase que representa los argumentos del evento de pago registrado.
    public class PagoRegistradoEventArgs: EventArgs
    {
        //Propiedad que contiene el pago registrado.
        public Pago Pago { get; }
        //Constructor que inicializa la propiedad Pago con el pago registrado.
        public PagoRegistradoEventArgs(Pago pago)
        {
            //Asigna el pago registrado a la propiedad Pago.    
            Pago = pago;
        }
    
    }
}
