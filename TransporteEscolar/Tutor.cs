using System;
using System.Collections.Generic;
using System.Text;

namespace TransporteEscolar
{
    public class Tutor : Persona
    {
        private string parentesco="";
        public string Parentesco
        {
            get
            {
                return parentesco;
            }
            set
            {
                if (string.IsNullOrEmpty(value))
                {
                    throw new ArgumentException("El parentesco no puede estar vacío.");
                }
                parentesco = value;
            }
        }

    }
}
