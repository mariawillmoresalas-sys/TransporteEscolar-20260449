using System;
using System.Collections.Generic;
using System.Text;

namespace TransporteEscolar
{

    // validable es una interfaz que define un método Validar() que debe ser implementado por cualquier clase que la implemente.
    // Esto permite que las clases puedan validar sus propios datos de manera consistente.
    public interface Ivalidable
    {
        void Validar();
    }
}
