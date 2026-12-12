using System.Numerics;
using System.Threading.Tasks;
using System.Linq;
using System.Data;
using Microsoft.Data.SqlClient;
using System.Drawing;

namespace TransporteEscolar
{
    public partial class Form1 : Form
    {
        // Gestiona los registros del sistema
        private GestorTransporte gestor = new GestorTransporte();


        // Permite guardar los datos en SQL Server
        private OperacionesBD operacionesBD = new OperacionesBD();



        public Form1()
        {
            InitializeComponent();


            // Conecta los dos métodos al evento de pago registrado
            gestor.PagoRegistrado += MostrarConfirmacionPago;
            gestor.PagoRegistrado += AgregarPagoALista;


            // Muestra los dos apartados al iniciar el programa
            grpRegistro.Visible = true;
            grpControl.Visible = true;
            btnExportarReporte.Visible = true;

            // Oculta los controles de reportes al iniciar

            prgReportes.Visible = false;


            cmbMes.Items.Clear();

            cmbMes.Items.AddRange(new string[]
            {
                "Enero",
               "Febrero",
                "Marzo",
               "Abril",
                "Mayo",
                "Junio",
                "Julio",
                "Agosto",
               "Septiembre",
                "Octubre",
               "Noviembre",
                "Diciembre"
            });

            // Evita que el usuario escriba meses incorrectos
            cmbMes.DropDownStyle = ComboBoxStyle.DropDownList;


            // Carga los estudiantes existentes al iniciar
            CargarEstudiantesDesdeBD();


            // Agrega las opciones de parentesco
            cmbParentesco.Items.Clear();


            // Agrega las rutas disponibles
            cmbSeleccionarRuta.Items.Clear();

            cmbSeleccionarRuta.Items.AddRange(new object[]
            {
               "Higüey",
               "Verón",
             "Punta Cana",
              "Bávaro",
              "La Romana"
            });

            // Permite seleccionar una ruta sin escribirla
            cmbSeleccionarRuta.DropDownStyle =
                ComboBoxStyle.DropDownList;

            // Inicia sin ninguna ruta seleccionada
            cmbSeleccionarRuta.SelectedIndex = -1;

            cmbParentesco.Items.AddRange(new string[]
            {
                 "Madre",
                 "Padre",
                 "Hermano",
                 "Hermana",
                  "Tío",
                  "Tía",
                  "Abuelo",
                  "Abuela",
                  "Tutor legal",
                  "Otro familiar"
            });

            // Permite seleccionar, pero no escribir
            cmbParentesco.DropDownStyle = ComboBoxStyle.DropDownList;

            // Inicia sin ninguna opción seleccionada
            cmbParentesco.SelectedIndex = -1;



            // Coloca la tabla directamente dentro del formulario
            if (dgvListado.Parent != this)
            {
                dgvListado.Parent.Controls.Remove(dgvListado);
                this.Controls.Add(dgvListado);
            }

            // Calcula el espacio que ocupan los dos GroupBox
            System.Drawing.Rectangle area =
                System.Drawing.Rectangle.Union(
                    grpRegistro.Bounds,
                    grpControl.Bounds
                );

            // Ajusta la tabla para cubrir ambos apartados
            dgvListado.Location = area.Location;
            dgvListado.Size = area.Size;

            // Oculta la tabla al iniciar
            dgvListado.Visible = false;

            // Mantiene la tabla delante de los GroupBox
            dgvListado.BringToFront();




            // Coloca la barra de progreso directamente en el formulario
            Point posicionBoton = this.PointToClient(
                btnExportarReporte.Parent.PointToScreen(
                    btnExportarReporte.Location
                )
            );

            if (prgReportes.Parent != this)
            {
                prgReportes.Parent.Controls.Remove(prgReportes);
                this.Controls.Add(prgReportes);
            }

            // Coloca la barra debajo del botón Exportar
            prgReportes.Location = new Point(
                posicionBoton.X,
                posicionBoton.Y + btnExportarReporte.Height + 8
            );

            // Ajusta su tamaño
            prgReportes.Size = new Size(
                btnExportarReporte.Width,
                20
            );

            // Configura el progreso
            prgReportes.Minimum = 0;
            prgReportes.Maximum = 100;
            prgReportes.Value = 0;

            // Mantiene la barra delante de los controles
            prgReportes.Visible = false;
            prgReportes.BringToFront();



        }




        // Carga los estudiantes guardados en SQL Server
        private void CargarEstudiantesDesdeBD()
        {
            try
            {
                // Limpia la lista desplegable
                cmbEstudiante.Items.Clear();

                // Indica qué propiedad se mostrará
                cmbEstudiante.DisplayMember = "Nombre";

                // Obtiene los estudiantes de la base de datos
                List<Estudiante> estudiantes =
                    operacionesBD.ObtenerEstudiantes();

                // Agrega cada estudiante al sistema y al ComboBox
                foreach (Estudiante estudiante in estudiantes)
                {
                    gestor.RegistrarEstudiante(estudiante);
                    cmbEstudiante.Items.Add(estudiante);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "No se pudieron cargar los estudiantes: " + ex.Message,
                    "Error"
                );
            }
        }




        // Prepara el formulario para mostrar los registros
        private void MostrarListado()
        {
            // Oculta los formularios de registro
            grpRegistro.Visible = false;
            grpControl.Visible = false;

            // Oculta los controles de reportes
            btnExportarReporte.Visible = true;
            prgReportes.Visible = false;

            // Muestra la tabla
            dgvListado.Visible = true;
            dgvListado.BringToFront();


        }







        // Primer suscriptor: muestra la confirmación del pago
        private void MostrarConfirmacionPago(object? sender, PagoRegistradoEventArgs e)
        {
            MessageBox.Show("Pago registrado correctamente.");
        }

        // Segundo suscriptor: agrega el pago a la lista de resultados
        private void AgregarPagoALista(object? sender, PagoRegistradoEventArgs e)
        {
            lstResultado.Items.Add(e.Pago.ToString());
        }






        private void btnRegistrarPago_Click(object sender, EventArgs e)
        {
            try
            {
                // Comprueba que se haya seleccionado un estudiante
                if (!(cmbEstudiante.SelectedItem is Estudiante estudiante))
                {
                    throw new ArgumentException("Debe seleccionar un estudiante.");
                }

                // Comprueba que se haya seleccionado un mes
                if (string.IsNullOrWhiteSpace(cmbMes.Text))
                {
                    throw new ArgumentException("Debe seleccionar un mes.");
                }

                // Comprueba que el monto sea válido
                if (!decimal.TryParse(txtMonto.Text, out decimal monto))
                {
                    throw new ArgumentException("Introduzca un monto válido.");
                }

                // Crea el nuevo pago
                Pago pago = new Pago();

                // Asigna los datos del pago
                pago.Estudiante = estudiante;
                pago.Mes = cmbMes.Text;
                pago.Año = (int)numAño.Value;
                pago.Monto = monto;

                // Determina si el pago tiene atraso
                pago.Estado = ckbPago.Checked
                    ? EstadoPago.PagadoConAtraso
                    : EstadoPago.Pagado;

                // Guarda el pago en SQL Server
                operacionesBD.GuardarPago(pago);

                // Guarda el pago en memoria y activa los eventos
                gestor.RegistrarPago(pago);

            }
            catch (PagoInvalidoException ex)
            {
                MessageBox.Show(ex.Message, "Pago inválido");
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Error al registrar el pago");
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

                try
                {
                    // Desactiva el botón durante la exportación
                    btnExportarReporte.Enabled = false;

                    // Reinicia la barra de progreso
                    prgReportes.Value = 0;

                    // Permite actualizar la barra
                    IProgress<int> progreso = new Progress<int>(
                        porcentaje => prgReportes.Value =
                            Math.Max(0, Math.Min(100, porcentaje))
                    );

                    // Obtiene los pagos de SQL Server
                    List<Pago> pagos = operacionesBD.ObtenerPagosParaReporte();

                    // Genera el archivo de texto
                    await generadorReporte.ExportarReporteAsync(
                        pagos,
                        guardar.FileName,
                        progreso
                    );

                    MessageBox.Show("Reporte exportado correctamente.");
                }
                catch (IOException ex)
                {
                    MessageBox.Show("Error al guardar el reporte: " + ex.Message);
                }
                catch (Exception ex)
                {
                    MessageBox.Show("No se pudo generar el reporte: " + ex.Message);
                }
                finally
                {
                    // Reactiva el botón
                    btnExportarReporte.Enabled = true;
                }
            }


            prgReportes.Visible = true;
            prgReportes.BringToFront();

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

                // Guarda el estudiante en SQL Server
                operacionesBD.GuardarEstudiante(estudiante);

                // Guarda también el estudiante en memoria
                gestor.RegistrarEstudiante(estudiante);

                // Agrega el estudiante al ComboBox de pagos
                cmbEstudiante.DisplayMember = "Nombre";
                cmbEstudiante.Items.Add(estudiante);

                // Selecciona el estudiante que acabamos de registrar
                cmbEstudiante.SelectedIndex = cmbEstudiante.Items.Count - 1;


                // Comprueba cuántos estudiantes aparecen en el selector
                MessageBox.Show(
                    "Estudiantes registrados en el selector: " +
                    cmbEstudiante.Items.Count +
                    "\nEstudiante seleccionado: " + cmbEstudiante.Text
                );
            }
            catch (Exception ex)
            {
                // Muestra los errores sin cerrar el programa
                MessageBox.Show(ex.Message, "Error de registro");
            }
        }







        private void btnLimpiar_Click(object sender, EventArgs e)
        {
            // Limpia los datos del estudiante
            txtNombreCompleto.Clear();
            txtDireccion.Clear();
            txtTelefono.Clear();

            // Limpia los datos del tutor
            txtTutor.Clear();
            txtCelular.Clear();
            cmbParentesco.SelectedIndex = -1;

            // Reinicia la selección de ruta
            cmbSeleccionarRuta.SelectedIndex = -1;

            // Reinicia la cuota mensual
            numCuotaMensual.Value = numCuotaMensual.Minimum;

            // Desmarca las casillas
            ckbEstudianteActivo.Checked = false;
            ckbCuotaMensual.Checked = false;

            // Limpia el formulario
            MessageBox.Show("Los campos se han limpiado correctamente.");
        }

        private void btnInicio_Click(object sender, EventArgs e)
        {
            // Muestra el registro de estudiantes y el control de pagos
            grpRegistro.Visible = true;
            grpControl.Visible = true;

            // Oculta los controles de reportes

            prgReportes.Visible = false;

            // Oculta la tabla de registros
            dgvListado.Visible = false;
        }









        private void btnEstudiante_Click(object sender, EventArgs e)
        {

            // Consulta los estudiantes de la base de datos
            dgvListado.DataSource = null;

            dgvListado.DataSource = operacionesBD.ObtenerEstudiantes()
                .Select(estudiante => new
                {
                    Nombre = estudiante.Nombre,
                    Direccion = estudiante.Direccion,
                    Telefono = estudiante.Telefono,
                    Tutor = estudiante.Tutor.Nombre,
                    Parentesco = estudiante.Tutor.Parentesco,
                    Ruta = estudiante.Ruta.Nombre,
                    Cuota = estudiante.CuotaMensual,
                    Activo = estudiante.Activo
                }).ToList();

            // Muestra la tabla
            MostrarListado(); 
        }









        private void btnRutas_Click(object sender, EventArgs e)
        {
            // Consulta las rutas guardadas
            dgvListado.DataSource = null;
            dgvListado.DataSource = operacionesBD.ObtenerRutasDesdeBD();

            // Oculta los dos formularios de registro
            grpRegistro.Visible = false;
            grpControl.Visible = false;

            // Muestra la tabla
            MostrarListado();
        }










        private void btnPagosMensuales_Click(object sender, EventArgs e)
        {
            // Limpia la tabla anterior
            dgvListado.DataSource = null;

            // Consulta los pagos de la base de datos
            dgvListado.DataSource = operacionesBD.ObtenerPagosDesdeBD();

            // Muestra la tabla
            MostrarListado();
        }









        private void btnMenuReportes_Click(object sender, EventArgs e)
        {
            // Consulta el resumen desde la base de datos
            dgvListado.DataSource = null;

            dgvListado.DataSource =
                operacionesBD.ObtenerResumenPagosDesdeBD();

            // Oculta los formularios de registro
            grpRegistro.Visible = false;
            grpControl.Visible = false;

            // Muestra la tabla
            dgvListado.Visible = true;
            dgvListado.BringToFront();

            // Mantiene visible el botón de exportación
            btnExportarReporte.Visible = true;

            // Muestra la barra de progreso
            prgReportes.Visible = true;

            btnExportarReporte.BringToFront();
            prgReportes.BringToFront();
        }











        private void btnSalir_Click(object sender, EventArgs e)
        {

            // Solicita confirmación antes de salir
            DialogResult respuesta = MessageBox.Show(
                "¿Está seguro de que desea salir del sistema?",
                "Confirmar salida",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question
            );

            // Cierra el programa si el usuario confirma
            if (respuesta == DialogResult.Yes)
            {
                Application.Exit();
            }
        }

        private void btnBarrer_Click(object sender, EventArgs e)
        {
            // Quita el estudiante seleccionado
            cmbEstudiante.SelectedIndex = -1;

            // Limpia el mes
            cmbMes.SelectedIndex = -1;

            // Reinicia el año
            numAño.Value = 2026;

            // Limpia el monto
            txtMonto.Clear();

            // Desmarca el atraso
            ckbPago.Checked = false;


            // Limpia los resultados del ListBox
            lstResultado.Items.Clear();

        }
    }
}

