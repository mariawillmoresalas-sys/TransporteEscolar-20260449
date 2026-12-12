using System;
using System.Collections.Generic;
using System.Configuration;
using System.Diagnostics.Eventing.Reader;
using System.Globalization;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;

namespace TransporteEscolar
{
    public class GeneradorReporte
    {

        public string GenerarReporte(List<Pago> pagos)
        {
            // Permite construir el reporte por partes
            StringBuilder reporte = new StringBuilder();

            // Establece el formato dominicano
            CultureInfo cultura = new CultureInfo("es-DO");

            // Agrega el titulo del reporte
            reporte.AppendLine("REPORTE DE PAGOS");
            reporte.AppendLine("----------------------------");

            // Comprueba si existen pagos
            if (pagos.Count == 0)
            {
                return "No hay pagos registrados.";
            }

            // Obtiene las propiedades de la clase Pago
            PropertyInfo[] propiedades = typeof(Pago).GetProperties();

            // Recorre todos los pagos
            foreach (Pago pago in pagos)
            {
                // Recorre las propiedades de cada pago
                foreach (PropertyInfo propiedad in propiedades)
                {
                    // Busca si la propiedad tiene nuestro atributo
                    MostrarEnReporteAttribute atributo =
                        propiedad.GetCustomAttribute<MostrarEnReporteAttribute>();

                    // Comprueba si tiene la etiqueta
                    if (atributo != null)
                    {
                        object valor = propiedad.GetValue(pago);

                        string texto = "";

                        // Obtiene el nombre del estudiante
                        if (valor is Estudiante estudiante)
                        {
                            texto = estudiante.Nombre;
                        }
                        // Da formato al monto del pago
                        else if (valor is decimal monto)
                        {
                            // Muestra el monto en pesos dominicanos
                            texto = "RD$" + monto.ToString("N2", cultura);
                        }
                        // Comprueba si no hay información
                        else if (valor == null)
                        {
                            texto = "Sin información";
                        }
                        else
                        {
                            texto = valor.ToString();
                        }

                        // Agrega el dato al reporte
                        reporte.AppendLine(atributo.Nombre + ": " + texto);
                    }
                }

                reporte.AppendLine("----------------------------");
            }

            // Devuelve el reporte completo
            return reporte.ToString();
        }

        // Exporta el reporte sin bloquear la ventana
        public async Task ExportarReporteAsync(
            List<Pago> pagos,
            string rutaArchivo,
            IProgress<int> progreso)
        {
            // Genera el contenido del reporte
            string contenido = GenerarReporte(pagos);

            // Divide el reporte en líneas
            string[] lineas = contenido.Split(
                new[] { Environment.NewLine },
                StringSplitOptions.None
            );

            // Crea el archivo de texto
            using (StreamWriter escritor = new StreamWriter(rutaArchivo))
            {
                // Recorre cada línea del reporte
                for (int i = 0; i < lineas.Length; i++)
                {
                    // Escribe cada línea de forma asíncrona
                    await escritor.WriteLineAsync(lineas[i]);

                    // Actualiza la barra de progreso
                    progreso.Report((i + 1) * 100 / lineas.Length);
                }
            }
        }
    }
}