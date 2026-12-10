using System;
using System.Collections.Generic;
using System.Text;

namespace TransporteEscolar
{
    //Atributo personalizado que indica que una
    //propiedad de una clase debe mostrarse en un reporte.
    [AttributeUsage(AttributeTargets.Property)]
    public class MostrarEnReporteAttribute : Attribute
    {
        public string Nombre { get; }

        public MostrarEnReporteAttribute(string nombre)
        {
            Nombre = nombre;
        }
    }
}
