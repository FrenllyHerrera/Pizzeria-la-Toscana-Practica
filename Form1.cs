using System;
using System.Windows.Forms;

namespace Pizzeria_la_Toscana 
{
    public partial class Form1 : Form
    {
    private const decimal PRECIO_PERSONAL = 250m;
        private const decimal PRECIO_MEDIANA = 450m;
        private const decimal PRECIO_FAMILIAR = 700m;

        private const decimal EXTRA_QUESO = 80m;
        private const decimal EXTRA_PEPPERONI = 100m;
        private const decimal EXTRA_VEGETALES = 60m;

        private const decimal RECARGO_DOMICILIO = 150m;
        private const decimal PORCENTAJE_DESCUENTO = 0.05m;

        public Form1()
        {
            InitializeComponent();
            LimpiarFormulario();  
        }

        //Extras
        private void TamanioSeleccionado(object sender, EventArgs e)
        {
            grpExtras.Enabled = rbPersonal.Checked || rbMediana.Checked || rbFamiliar.Checked;
        }

        //Calculo
        private void btnCalcular_Click(object sender, EventArgs e)
        {
            if (!ValidarDatos())
            {
                return;
            }

            decimal precioTamano = ObtenerPrecioTamano();
            decimal precioExtras = ObtenerPrecioExtras();
            int cantidad = (int)nudCantidad.Value;

            decimal subtotal = (precioTamano + precioExtras) * cantidad;

            decimal descuento = rbLlevar.Checked ? subtotal * PORCENTAJE_DESCUENTO : 0m;

            decimal recargo = rbDomicilio.Checked ? RECARGO_DOMICILIO : 0m;

            decimal total = subtotal - descuento + recargo;

            lblSubtotal.Text = "RD$ " + subtotal.ToString("N2");
            lblDescuento.Text = "RD$ " + descuento.ToString("N2");
            lblRecargo.Text = "RD$ " + recargo.ToString("N2");
            lblTotal.Text = "RD$ " + total.ToString("N2");

            pnlResumen.Visible = true;
        }

        // Salir
        private void btnLimpiar_Click(object sender, EventArgs e)
        {
            LimpiarFormulario();
        }

        private void LimpiarFormulario()
        {
            txtNombre.Clear();
            txtTelefono.Clear();
            nudCantidad.Value = 1;

            rbPersonal.Checked = false;
            rbMediana.Checked = false;
            rbFamiliar.Checked = false;

            chkQueso.Checked = false;
            chkPepperoni.Checked = false;
            chkVegetales.Checked = false;

            rbLlevar.Checked = false;
            rbDomicilio.Checked = false;
            rbLocal.Checked = false;

            grpExtras.Enabled = false;
            pnlResumen.Visible = false;

            lblSubtotal.Text = "RD$ 0.00";
            lblDescuento.Text = "RD$ 0.00";
            lblRecargo.Text = "RD$ 0.00";
            lblTotal.Text = "RD$ 0.00";

            txtNombre.Focus();
        }

        //Salir
        private void btnSalir_Click(object sender, EventArgs e)
        {
            DialogResult respuesta = MessageBox.Show(
                "¿Está seguro de que desea salir del sistema de pedidos?",
                "Confirmar salida",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (respuesta == DialogResult.Yes)
            {
                this.Close();
            }
        }

        //Validar
        private bool ValidarDatos()
        {
            if (txtNombre.Text.Trim() == "")
            {
                MessageBox.Show("Debe escribir el nombre del cliente.",
                    "Datos incompletos", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtNombre.Focus();
                return false;
            }

            if (txtTelefono.Text.Trim() == "")
            {
                MessageBox.Show("Debe escribir el teléfono del cliente.",
                    "Datos incompletos", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtTelefono.Focus();
                return false;
            }

            if (!rbPersonal.Checked && !rbMediana.Checked && !rbFamiliar.Checked)
            {
                MessageBox.Show("Debe seleccionar el tamaño de la pizza.",
                    "Datos incompletos", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                grpTamano.Focus();
                return false;
            }

            if (!rbLlevar.Checked && !rbDomicilio.Checked && !rbLocal.Checked)
            {
                MessageBox.Show("Debe seleccionar el tipo de entrega.",
                    "Datos incompletos", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                grpEntrega.Focus();
                return false;
            }

            return true;
        }

        private decimal ObtenerPrecioTamano()
        {
            if (rbPersonal.Checked) return PRECIO_PERSONAL;
            if (rbMediana.Checked) return PRECIO_MEDIANA;
            if (rbFamiliar.Checked) return PRECIO_FAMILIAR;
            return 0m;
        }

        private decimal ObtenerPrecioExtras()
        {
            decimal extras = 0m;

            if (chkQueso.Checked) extras += EXTRA_QUESO;
            if (chkPepperoni.Checked) extras += EXTRA_PEPPERONI;
            if (chkVegetales.Checked) extras += EXTRA_VEGETALES;

            return extras;
        }
    }
}