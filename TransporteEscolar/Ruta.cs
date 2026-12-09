using System;
using System.Collections.Generic;
using System.Text;

namespace TransporteEscolar
{
    public class Ruta
    {
        private string nombre = "";
        public string Nombre
        {
            get
            {
                return nombre;
            }
            set
            {
                if (string.IsNullOrWhiteSpace(value))
                {
                    throw new ArgumentException("El nombre de la ruta no puede estar vacío.");
                }

                nombre = value;
            }
        }
    }
}
