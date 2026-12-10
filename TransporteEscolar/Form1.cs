using System.Numerics;
using System.Threading.Tasks;

namespace TransporteEscolar
{
    public partial class Form1 : Form
    {
        // Gestiona los registros del sistema
        private GestorTransporte gestor = new GestorTransporte();



        public Form1()
        {
            InitializeComponent();
        }

        private void btnRegistrarPago_Click(object sender, EventArgs e)
        {
            //Intenta registrar y validar el pago ingresado por el usuario. Si el monto es inválido
            //se lanza una excepción personalizada.
            try
            {
                Pago pago = new Pago();

                pago.Monto = Convert.ToDecimal(txtMonto.Text);

                MessageBox.Show("Monto registrado correctamente.");

            }

            catch (PagoInvalidoException ex)
            {
                //Captura errores de pago inválido y muestra un mensaje de error al usuario.
                MessageBox.Show(ex.Message, "Pago inválido");

            }
            catch (FormatException)
            {
                //Cuando se escribe un Monto que no es numerico.
                MessageBox.Show("Por favor, ingrese un monto válido.");
            }
        }


        // Crea el generador de reportes
        private GeneradorReporte generadorReporte = new GeneradorReporte();

        private async void btnExportarReporte_Click(object sender, EventArgs e)
        {

            using (SaveFileDialog guardar = new SaveFileDialog())
            {
                guardar.Filter = "Archivo de texto (*.txt)|*.txt";
                guardar.FileName = "ReportePagos.txt";

                if (guardar.ShowDialog() != DialogResult.OK)
                {
                    return;
                }

                // Reinicia la barra de progreso
                prgReportes.Value = 0;

                // Permite actualizar la barra
                IProgress<int> progreso = new Progress<int>(
                    porcentaje => prgReportes.Value = porcentaje
                );

                try
                {
                    // Desactiva el botón durante la exportación
                    btnExportarReporte.Enabled = false;

                    await generadorReporte.ExportarReporteAsync(
                     gestor.ObtenerTodosLosPagos(),
                      guardar.FileName,
                      progreso
                    );




                    MessageBox.Show("Reporte exportado correctamente.");
                }
                catch (IOException ex)
                {
                    MessageBox.Show("Error al guardar: " + ex.Message);
                }
                finally
                {
                    // Reactiva el botón
                    btnExportarReporte.Enabled = true;
                }
            }
        }

        private void btnGuardar_Click(object sender, EventArgs e)
        {
            try
            {
                // Comprueba que se haya escrito una ruta
                string nombreRuta = cmbSeleccionarRuta.Text.Trim();

                if (string.IsNullOrWhiteSpace(nombreRuta))
                {
                    throw new ArgumentException("Debe seleccionar una ruta.");
                }

                // Busca si la ruta ya está registrada
                Ruta rutaSeleccionada = null;

                foreach (Ruta ruta in gestor.ObtenerRutas())
                {
                    if (string.Equals(ruta.Nombre, nombreRuta,
                        StringComparison.OrdinalIgnoreCase))
                    {
                        rutaSeleccionada = ruta;
                        break;
                    }
                }

                // Registra la ruta si todavía no existe
                if (rutaSeleccionada == null)
                {
                    rutaSeleccionada = new Ruta();
                    rutaSeleccionada.Nombre = nombreRuta;
                    gestor.RegistrarRuta(rutaSeleccionada);
                }

                // Comprueba los datos del responsable
                if (string.IsNullOrWhiteSpace(txtTutor.Text) ||
                    string.IsNullOrWhiteSpace(txtCelular.Text) ||
                    string.IsNullOrWhiteSpace(cmbParentesco.Text))
                {
                    throw new ArgumentException("Complete los datos del responsable.");
                }

                // Crea el responsable del estudiante
                Tutor tutor = new Tutor();

                tutor.Nombre = txtTutor.Text.Trim();
                tutor.Telefono = txtCelular.Text.Trim();
                tutor.Direccion = txtDireccion.Text.Trim();
                tutor.Parentesco = cmbParentesco.Text;

                // Crea el estudiante con sus datos
                Estudiante estudiante = new Estudiante();

                estudiante.Nombre = txtNombreCompleto.Text.Trim();
                estudiante.Direccion = txtDireccion.Text.Trim();
                estudiante.Telefono = txtTelefono.Text.Trim();
                estudiante.CuotaMensual = numCuotaMensual.Value;
                estudiante.Activo = ckbEstudianteActivo.Checked;
                estudiante.Ruta = rutaSeleccionada;
                estudiante.Tutor = tutor;

                // Guarda el estudiante en el gestor
                gestor.RegistrarEstudiante(estudiante);

                // Agrega el estudiante al ComboBox de pagos
                cmbEstudiante.DisplayMember = "Nombre";
                cmbEstudiante.Items.Add(estudiante);

                MessageBox.Show(
                    "Estudiante registrado correctamente.",
                    "Registro exitoso"
                );
            }
            catch (Exception ex)
            {
                // Muestra los errores sin cerrar el programa
                MessageBox.Show(ex.Message, "Error de registro");
            }
        }
    }
}

