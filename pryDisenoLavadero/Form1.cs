namespace pryDisenoLavadero
{
    public partial class frmLavados : Form
    {
        public frmLavados()
        {
            InitializeComponent();
        }

        private void txtCantidad_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!char.IsDigit(e.KeyChar) && !char.IsControl(e.KeyChar))
            {
                e.Handled = true;
            }
        }

        private void btnCalcular_Click(object sender, EventArgs e)
        {
            //VALIDACIONES
            if (txtNombre.Text == "" || txtPatente.Text == " " || txtCantidad.Text == " " || cmbServicio.SelectedIndex == -1)
            {
                MessageBox.Show("Por favor complete el campo antes de continuar");
                return;

            }

            MessageBox.Show("Calculo procesado correctamente");
            if (txtNombre.Text == "")
            {
                MessageBox.Show("Por favor complete el campo antes de continuar.");
                txtNombre.Focus();
            }

            if (txtPatente.Text == "")
            {
                MessageBox.Show("Por favor complete el campo antes de continuar.");
                txtPatente.Focus();
            }

            if (cmbServicio.SelectedIndex == -1)
            {
                MessageBox.Show("Por favor complete el campo antes de continuar.");
                cmbServicio.Focus();
            }

            if (!rdbExpres.Checked && !rdbNormal.Checked)
            {
                MessageBox.Show("Por favor seleccione un turno");
                rdbNormal.Focus();

            }
           

            if (txtPatente.TextLength != 6 || txtPatente.TextLength != 7)
            {
                MessageBox.Show("Por favor ingrese una patente valida.");
                txtPatente.Focus();
            }
            
            
            int cantidad = int.Parse(txtCantidad.Text);

            if (cantidad < 1 && cantidad > 5)
            {
                MessageBox.Show("Ingrese un valor valido");
                txtCantidad.Focus();
                return;
            }

            //3.3 switch
            decimal precioPorVehiculo = 0;

            switch (cmbServicio.Text)
            {
                case "Lavado exterior":
                    precioPorVehiculo = 8000;
                    break;

                case "Lavado completo":
                    precioPorVehiculo = 14000;
                    break;

                case "Lavado con encerado":
                    precioPorVehiculo = 20000;
                    break;
            }

            //Recargo por express y asignacion de descuentos
            decimal recargo = 0;
            if (rdbExpres.Checked)
            {
                recargo = 25;
            }

            decimal porcentajeDescuento = 0;
            if (cantidad == 2 || cantidad == 3)
            {
                porcentajeDescuento = 10;
            }
            else if (cantidad == 4 || cantidad == 5)
            {
                porcentajeDescuento = 15;
            }

            if (chbClienteFrecuente.Checked)
            {
                porcentajeDescuento += 5;
            }

            decimal subtotal = precioPorVehiculo * cantidad;
            decimal precioDelRecargo = subtotal * recargo / 100;
            decimal descuento = subtotal * porcentajeDescuento / 100;
            decimal precioFinal = 0;
            if (rdbExpres.Checked)
            {
                precioFinal = subtotal + precioDelRecargo;
            }
            else
            {
                precioFinal = subtotal - descuento;
            }

            lblResultadoSubtotal.Text = "$ " + subtotal.ToString("N2");
            lblResultadoRecargo.Text = "$ " + precioDelRecargo.ToString("N2");
            lblResultadoDescuento.Text = "$ " + descuento.ToString("N2");
            lblResultadoTotal.Text = "$ " + precioFinal.ToString("N2");

        }

        private void txtNombre_TextChanged(object sender, EventArgs e)
        {

        }

        private void btnLimpiar_Click(object sender, EventArgs e)
        {
            txtNombre.Clear();
            txtPatente.Clear();
            txtCantidad.Clear();
            cmbServicio.SelectedIndex = -1;
            rdbExpres.Checked = false;
            rdbNormal.Checked = false;
            chbClienteFrecuente.Checked = false;

        }

        private void txtNombre_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!char.IsLetter(e.KeyChar) && !char.IsControl(e.KeyChar) && e.KeyChar != ' ')
            {
                e.Handled = true;
            }
        }

        private void txtCantidad_TextChanged(object sender, EventArgs e)
        {
            
        }
    }
}
