using System;
using System.Collections.Generic;
using System.Text;
using System.Web;

namespace TransporteEscolar
{
    public abstract class Persona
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
                    throw new ArgumentException("El nombre no puede estar vacío.");
                }

                nombre = value;
            }
        }

        private string telefono = "";
        public string Telefono
        {
            get
            {
                return telefono;
            }
            set
            {
                if (string.IsNullOrWhiteSpace(value))
                {
                    throw new ArgumentException("El teléfono no puede estar vacío.");
                }

                telefono = value;
            }
        }

        private string direccion = "";
        public string Direccion
        {
            get
            {
                return direccion;
            }
            set
            {
                if (string.IsNullOrWhiteSpace(value))
                {
                    throw new ArgumentException("La direccion no puede estar vacía.");
                }

                direccion = value;
            }
        }

        private string cedula = ""; 
        public string Cedula
        {
            get
            {
                return cedula;
            }
            set
            {
                if (string.IsNullOrWhiteSpace(value))
                {
                    throw new ArgumentException("La cedula no puede estar vacía.");
                }

                cedula = value;
            }
        }


    }
}
