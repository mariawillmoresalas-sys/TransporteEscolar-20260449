namespace TransporteEscolar
{
    public partial class Form1 : Form
    {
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
    }
}
