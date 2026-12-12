namespace TransporteEscolar
{
    partial class Form1
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            components = new System.ComponentModel.Container();
            grpRegistro = new GroupBox();
            txtCelular = new TextBox();
            lblCelular = new Label();
            cmbParentesco = new ComboBox();
            lblParentesco = new Label();
            txtTutor = new TextBox();
            lblTutor = new Label();
            btnLimpiar = new Button();
            btnGuardar = new Button();
            ckbCuotaMensual = new CheckBox();
            numCuotaMensual = new NumericUpDown();
            cmbSeleccionarRuta = new ComboBox();
            txtDireccion = new TextBox();
            txtTelefono = new TextBox();
            txtNombreCompleto = new TextBox();
            ckbEstudianteActivo = new CheckBox();
            lblCuotaMensual = new Label();
            lblSeleccionarRutas = new Label();
            lblTelefono = new Label();
            lblDireccion = new Label();
            lblNombre = new Label();
            prgReportes = new ProgressBar();
            grpControl = new GroupBox();
            btnBarrer = new Button();
            lstResultado = new ListBox();
            cmbMes = new ComboBox();
            btnRegistrarPago = new Button();
            cmbEstudiante = new ComboBox();
            txtMonto = new TextBox();
            ckbPago = new CheckBox();
            lblMonto = new Label();
            lblAño = new Label();
            numAño = new NumericUpDown();
            lblMes = new Label();
            lblEstudiante = new Label();
            btnSalir = new Button();
            btnPagosMensuales = new Button();
            btnRutas = new Button();
            btnEstudiante = new Button();
            btnInicio = new Button();
            contextMenuStrip1 = new ContextMenuStrip(components);
            btnExportarReporte = new Button();
            btnMenuReportes = new Button();
            dgvListado = new DataGridView();
            grpRegistro.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)numCuotaMensual).BeginInit();
            grpControl.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)numAño).BeginInit();
            ((System.ComponentModel.ISupportInitialize)dgvListado).BeginInit();
            SuspendLayout();
            // 
            // grpRegistro
            // 
            grpRegistro.Controls.Add(txtCelular);
            grpRegistro.Controls.Add(lblCelular);
            grpRegistro.Controls.Add(cmbParentesco);
            grpRegistro.Controls.Add(lblParentesco);
            grpRegistro.Controls.Add(txtTutor);
            grpRegistro.Controls.Add(lblTutor);
            grpRegistro.Controls.Add(btnLimpiar);
            grpRegistro.Controls.Add(btnGuardar);
            grpRegistro.Controls.Add(ckbCuotaMensual);
            grpRegistro.Controls.Add(numCuotaMensual);
            grpRegistro.Controls.Add(cmbSeleccionarRuta);
            grpRegistro.Controls.Add(txtDireccion);
            grpRegistro.Controls.Add(txtTelefono);
            grpRegistro.Controls.Add(txtNombreCompleto);
            grpRegistro.Controls.Add(ckbEstudianteActivo);
            grpRegistro.Controls.Add(lblCuotaMensual);
            grpRegistro.Controls.Add(lblSeleccionarRutas);
            grpRegistro.Controls.Add(lblTelefono);
            grpRegistro.Controls.Add(lblDireccion);
            grpRegistro.Controls.Add(lblNombre);
            grpRegistro.Font = new Font("Book Antiqua", 9F, FontStyle.Regular, GraphicsUnit.Point, 0);
            grpRegistro.Location = new Point(180, 12);
            grpRegistro.Name = "grpRegistro";
            grpRegistro.Size = new Size(1053, 253);
            grpRegistro.TabIndex = 0;
            grpRegistro.TabStop = false;
            grpRegistro.Text = "Registro de estudiante y ruta";
            // 
            // txtCelular
            // 
            txtCelular.Location = new Point(92, 113);
            txtCelular.Name = "txtCelular";
            txtCelular.Size = new Size(168, 22);
            txtCelular.TabIndex = 22;
            // 
            // lblCelular
            // 
            lblCelular.AutoSize = true;
            lblCelular.Location = new Point(19, 121);
            lblCelular.Name = "lblCelular";
            lblCelular.Size = new Size(55, 16);
            lblCelular.TabIndex = 21;
            lblCelular.Text = "Teléfono";
            // 
            // cmbParentesco
            // 
            cmbParentesco.FormattingEnabled = true;
            cmbParentesco.Location = new Point(674, 82);
            cmbParentesco.Name = "cmbParentesco";
            cmbParentesco.Size = new Size(168, 24);
            cmbParentesco.TabIndex = 20;
            // 
            // lblParentesco
            // 
            lblParentesco.AutoSize = true;
            lblParentesco.Location = new Point(603, 90);
            lblParentesco.Name = "lblParentesco";
            lblParentesco.Size = new Size(65, 16);
            lblParentesco.TabIndex = 19;
            lblParentesco.Text = "Parentesco";
            // 
            // txtTutor
            // 
            txtTutor.Location = new Point(646, 41);
            txtTutor.Name = "txtTutor";
            txtTutor.Size = new Size(341, 22);
            txtTutor.TabIndex = 18;
            // 
            // lblTutor
            // 
            lblTutor.AutoSize = true;
            lblTutor.Location = new Point(603, 51);
            lblTutor.Name = "lblTutor";
            lblTutor.Size = new Size(37, 16);
            lblTutor.TabIndex = 17;
            lblTutor.Text = "Tutor";
            // 
            // btnLimpiar
            // 
            btnLimpiar.Location = new Point(447, 185);
            btnLimpiar.Name = "btnLimpiar";
            btnLimpiar.Size = new Size(120, 39);
            btnLimpiar.TabIndex = 14;
            btnLimpiar.Text = "Limpiar";
            btnLimpiar.UseVisualStyleBackColor = true;
            btnLimpiar.Click += btnLimpiar_Click;
            // 
            // btnGuardar
            // 
            btnGuardar.Location = new Point(285, 186);
            btnGuardar.Name = "btnGuardar";
            btnGuardar.Size = new Size(120, 35);
            btnGuardar.TabIndex = 13;
            btnGuardar.Text = "Guardar";
            btnGuardar.UseVisualStyleBackColor = true;
            btnGuardar.Click += btnGuardar_Click;
            // 
            // ckbCuotaMensual
            // 
            ckbCuotaMensual.AutoSize = true;
            ckbCuotaMensual.Location = new Point(309, 129);
            ckbCuotaMensual.Name = "ckbCuotaMensual";
            ckbCuotaMensual.Size = new Size(108, 20);
            ckbCuotaMensual.TabIndex = 12;
            ckbCuotaMensual.Text = "Cuota mensual";
            ckbCuotaMensual.UseVisualStyleBackColor = true;
            // 
            // numCuotaMensual
            // 
            numCuotaMensual.Location = new Point(120, 195);
            numCuotaMensual.Maximum = new decimal(new int[] { 1000000, 0, 0, 0 });
            numCuotaMensual.Name = "numCuotaMensual";
            numCuotaMensual.Size = new Size(120, 22);
            numCuotaMensual.TabIndex = 11;
            // 
            // cmbSeleccionarRuta
            // 
            cmbSeleccionarRuta.FormattingEnabled = true;
            cmbSeleccionarRuta.Location = new Point(119, 155);
            cmbSeleccionarRuta.Name = "cmbSeleccionarRuta";
            cmbSeleccionarRuta.Size = new Size(121, 24);
            cmbSeleccionarRuta.TabIndex = 10;
            // 
            // txtDireccion
            // 
            txtDireccion.Location = new Point(92, 74);
            txtDireccion.Name = "txtDireccion";
            txtDireccion.Size = new Size(381, 22);
            txtDireccion.TabIndex = 8;
            // 
            // txtTelefono
            // 
            txtTelefono.Location = new Point(670, 127);
            txtTelefono.Name = "txtTelefono";
            txtTelefono.Size = new Size(168, 22);
            txtTelefono.TabIndex = 7;
            // 
            // txtNombreCompleto
            // 
            txtNombreCompleto.Location = new Point(130, 38);
            txtNombreCompleto.Name = "txtNombreCompleto";
            txtNombreCompleto.Size = new Size(343, 22);
            txtNombreCompleto.TabIndex = 6;
            // 
            // ckbEstudianteActivo
            // 
            ckbEstudianteActivo.AutoSize = true;
            ckbEstudianteActivo.Location = new Point(433, 129);
            ckbEstudianteActivo.Name = "ckbEstudianteActivo";
            ckbEstudianteActivo.Size = new Size(119, 20);
            ckbEstudianteActivo.TabIndex = 5;
            ckbEstudianteActivo.Text = "Estudiante activo";
            ckbEstudianteActivo.UseVisualStyleBackColor = true;
            // 
            // lblCuotaMensual
            // 
            lblCuotaMensual.AutoSize = true;
            lblCuotaMensual.Location = new Point(19, 195);
            lblCuotaMensual.Name = "lblCuotaMensual";
            lblCuotaMensual.Size = new Size(89, 16);
            lblCuotaMensual.TabIndex = 4;
            lblCuotaMensual.Text = "Cuota mensual";
            // 
            // lblSeleccionarRutas
            // 
            lblSeleccionarRutas.AutoSize = true;
            lblSeleccionarRutas.Location = new Point(19, 155);
            lblSeleccionarRutas.Name = "lblSeleccionarRutas";
            lblSeleccionarRutas.Size = new Size(96, 16);
            lblSeleccionarRutas.TabIndex = 3;
            lblSeleccionarRutas.Text = "Seleccionar ruta:";
            // 
            // lblTelefono
            // 
            lblTelefono.AutoSize = true;
            lblTelefono.Location = new Point(603, 130);
            lblTelefono.Name = "lblTelefono";
            lblTelefono.Size = new Size(55, 16);
            lblTelefono.TabIndex = 2;
            lblTelefono.Text = "Teléfono";
            // 
            // lblDireccion
            // 
            lblDireccion.AutoSize = true;
            lblDireccion.Location = new Point(19, 79);
            lblDireccion.Name = "lblDireccion";
            lblDireccion.Size = new Size(59, 16);
            lblDireccion.TabIndex = 1;
            lblDireccion.Text = "Dirección";
            // 
            // lblNombre
            // 
            lblNombre.AutoSize = true;
            lblNombre.Location = new Point(19, 41);
            lblNombre.Name = "lblNombre";
            lblNombre.Size = new Size(107, 16);
            lblNombre.TabIndex = 0;
            lblNombre.Text = "Nombre completo";
            // 
            // prgReportes
            // 
            prgReportes.Location = new Point(22, 507);
            prgReportes.Name = "prgReportes";
            prgReportes.Size = new Size(120, 17);
            prgReportes.TabIndex = 23;
            // 
            // grpControl
            // 
            grpControl.Controls.Add(btnBarrer);
            grpControl.Controls.Add(lstResultado);
            grpControl.Controls.Add(cmbMes);
            grpControl.Controls.Add(btnRegistrarPago);
            grpControl.Controls.Add(cmbEstudiante);
            grpControl.Controls.Add(txtMonto);
            grpControl.Controls.Add(ckbPago);
            grpControl.Controls.Add(lblMonto);
            grpControl.Controls.Add(lblAño);
            grpControl.Controls.Add(numAño);
            grpControl.Controls.Add(lblMes);
            grpControl.Controls.Add(lblEstudiante);
            grpControl.Location = new Point(180, 271);
            grpControl.Name = "grpControl";
            grpControl.Size = new Size(1053, 253);
            grpControl.TabIndex = 1;
            grpControl.TabStop = false;
            grpControl.Text = "Control de pagos y atrasos";
            // 
            // btnBarrer
            // 
            btnBarrer.Location = new Point(362, 145);
            btnBarrer.Name = "btnBarrer";
            btnBarrer.Size = new Size(121, 35);
            btnBarrer.TabIndex = 17;
            btnBarrer.Text = "Limpiar";
            btnBarrer.UseVisualStyleBackColor = true;
            btnBarrer.Click += btnBarrer_Click;
            // 
            // lstResultado
            // 
            lstResultado.FormattingEnabled = true;
            lstResultado.Location = new Point(559, 38);
            lstResultado.Name = "lstResultado";
            lstResultado.Size = new Size(488, 196);
            lstResultado.TabIndex = 16;
            // 
            // cmbMes
            // 
            cmbMes.BackColor = Color.White;
            cmbMes.FormattingEnabled = true;
            cmbMes.Location = new Point(92, 82);
            cmbMes.Name = "cmbMes";
            cmbMes.Size = new Size(207, 24);
            cmbMes.TabIndex = 15;
            // 
            // btnRegistrarPago
            // 
            btnRegistrarPago.Location = new Point(362, 85);
            btnRegistrarPago.Name = "btnRegistrarPago";
            btnRegistrarPago.Size = new Size(121, 33);
            btnRegistrarPago.TabIndex = 13;
            btnRegistrarPago.Text = "Registrar pago";
            btnRegistrarPago.UseVisualStyleBackColor = true;
            btnRegistrarPago.Click += btnRegistrarPago_Click;
            // 
            // cmbEstudiante
            // 
            cmbEstudiante.FormattingEnabled = true;
            cmbEstudiante.Location = new Point(125, 47);
            cmbEstudiante.Name = "cmbEstudiante";
            cmbEstudiante.Size = new Size(174, 24);
            cmbEstudiante.TabIndex = 10;
            // 
            // txtMonto
            // 
            txtMonto.Location = new Point(148, 148);
            txtMonto.Name = "txtMonto";
            txtMonto.Size = new Size(151, 22);
            txtMonto.TabIndex = 7;
            // 
            // ckbPago
            // 
            ckbPago.AutoSize = true;
            ckbPago.Location = new Point(57, 192);
            ckbPago.Name = "ckbPago";
            ckbPago.Size = new Size(147, 20);
            ckbPago.TabIndex = 5;
            ckbPago.Text = "Pago con atraso/mora";
            ckbPago.UseVisualStyleBackColor = true;
            // 
            // lblMonto
            // 
            lblMonto.AutoSize = true;
            lblMonto.Location = new Point(57, 151);
            lblMonto.Name = "lblMonto";
            lblMonto.Size = new Size(86, 16);
            lblMonto.TabIndex = 3;
            lblMonto.Text = "Monto a pagar";
            // 
            // lblAño
            // 
            lblAño.AutoSize = true;
            lblAño.Location = new Point(57, 119);
            lblAño.Name = "lblAño";
            lblAño.Size = new Size(30, 16);
            lblAño.TabIndex = 2;
            lblAño.Text = "Año";
            // 
            // numAño
            // 
            numAño.Location = new Point(92, 117);
            numAño.Maximum = new decimal(new int[] { 2030, 0, 0, 0 });
            numAño.Minimum = new decimal(new int[] { 2026, 0, 0, 0 });
            numAño.Name = "numAño";
            numAño.Size = new Size(81, 22);
            numAño.TabIndex = 11;
            numAño.Value = new decimal(new int[] { 2026, 0, 0, 0 });
            // 
            // lblMes
            // 
            lblMes.AutoSize = true;
            lblMes.Location = new Point(57, 85);
            lblMes.Name = "lblMes";
            lblMes.Size = new Size(29, 16);
            lblMes.TabIndex = 1;
            lblMes.Text = "Mes";
            // 
            // lblEstudiante
            // 
            lblEstudiante.AutoSize = true;
            lblEstudiante.Location = new Point(57, 47);
            lblEstudiante.Name = "lblEstudiante";
            lblEstudiante.Size = new Size(64, 16);
            lblEstudiante.TabIndex = 0;
            lblEstudiante.Text = "Estudiante";
            // 
            // btnSalir
            // 
            btnSalir.Location = new Point(22, 390);
            btnSalir.Name = "btnSalir";
            btnSalir.Size = new Size(120, 35);
            btnSalir.TabIndex = 14;
            btnSalir.Text = "Salir";
            btnSalir.UseVisualStyleBackColor = true;
            btnSalir.Click += btnSalir_Click;
            // 
            // btnPagosMensuales
            // 
            btnPagosMensuales.Location = new Point(22, 247);
            btnPagosMensuales.Name = "btnPagosMensuales";
            btnPagosMensuales.Size = new Size(120, 35);
            btnPagosMensuales.TabIndex = 15;
            btnPagosMensuales.Text = "Pagos mensuales";
            btnPagosMensuales.UseVisualStyleBackColor = true;
            btnPagosMensuales.Click += btnPagosMensuales_Click;
            // 
            // btnRutas
            // 
            btnRutas.Location = new Point(22, 186);
            btnRutas.Name = "btnRutas";
            btnRutas.Size = new Size(120, 35);
            btnRutas.TabIndex = 16;
            btnRutas.Text = "Rutas";
            btnRutas.UseVisualStyleBackColor = true;
            btnRutas.Click += btnRutas_Click;
            // 
            // btnEstudiante
            // 
            btnEstudiante.Location = new Point(22, 119);
            btnEstudiante.Name = "btnEstudiante";
            btnEstudiante.Size = new Size(120, 35);
            btnEstudiante.TabIndex = 17;
            btnEstudiante.Text = "Estudiante";
            btnEstudiante.UseVisualStyleBackColor = true;
            btnEstudiante.Click += btnEstudiante_Click;
            // 
            // btnInicio
            // 
            btnInicio.Location = new Point(22, 56);
            btnInicio.Name = "btnInicio";
            btnInicio.Size = new Size(120, 35);
            btnInicio.TabIndex = 18;
            btnInicio.Text = "Inicio/apartado";
            btnInicio.UseVisualStyleBackColor = true;
            btnInicio.Click += btnInicio_Click;
            // 
            // contextMenuStrip1
            // 
            contextMenuStrip1.Name = "contextMenuStrip1";
            contextMenuStrip1.Size = new Size(61, 4);
            // 
            // btnExportarReporte
            // 
            btnExportarReporte.Location = new Point(22, 467);
            btnExportarReporte.Name = "btnExportarReporte";
            btnExportarReporte.RightToLeft = RightToLeft.Yes;
            btnExportarReporte.Size = new Size(120, 34);
            btnExportarReporte.TabIndex = 23;
            btnExportarReporte.Text = "Exportar reporte";
            btnExportarReporte.UseVisualStyleBackColor = true;
            btnExportarReporte.Click += btnExportarReporte_Click;
            // 
            // btnMenuReportes
            // 
            btnMenuReportes.Location = new Point(22, 322);
            btnMenuReportes.Name = "btnMenuReportes";
            btnMenuReportes.Size = new Size(120, 31);
            btnMenuReportes.TabIndex = 24;
            btnMenuReportes.Text = "Menú reportes";
            btnMenuReportes.UseVisualStyleBackColor = true;
            btnMenuReportes.Click += btnMenuReportes_Click;
            // 
            // dgvListado
            // 
            dgvListado.AllowUserToAddRows = false;
            dgvListado.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvListado.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvListado.Location = new Point(186, 12);
            dgvListado.Name = "dgvListado";
            dgvListado.ReadOnly = true;
            dgvListado.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvListado.Size = new Size(1041, 500);
            dgvListado.TabIndex = 27;
            dgvListado.Visible = false;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 16F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.Gainsboro;
            ClientSize = new Size(1245, 553);
            Controls.Add(btnMenuReportes);
            Controls.Add(btnExportarReporte);
            Controls.Add(btnInicio);
            Controls.Add(btnEstudiante);
            Controls.Add(btnRutas);
            Controls.Add(btnPagosMensuales);
            Controls.Add(btnSalir);
            Controls.Add(prgReportes);
            Controls.Add(dgvListado);
            Controls.Add(grpControl);
            Controls.Add(grpRegistro);
            Font = new Font("Book Antiqua", 9F, FontStyle.Regular, GraphicsUnit.Point, 0);
            ForeColor = SystemColors.ActiveCaptionText;
            Name = "Form1";
            Text = "Form1";
            grpRegistro.ResumeLayout(false);
            grpRegistro.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)numCuotaMensual).EndInit();
            grpControl.ResumeLayout(false);
            grpControl.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)numAño).EndInit();
            ((System.ComponentModel.ISupportInitialize)dgvListado).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private GroupBox grpRegistro;
        private Label lblDireccion;
        private Label lblNombre;
        private Label lblCuotaMensual;
        private Label lblSeleccionarRutas;
        private Label lblTelefono;
        private TextBox txtDireccion;
        private TextBox txtTelefono;
        private TextBox txtNombreCompleto;
        private CheckBox ckbEstudianteActivo;
        private CheckBox ckbCuotaMensual;
        private NumericUpDown numCuotaMensual;
        private ComboBox cmbSeleccionarRuta;
        private Button btnLimpiar;
        private Button btnGuardar;
        private GroupBox grpControl;
        private Button btnRegistrarPago;
        private NumericUpDown numAño;
        private ComboBox cmbEstudiante;
        private TextBox txtMonto;
        private CheckBox ckbPago;
        private Label lblMonto;
        private Label lblAño;
        private Label lblMes;
        private Label lblEstudiante;
        private ComboBox cmbMes;
        private ListBox lstResultado;
        private Button btnSalir;
        private Button btnPagosMensuales;
        private Button btnRutas;
        private Button btnEstudiante;
        private Button btnInicio;
        private TextBox txtTutor;
        private Label lblTutor;
        private ContextMenuStrip contextMenuStrip1;
        private ComboBox cmbParentesco;
        private Label lblParentesco;
        private TextBox txtCelular;
        private Label lblCelular;
        private ProgressBar prgReportes;
        private Button btnExportarReporte;
        private Button btnMenuReportes;
        private DataGridView dgvListado;
        private Button btnBarrer;
    }
}
