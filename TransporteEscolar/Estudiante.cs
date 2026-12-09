using System;
using System.Collections.Generic;
using System.Text;

namespace TransporteEscolar
{


    public class Estudiante : Persona
    {
        private string curso = "";
        public string Curso
        {

            get
            {
                return curso;
            }
            set
            {
                if (string.IsNullOrWhiteSpace(value))
                {
                    throw new ArgumentException("El curso no puede estar vacío.");
                }
                curso = value;
            }

        }

        private int edad = 0;
        public int Edad
        {
            get
            {
                return edad;
            }
            set
            {
                if (value <= 0)
                {
                    throw new ArgumentException("La edad debe ser mayor que cero.");
                }
                edad = value;
            }




        }
    }
}
