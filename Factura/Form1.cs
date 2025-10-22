namespace Factura
{
    public partial class FacturadorISTLC : Form
    {
        public FacturadorISTLC()
        {
            InitializeComponent();
        }

        private void btnGrabarCliente_Click(object sender, EventArgs e)
        {
            if (validarDatosCliente()) 
            {
                MessageBox.Show($"Cliente {txtNombres.Text} grabado exitosamente.");
            }
        }

        private bool validarDatosCliente()
        {
            if (txtCedula.Text.Length!=10)
            {               
                MessageBox.Show("La cédula ingresada no es válidad.");
                txtCedula.Focus();
                return false;
            }
            if (txtNombres.Text.Length == 0)
            {
                MessageBox.Show("El nombre del cliente no puede estar vacío.");
                txtNombres.Focus();
                return false;
            }
            if (txtDireccion.Text.Length == 0)
            {
                MessageBox.Show("La dirección del cliente no puede estar vacía.");
                txtDireccion.Focus();
                return false;
            }
            if (txtTelefono.Text.Length < 10)
            {
                MessageBox.Show("El teléfono ingresado no es válido.");
                txtTelefono.Focus();
                return false;
            }
            if (txtMail.Text.Length == 0 )
            {
                MessageBox.Show("El correo electrónico ingresado no es válido.");
                txtMail.Focus();
                return false;
            }
            return true;

        }
    }
}
