namespace Pizzeria_la_Toscana
{
    partial class Form1
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Código generado por el Diseñador de Windows Forms

        private void InitializeComponent()
        {
            pnlEncabezado = new Panel();
            lblSubtitulo = new Label();
            lblTitulo = new Label();
            grpEntrega = new GroupBox();
            rbLocal = new RadioButton();
            rbDomicilio = new RadioButton();
            rbLlevar = new RadioButton();
            grpCliente = new GroupBox();
            nudCantidad = new NumericUpDown();
            lblCantidad = new Label();
            txtTelefono = new TextBox();
            lblTelefono = new Label();
            txtNombre = new TextBox();
            lblNombre = new Label();
            grpTamano = new GroupBox();
            rbFamiliar = new RadioButton();
            rbMediana = new RadioButton();
            rbPersonal = new RadioButton();
            grpExtras = new GroupBox();
            chkVegetales = new CheckBox();
            chkPepperoni = new CheckBox();
            chkQueso = new CheckBox();
            pnlResumen = new Panel();
            lblTotal = new Label();
            lblTotalTexto = new Label();
            lblRecargo = new Label();
            lblRecargoTexto = new Label();
            lblDescuento = new Label();
            lblDescuentoTexto = new Label();
            lblSubtotal = new Label();
            lblSubtotalTexto = new Label();
            lblTituloResumen = new Label();
            pnlBotones = new Panel();
            btnSalir = new Button();
            btnLimpiar = new Button();
            btnCalcular = new Button();
            pnlEncabezado.SuspendLayout();
            grpEntrega.SuspendLayout();
            grpCliente.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)nudCantidad).BeginInit();
            grpTamano.SuspendLayout();
            grpExtras.SuspendLayout();
            pnlResumen.SuspendLayout();
            pnlBotones.SuspendLayout();
            SuspendLayout();
            // 
            // pnlEncabezado
            // 
            pnlEncabezado.BackColor = Color.FromArgb(140, 20, 20);
            pnlEncabezado.Controls.Add(lblSubtitulo);
            pnlEncabezado.Controls.Add(lblTitulo);
            pnlEncabezado.Dock = DockStyle.Top;
            pnlEncabezado.Location = new Point(0, 0);
            pnlEncabezado.Margin = new Padding(4, 5, 4, 5);
            pnlEncabezado.Name = "pnlEncabezado";
            pnlEncabezado.Size = new Size(1143, 133);
            pnlEncabezado.TabIndex = 0;
            // 
            // lblSubtitulo
            // 
            lblSubtitulo.AutoSize = true;
            lblSubtitulo.BackColor = Color.Transparent;
            lblSubtitulo.Font = new Font("Segoe UI", 9.75F, FontStyle.Italic);
            lblSubtitulo.ForeColor = Color.FromArgb(255, 226, 170);
            lblSubtitulo.Location = new Point(464, 82);
            lblSubtitulo.Margin = new Padding(4, 0, 4, 0);
            lblSubtitulo.Name = "lblSubtitulo";
            lblSubtitulo.Size = new Size(188, 28);
            lblSubtitulo.TabIndex = 1;
            lblSubtitulo.Text = "Registro de pedidos ";
            // 
            // lblTitulo
            // 
            lblTitulo.AutoSize = true;
            lblTitulo.BackColor = Color.Transparent;
            lblTitulo.Font = new Font("Segoe UI", 18F, FontStyle.Bold);
            lblTitulo.ForeColor = Color.White;
            lblTitulo.Location = new Point(401, 23);
            lblTitulo.Margin = new Padding(4, 0, 4, 0);
            lblTitulo.Name = "lblTitulo";
            lblTitulo.Size = new Size(338, 48);
            lblTitulo.TabIndex = 0;
            lblTitulo.Text = "Pizzería La Toscana";
            // 
            // grpEntrega
            // 
            grpEntrega.Controls.Add(rbLocal);
            grpEntrega.Controls.Add(rbDomicilio);
            grpEntrega.Controls.Add(rbLlevar);
            grpEntrega.Font = new Font("Segoe UI", 9.75F, FontStyle.Bold);
            grpEntrega.ForeColor = Color.FromArgb(90, 20, 20);
            grpEntrega.Location = new Point(743, 394);
            grpEntrega.Margin = new Padding(4, 5, 4, 5);
            grpEntrega.Name = "grpEntrega";
            grpEntrega.Padding = new Padding(4, 5, 4, 5);
            grpEntrega.Size = new Size(344, 217);
            grpEntrega.TabIndex = 4;
            grpEntrega.TabStop = false;
            grpEntrega.Text = "Entrega";
            // 
            // rbLocal
            // 
            rbLocal.AutoSize = true;
            rbLocal.Font = new Font("Segoe UI", 9F);
            rbLocal.ForeColor = Color.FromArgb(40, 40, 40);
            rbLocal.Location = new Point(29, 157);
            rbLocal.Margin = new Padding(4, 5, 4, 5);
            rbLocal.Name = "rbLocal";
            rbLocal.Size = new Size(115, 29);
            rbLocal.TabIndex = 2;
            rbLocal.TabStop = true;
            rbLocal.Text = "En el local";
            rbLocal.UseVisualStyleBackColor = true;
            // 
            // rbDomicilio
            // 
            rbDomicilio.AutoSize = true;
            rbDomicilio.Font = new Font("Segoe UI", 9F);
            rbDomicilio.ForeColor = Color.FromArgb(40, 40, 40);
            rbDomicilio.Location = new Point(29, 103);
            rbDomicilio.Margin = new Padding(4, 5, 4, 5);
            rbDomicilio.Name = "rbDomicilio";
            rbDomicilio.Size = new Size(281, 29);
            rbDomicilio.TabIndex = 1;
            rbDomicilio.TabStop = true;
            rbDomicilio.Text = "A domicilio  (recargo RD$ 150)";
            rbDomicilio.UseVisualStyleBackColor = true;
            // 
            // rbLlevar
            // 
            rbLlevar.AutoSize = true;
            rbLlevar.Font = new Font("Segoe UI", 9F);
            rbLlevar.ForeColor = Color.FromArgb(40, 40, 40);
            rbLlevar.Location = new Point(29, 50);
            rbLlevar.Margin = new Padding(4, 5, 4, 5);
            rbLlevar.Name = "rbLlevar";
            rbLlevar.Size = new Size(273, 29);
            rbLlevar.TabIndex = 0;
            rbLlevar.TabStop = true;
            rbLlevar.Text = "Para llevar  (5% de descuento)";
            rbLlevar.UseVisualStyleBackColor = true;
            // 
            // grpCliente
            // 
            grpCliente.Controls.Add(nudCantidad);
            grpCliente.Controls.Add(lblCantidad);
            grpCliente.Controls.Add(txtTelefono);
            grpCliente.Controls.Add(lblTelefono);
            grpCliente.Controls.Add(txtNombre);
            grpCliente.Controls.Add(lblNombre);
            grpCliente.Font = new Font("Segoe UI", 9.75F, FontStyle.Bold);
            grpCliente.ForeColor = Color.FromArgb(90, 20, 20);
            grpCliente.Location = new Point(29, 158);
            grpCliente.Margin = new Padding(4, 5, 4, 5);
            grpCliente.Name = "grpCliente";
            grpCliente.Padding = new Padding(4, 5, 4, 5);
            grpCliente.Size = new Size(1086, 217);
            grpCliente.TabIndex = 1;
            grpCliente.TabStop = false;
            grpCliente.Text = "Datos del cliente";
            // 
            // nudCantidad
            // 
            nudCantidad.Font = new Font("Segoe UI", 9F);
            nudCantidad.ForeColor = Color.FromArgb(40, 40, 40);
            nudCantidad.Location = new Point(879, 103);
            nudCantidad.Margin = new Padding(4, 5, 4, 5);
            nudCantidad.Maximum = new decimal(new int[] { 20, 0, 0, 0 });
            nudCantidad.Minimum = new decimal(new int[] { 1, 0, 0, 0 });
            nudCantidad.Name = "nudCantidad";
            nudCantidad.Size = new Size(100, 31);
            nudCantidad.TabIndex = 5;
            nudCantidad.TextAlign = HorizontalAlignment.Center;
            nudCantidad.Value = new decimal(new int[] { 1, 0, 0, 0 });
            // 
            // lblCantidad
            // 
            lblCantidad.AutoSize = true;
            lblCantidad.Font = new Font("Segoe UI", 9F);
            lblCantidad.ForeColor = Color.FromArgb(40, 40, 40);
            lblCantidad.Location = new Point(714, 103);
            lblCantidad.Margin = new Padding(4, 0, 4, 0);
            lblCantidad.Name = "lblCantidad";
            lblCantidad.Size = new Size(87, 25);
            lblCantidad.TabIndex = 4;
            lblCantidad.Text = "Cantidad:";
            // 
            // txtTelefono
            // 
            txtTelefono.Font = new Font("Segoe UI", 9F);
            txtTelefono.ForeColor = Color.FromArgb(40, 40, 40);
            txtTelefono.Location = new Point(197, 107);
            txtTelefono.Margin = new Padding(4, 5, 4, 5);
            txtTelefono.Name = "txtTelefono";
            txtTelefono.Size = new Size(439, 31);
            txtTelefono.TabIndex = 3;
            // 
            // lblTelefono
            // 
            lblTelefono.AutoSize = true;
            lblTelefono.Font = new Font("Segoe UI", 9F);
            lblTelefono.ForeColor = Color.FromArgb(40, 40, 40);
            lblTelefono.Location = new Point(26, 110);
            lblTelefono.Margin = new Padding(4, 0, 4, 0);
            lblTelefono.Name = "lblTelefono";
            lblTelefono.Size = new Size(83, 25);
            lblTelefono.TabIndex = 2;
            lblTelefono.Text = "Teléfono:";
            // 
            // txtNombre
            // 
            txtNombre.Font = new Font("Segoe UI", 9F);
            txtNombre.ForeColor = Color.FromArgb(40, 40, 40);
            txtNombre.Location = new Point(197, 50);
            txtNombre.Margin = new Padding(4, 5, 4, 5);
            txtNombre.Name = "txtNombre";
            txtNombre.Size = new Size(861, 31);
            txtNombre.TabIndex = 1;
            // 
            // lblNombre
            // 
            lblNombre.AutoSize = true;
            lblNombre.Font = new Font("Segoe UI", 9F);
            lblNombre.ForeColor = Color.FromArgb(40, 40, 40);
            lblNombre.Location = new Point(26, 55);
            lblNombre.Margin = new Padding(4, 0, 4, 0);
            lblNombre.Name = "lblNombre";
            lblNombre.Size = new Size(163, 25);
            lblNombre.TabIndex = 0;
            lblNombre.Text = "Nombre completo:";
            // 
            // grpTamano
            // 
            grpTamano.Controls.Add(rbFamiliar);
            grpTamano.Controls.Add(rbMediana);
            grpTamano.Controls.Add(rbPersonal);
            grpTamano.Font = new Font("Segoe UI", 9.75F, FontStyle.Bold);
            grpTamano.ForeColor = Color.FromArgb(90, 20, 20);
            grpTamano.Location = new Point(29, 383);
            grpTamano.Margin = new Padding(4, 5, 4, 5);
            grpTamano.Name = "grpTamano";
            grpTamano.Padding = new Padding(4, 5, 4, 5);
            grpTamano.Size = new Size(326, 228);
            grpTamano.TabIndex = 2;
            grpTamano.TabStop = false;
            grpTamano.Text = "Tamaño";
            // 
            // rbFamiliar
            // 
            rbFamiliar.AutoSize = true;
            rbFamiliar.Font = new Font("Segoe UI", 9F);
            rbFamiliar.ForeColor = Color.FromArgb(40, 40, 40);
            rbFamiliar.Location = new Point(29, 147);
            rbFamiliar.Margin = new Padding(4, 5, 4, 5);
            rbFamiliar.Name = "rbFamiliar";
            rbFamiliar.Size = new Size(193, 29);
            rbFamiliar.TabIndex = 2;
            rbFamiliar.TabStop = true;
            rbFamiliar.Text = "Familiar  -  RD$ 700";
            rbFamiliar.UseVisualStyleBackColor = true;
            rbFamiliar.CheckedChanged += TamanioSeleccionado;
            // 
            // rbMediana
            // 
            rbMediana.AutoSize = true;
            rbMediana.Font = new Font("Segoe UI", 9F);
            rbMediana.ForeColor = Color.FromArgb(40, 40, 40);
            rbMediana.Location = new Point(29, 97);
            rbMediana.Margin = new Padding(4, 5, 4, 5);
            rbMediana.Name = "rbMediana";
            rbMediana.Size = new Size(201, 29);
            rbMediana.TabIndex = 1;
            rbMediana.TabStop = true;
            rbMediana.Text = "Mediana  -  RD$ 450";
            rbMediana.UseVisualStyleBackColor = true;
            rbMediana.CheckedChanged += TamanioSeleccionado;
            // 
            // rbPersonal
            // 
            rbPersonal.AutoSize = true;
            rbPersonal.Font = new Font("Segoe UI", 9F);
            rbPersonal.ForeColor = Color.FromArgb(40, 40, 40);
            rbPersonal.Location = new Point(29, 47);
            rbPersonal.Margin = new Padding(4, 5, 4, 5);
            rbPersonal.Name = "rbPersonal";
            rbPersonal.Size = new Size(199, 29);
            rbPersonal.TabIndex = 0;
            rbPersonal.TabStop = true;
            rbPersonal.Text = "Personal  -  RD$ 250";
            rbPersonal.UseVisualStyleBackColor = true;
            rbPersonal.CheckedChanged += TamanioSeleccionado;
            // 
            // grpExtras
            // 
            grpExtras.Controls.Add(chkVegetales);
            grpExtras.Controls.Add(chkPepperoni);
            grpExtras.Controls.Add(chkQueso);
            grpExtras.Enabled = false;
            grpExtras.Font = new Font("Segoe UI", 9.75F, FontStyle.Bold);
            grpExtras.ForeColor = Color.FromArgb(90, 20, 20);
            grpExtras.Location = new Point(377, 385);
            grpExtras.Margin = new Padding(4, 5, 4, 5);
            grpExtras.Name = "grpExtras";
            grpExtras.Padding = new Padding(4, 5, 4, 5);
            grpExtras.Size = new Size(326, 226);
            grpExtras.TabIndex = 3;
            grpExtras.TabStop = false;
            grpExtras.Text = "Ingredientes extra";
            // 
            // chkVegetales
            // 
            chkVegetales.AutoSize = true;
            chkVegetales.Font = new Font("Segoe UI", 9F);
            chkVegetales.ForeColor = Color.FromArgb(40, 40, 40);
            chkVegetales.Location = new Point(29, 147);
            chkVegetales.Margin = new Padding(4, 5, 4, 5);
            chkVegetales.Name = "chkVegetales";
            chkVegetales.Size = new Size(199, 29);
            chkVegetales.TabIndex = 2;
            chkVegetales.Text = "Vegetales  -  RD$ 60";
            chkVegetales.UseVisualStyleBackColor = true;
            // 
            // chkPepperoni
            // 
            chkPepperoni.AutoSize = true;
            chkPepperoni.Font = new Font("Segoe UI", 9F);
            chkPepperoni.ForeColor = Color.FromArgb(40, 40, 40);
            chkPepperoni.Location = new Point(29, 97);
            chkPepperoni.Margin = new Padding(4, 5, 4, 5);
            chkPepperoni.Name = "chkPepperoni";
            chkPepperoni.Size = new Size(214, 29);
            chkPepperoni.TabIndex = 1;
            chkPepperoni.Text = "Pepperoni  -  RD$ 100";
            chkPepperoni.UseVisualStyleBackColor = true;
            // 
            // chkQueso
            // 
            chkQueso.AutoSize = true;
            chkQueso.Font = new Font("Segoe UI", 9F);
            chkQueso.ForeColor = Color.FromArgb(40, 40, 40);
            chkQueso.Location = new Point(29, 47);
            chkQueso.Margin = new Padding(4, 5, 4, 5);
            chkQueso.Name = "chkQueso";
            chkQueso.Size = new Size(219, 29);
            chkQueso.TabIndex = 0;
            chkQueso.Text = "Queso extra  -  RD$ 80";
            chkQueso.UseVisualStyleBackColor = true;
            // 
            // pnlResumen
            // 
            pnlResumen.BackColor = Color.FromArgb(252, 246, 234);
            pnlResumen.BorderStyle = BorderStyle.FixedSingle;
            pnlResumen.Controls.Add(lblTotal);
            pnlResumen.Controls.Add(lblTotalTexto);
            pnlResumen.Controls.Add(lblRecargo);
            pnlResumen.Controls.Add(lblRecargoTexto);
            pnlResumen.Controls.Add(lblDescuento);
            pnlResumen.Controls.Add(lblDescuentoTexto);
            pnlResumen.Controls.Add(lblSubtotal);
            pnlResumen.Controls.Add(lblSubtotalTexto);
            pnlResumen.Controls.Add(lblTituloResumen);
            pnlResumen.Location = new Point(29, 621);
            pnlResumen.Margin = new Padding(4, 5, 4, 5);
            pnlResumen.Name = "pnlResumen";
            pnlResumen.Size = new Size(1086, 258);
            pnlResumen.TabIndex = 5;
            pnlResumen.Visible = false;
            // 
            // lblTotal
            // 
            lblTotal.Font = new Font("Segoe UI", 14F, FontStyle.Bold);
            lblTotal.ForeColor = Color.FromArgb(140, 20, 20);
            lblTotal.Location = new Point(213, 207);
            lblTotal.Margin = new Padding(4, 0, 4, 0);
            lblTotal.Name = "lblTotal";
            lblTotal.Size = new Size(271, 50);
            lblTotal.TabIndex = 8;
            lblTotal.Text = "RD$ 0.00";
            lblTotal.TextAlign = ContentAlignment.MiddleRight;
            // 
            // lblTotalTexto
            // 
            lblTotalTexto.AutoSize = true;
            lblTotalTexto.Font = new Font("Segoe UI", 11.25F, FontStyle.Bold);
            lblTotalTexto.ForeColor = Color.FromArgb(140, 20, 20);
            lblTotalTexto.Location = new Point(23, 219);
            lblTotalTexto.Margin = new Padding(4, 0, 4, 0);
            lblTotalTexto.Name = "lblTotalTexto";
            lblTotalTexto.Size = new Size(87, 31);
            lblTotalTexto.TabIndex = 7;
            lblTotalTexto.Text = "TOTAL:";
            // 
            // lblRecargo
            // 
            lblRecargo.Font = new Font("Segoe UI", 10F);
            lblRecargo.ForeColor = Color.FromArgb(40, 40, 40);
            lblRecargo.Location = new Point(213, 155);
            lblRecargo.Margin = new Padding(4, 0, 4, 0);
            lblRecargo.Name = "lblRecargo";
            lblRecargo.Size = new Size(271, 37);
            lblRecargo.TabIndex = 6;
            lblRecargo.Text = "RD$ 0.00";
            lblRecargo.TextAlign = ContentAlignment.MiddleRight;
            // 
            // lblRecargoTexto
            // 
            lblRecargoTexto.AutoSize = true;
            lblRecargoTexto.Font = new Font("Segoe UI", 9.75F);
            lblRecargoTexto.ForeColor = Color.FromArgb(40, 40, 40);
            lblRecargoTexto.Location = new Point(29, 155);
            lblRecargoTexto.Margin = new Padding(4, 0, 4, 0);
            lblRecargoTexto.Name = "lblRecargoTexto";
            lblRecargoTexto.Size = new Size(87, 28);
            lblRecargoTexto.TabIndex = 5;
            lblRecargoTexto.Text = "Recargo:";
            // 
            // lblDescuento
            // 
            lblDescuento.Font = new Font("Segoe UI", 10F);
            lblDescuento.ForeColor = Color.FromArgb(40, 40, 40);
            lblDescuento.Location = new Point(213, 108);
            lblDescuento.Margin = new Padding(4, 0, 4, 0);
            lblDescuento.Name = "lblDescuento";
            lblDescuento.Size = new Size(271, 37);
            lblDescuento.TabIndex = 4;
            lblDescuento.Text = "RD$ 0.00";
            lblDescuento.TextAlign = ContentAlignment.MiddleRight;
            // 
            // lblDescuentoTexto
            // 
            lblDescuentoTexto.AutoSize = true;
            lblDescuentoTexto.Font = new Font("Segoe UI", 9.75F);
            lblDescuentoTexto.ForeColor = Color.FromArgb(40, 40, 40);
            lblDescuentoTexto.Location = new Point(29, 108);
            lblDescuentoTexto.Margin = new Padding(4, 0, 4, 0);
            lblDescuentoTexto.Name = "lblDescuentoTexto";
            lblDescuentoTexto.Size = new Size(140, 28);
            lblDescuentoTexto.TabIndex = 3;
            lblDescuentoTexto.Text = "Descuento 5%:";
            // 
            // lblSubtotal
            // 
            lblSubtotal.Font = new Font("Segoe UI", 10F);
            lblSubtotal.ForeColor = Color.FromArgb(40, 40, 40);
            lblSubtotal.Location = new Point(213, 65);
            lblSubtotal.Margin = new Padding(4, 0, 4, 0);
            lblSubtotal.Name = "lblSubtotal";
            lblSubtotal.Size = new Size(271, 37);
            lblSubtotal.TabIndex = 2;
            lblSubtotal.Text = "RD$ 0.00";
            lblSubtotal.TextAlign = ContentAlignment.MiddleRight;
            // 
            // lblSubtotalTexto
            // 
            lblSubtotalTexto.AutoSize = true;
            lblSubtotalTexto.Font = new Font("Segoe UI", 9.75F);
            lblSubtotalTexto.ForeColor = Color.FromArgb(40, 40, 40);
            lblSubtotalTexto.Location = new Point(29, 65);
            lblSubtotalTexto.Margin = new Padding(4, 0, 4, 0);
            lblSubtotalTexto.Name = "lblSubtotalTexto";
            lblSubtotalTexto.Size = new Size(91, 28);
            lblSubtotalTexto.TabIndex = 1;
            lblSubtotalTexto.Text = "Subtotal:";
            // 
            // lblTituloResumen
            // 
            lblTituloResumen.AutoSize = true;
            lblTituloResumen.Font = new Font("Segoe UI", 11.25F, FontStyle.Bold);
            lblTituloResumen.ForeColor = Color.FromArgb(140, 20, 20);
            lblTituloResumen.Location = new Point(23, 20);
            lblTituloResumen.Margin = new Padding(4, 0, 4, 0);
            lblTituloResumen.Name = "lblTituloResumen";
            lblTituloResumen.Size = new Size(231, 31);
            lblTituloResumen.TabIndex = 0;
            lblTituloResumen.Text = "Resumen del pedido";
            // 
            // pnlBotones
            // 
            pnlBotones.Controls.Add(btnSalir);
            pnlBotones.Controls.Add(btnLimpiar);
            pnlBotones.Controls.Add(btnCalcular);
            pnlBotones.Location = new Point(29, 889);
            pnlBotones.Margin = new Padding(4, 5, 4, 5);
            pnlBotones.Name = "pnlBotones";
            pnlBotones.Size = new Size(1086, 92);
            pnlBotones.TabIndex = 6;
            // 
            // btnSalir
            // 
            btnSalir.BackColor = Color.Gray;
            btnSalir.Cursor = Cursors.Hand;
            btnSalir.FlatAppearance.BorderSize = 0;
            btnSalir.FlatStyle = FlatStyle.Flat;
            btnSalir.Font = new Font("Segoe UI", 9.75F, FontStyle.Bold);
            btnSalir.ForeColor = Color.White;
            btnSalir.Location = new Point(657, 13);
            btnSalir.Margin = new Padding(4, 5, 4, 5);
            btnSalir.Name = "btnSalir";
            btnSalir.Size = new Size(186, 67);
            btnSalir.TabIndex = 2;
            btnSalir.Text = "Salir";
            btnSalir.UseVisualStyleBackColor = false;
            btnSalir.Click += btnSalir_Click;
            // 
            // btnLimpiar
            // 
            btnLimpiar.BackColor = Color.Gray;
            btnLimpiar.Cursor = Cursors.Hand;
            btnLimpiar.FlatAppearance.BorderSize = 0;
            btnLimpiar.FlatStyle = FlatStyle.Flat;
            btnLimpiar.Font = new Font("Segoe UI", 9.75F, FontStyle.Bold);
            btnLimpiar.ForeColor = Color.White;
            btnLimpiar.Location = new Point(450, 13);
            btnLimpiar.Margin = new Padding(4, 5, 4, 5);
            btnLimpiar.Name = "btnLimpiar";
            btnLimpiar.Size = new Size(186, 67);
            btnLimpiar.TabIndex = 1;
            btnLimpiar.Text = "Limpiar";
            btnLimpiar.UseVisualStyleBackColor = false;
            btnLimpiar.Click += btnLimpiar_Click;
            // 
            // btnCalcular
            // 
            btnCalcular.BackColor = Color.Gray;
            btnCalcular.Cursor = Cursors.Hand;
            btnCalcular.FlatAppearance.BorderSize = 0;
            btnCalcular.FlatStyle = FlatStyle.Flat;
            btnCalcular.Font = new Font("Segoe UI", 9.75F, FontStyle.Bold);
            btnCalcular.ForeColor = Color.White;
            btnCalcular.Location = new Point(243, 13);
            btnCalcular.Margin = new Padding(4, 5, 4, 5);
            btnCalcular.Name = "btnCalcular";
            btnCalcular.Size = new Size(186, 67);
            btnCalcular.TabIndex = 0;
            btnCalcular.Text = "Calcular";
            btnCalcular.UseVisualStyleBackColor = false;
            btnCalcular.Click += btnCalcular_Click;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1143, 992);
            Controls.Add(pnlBotones);
            Controls.Add(pnlResumen);
            Controls.Add(grpEntrega);
            Controls.Add(grpExtras);
            Controls.Add(grpTamano);
            Controls.Add(grpCliente);
            Controls.Add(pnlEncabezado);
            Font = new Font("Segoe UI", 9F);
            Margin = new Padding(4, 5, 4, 5);
            MaximizeBox = false;
            Name = "Form1";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Pizzería La Toscana - Pedidos";
            pnlEncabezado.ResumeLayout(false);
            pnlEncabezado.PerformLayout();
            grpEntrega.ResumeLayout(false);
            grpEntrega.PerformLayout();
            grpCliente.ResumeLayout(false);
            grpCliente.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)nudCantidad).EndInit();
            grpTamano.ResumeLayout(false);
            grpTamano.PerformLayout();
            grpExtras.ResumeLayout(false);
            grpExtras.PerformLayout();
            pnlResumen.ResumeLayout(false);
            pnlResumen.PerformLayout();
            pnlBotones.ResumeLayout(false);
            ResumeLayout(false);
        }

        #endregion

        private System.Windows.Forms.Panel pnlEncabezado;
        private System.Windows.Forms.Label lblTitulo;
        private System.Windows.Forms.Label lblSubtitulo;
        private System.Windows.Forms.GroupBox grpCliente;
        private System.Windows.Forms.Label lblNombre;
        private System.Windows.Forms.TextBox txtNombre;
        private System.Windows.Forms.Label lblTelefono;
        private System.Windows.Forms.TextBox txtTelefono;
        private System.Windows.Forms.Label lblCantidad;
        private System.Windows.Forms.NumericUpDown nudCantidad;
        private System.Windows.Forms.GroupBox grpTamano;
        private System.Windows.Forms.RadioButton rbPersonal;
        private System.Windows.Forms.RadioButton rbMediana;
        private System.Windows.Forms.RadioButton rbFamiliar;
        private System.Windows.Forms.GroupBox grpExtras;
        private System.Windows.Forms.CheckBox chkQueso;
        private System.Windows.Forms.CheckBox chkPepperoni;
        private System.Windows.Forms.CheckBox chkVegetales;
        private System.Windows.Forms.GroupBox grpEntrega;
        private System.Windows.Forms.RadioButton rbLlevar;
        private System.Windows.Forms.RadioButton rbDomicilio;
        private System.Windows.Forms.RadioButton rbLocal;
        private System.Windows.Forms.Panel pnlResumen;
        private System.Windows.Forms.Label lblTituloResumen;
        private System.Windows.Forms.Label lblSubtotalTexto;
        private System.Windows.Forms.Label lblSubtotal;
        private System.Windows.Forms.Label lblDescuentoTexto;
        private System.Windows.Forms.Label lblDescuento;
        private System.Windows.Forms.Label lblRecargoTexto;
        private System.Windows.Forms.Label lblRecargo;
        private System.Windows.Forms.Label lblTotalTexto;
        private System.Windows.Forms.Label lblTotal;
        private System.Windows.Forms.Panel pnlBotones;
        private System.Windows.Forms.Button btnCalcular;
        private System.Windows.Forms.Button btnLimpiar;
        private System.Windows.Forms.Button btnSalir;
    }
}
