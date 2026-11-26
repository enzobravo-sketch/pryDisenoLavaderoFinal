namespace pryDisenoLavadero
{
    partial class frmLavados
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
            grbDatosDelLavado = new GroupBox();
            btnLimpiar = new Button();
            btnCalcular = new Button();
            chbClienteFrecuente = new CheckBox();
            grbEntrega = new GroupBox();
            rdbExpres = new RadioButton();
            rdbNormal = new RadioButton();
            cmbServicio = new ComboBox();
            txtCantidad = new TextBox();
            txtPatente = new TextBox();
            txtNombre = new TextBox();
            lblCantVehiculos = new Label();
            lblServicio = new Label();
            lblPatente = new Label();
            lblNombre = new Label();
            grbImporte = new GroupBox();
            lblResultadoTotal = new Label();
            lblResultadoDescuento = new Label();
            lblResultadoRecargo = new Label();
            lblResultadoSubtotal = new Label();
            lblTotal = new Label();
            lblDesceunto = new Label();
            lblRecargo = new Label();
            lblSubtotal = new Label();
            grbDatosDelLavado.SuspendLayout();
            grbEntrega.SuspendLayout();
            grbImporte.SuspendLayout();
            SuspendLayout();
            // 
            // grbDatosDelLavado
            // 
            grbDatosDelLavado.Controls.Add(btnLimpiar);
            grbDatosDelLavado.Controls.Add(btnCalcular);
            grbDatosDelLavado.Controls.Add(chbClienteFrecuente);
            grbDatosDelLavado.Controls.Add(grbEntrega);
            grbDatosDelLavado.Controls.Add(cmbServicio);
            grbDatosDelLavado.Controls.Add(txtCantidad);
            grbDatosDelLavado.Controls.Add(txtPatente);
            grbDatosDelLavado.Controls.Add(txtNombre);
            grbDatosDelLavado.Controls.Add(lblCantVehiculos);
            grbDatosDelLavado.Controls.Add(lblServicio);
            grbDatosDelLavado.Controls.Add(lblPatente);
            grbDatosDelLavado.Controls.Add(lblNombre);
            grbDatosDelLavado.Location = new Point(23, 12);
            grbDatosDelLavado.Name = "grbDatosDelLavado";
            grbDatosDelLavado.Size = new Size(255, 315);
            grbDatosDelLavado.TabIndex = 0;
            grbDatosDelLavado.TabStop = false;
            grbDatosDelLavado.Text = "Datos de lavado";
            // 
            // btnLimpiar
            // 
            btnLimpiar.Location = new Point(142, 271);
            btnLimpiar.Name = "btnLimpiar";
            btnLimpiar.Size = new Size(75, 23);
            btnLimpiar.TabIndex = 11;
            btnLimpiar.Text = "Limpiar";
            btnLimpiar.UseVisualStyleBackColor = true;
            btnLimpiar.Click += btnLimpiar_Click;
            // 
            // btnCalcular
            // 
            btnCalcular.Location = new Point(30, 271);
            btnCalcular.Name = "btnCalcular";
            btnCalcular.Size = new Size(75, 23);
            btnCalcular.TabIndex = 10;
            btnCalcular.Text = "Calcular";
            btnCalcular.UseVisualStyleBackColor = true;
            btnCalcular.Click += btnCalcular_Click;
            // 
            // chbClienteFrecuente
            // 
            chbClienteFrecuente.AutoSize = true;
            chbClienteFrecuente.Location = new Point(20, 237);
            chbClienteFrecuente.Name = "chbClienteFrecuente";
            chbClienteFrecuente.Size = new Size(176, 19);
            chbClienteFrecuente.TabIndex = 9;
            chbClienteFrecuente.Text = "Cliente Frecuente ( 5% extra)";
            chbClienteFrecuente.UseVisualStyleBackColor = true;
            // 
            // grbEntrega
            // 
            grbEntrega.Controls.Add(rdbExpres);
            grbEntrega.Controls.Add(rdbNormal);
            grbEntrega.Location = new Point(30, 178);
            grbEntrega.Name = "grbEntrega";
            grbEntrega.Size = new Size(196, 43);
            grbEntrega.TabIndex = 8;
            grbEntrega.TabStop = false;
            grbEntrega.Text = "Entrega";
            // 
            // rdbExpres
            // 
            rdbExpres.AutoSize = true;
            rdbExpres.Location = new Point(90, 15);
            rdbExpres.Name = "rdbExpres";
            rdbExpres.Size = new Size(102, 19);
            rdbExpres.TabIndex = 1;
            rdbExpres.TabStop = true;
            rdbExpres.Text = "Expres (+ 25%)";
            rdbExpres.UseVisualStyleBackColor = true;
            // 
            // rdbNormal
            // 
            rdbNormal.AutoSize = true;
            rdbNormal.Location = new Point(15, 15);
            rdbNormal.Name = "rdbNormal";
            rdbNormal.Size = new Size(65, 19);
            rdbNormal.TabIndex = 0;
            rdbNormal.TabStop = true;
            rdbNormal.Text = "Normal";
            rdbNormal.UseVisualStyleBackColor = true;
            // 
            // cmbServicio
            // 
            cmbServicio.FormattingEnabled = true;
            cmbServicio.Items.AddRange(new object[] { "Lavado exterior", "Lavado completo", "Lavado con encerado" });
            cmbServicio.Location = new Point(120, 104);
            cmbServicio.Name = "cmbServicio";
            cmbServicio.Size = new Size(115, 23);
            cmbServicio.TabIndex = 7;
            // 
            // txtCantidad
            // 
            txtCantidad.Location = new Point(120, 138);
            txtCantidad.Name = "txtCantidad";
            txtCantidad.Size = new Size(34, 23);
            txtCantidad.TabIndex = 6;
            txtCantidad.TextChanged += txtCantidad_TextChanged;
            txtCantidad.KeyPress += txtCantidad_KeyPress;
            // 
            // txtPatente
            // 
            txtPatente.Location = new Point(120, 69);
            txtPatente.Name = "txtPatente";
            txtPatente.Size = new Size(68, 23);
            txtPatente.TabIndex = 5;
            // 
            // txtNombre
            // 
            txtNombre.Location = new Point(120, 32);
            txtNombre.Name = "txtNombre";
            txtNombre.Size = new Size(124, 23);
            txtNombre.TabIndex = 4;
            txtNombre.TextChanged += txtNombre_TextChanged;
            txtNombre.KeyPress += txtNombre_KeyPress;
            // 
            // lblCantVehiculos
            // 
            lblCantVehiculos.AutoSize = true;
            lblCantVehiculos.Location = new Point(20, 141);
            lblCantVehiculos.Name = "lblCantVehiculos";
            lblCantVehiculos.Size = new Size(90, 15);
            lblCantVehiculos.TabIndex = 3;
            lblCantVehiculos.Text = "Cantidad (1 a 5)";
            // 
            // lblServicio
            // 
            lblServicio.AutoSize = true;
            lblServicio.Location = new Point(20, 107);
            lblServicio.Name = "lblServicio";
            lblServicio.Size = new Size(48, 15);
            lblServicio.TabIndex = 2;
            lblServicio.Text = "Servicio";
            // 
            // lblPatente
            // 
            lblPatente.AutoSize = true;
            lblPatente.Location = new Point(20, 72);
            lblPatente.Name = "lblPatente";
            lblPatente.Size = new Size(47, 15);
            lblPatente.TabIndex = 1;
            lblPatente.Text = "Patente";
            // 
            // lblNombre
            // 
            lblNombre.AutoSize = true;
            lblNombre.Location = new Point(20, 35);
            lblNombre.Name = "lblNombre";
            lblNombre.Size = new Size(51, 15);
            lblNombre.TabIndex = 0;
            lblNombre.Text = "Nombre";
            // 
            // grbImporte
            // 
            grbImporte.Controls.Add(lblResultadoTotal);
            grbImporte.Controls.Add(lblResultadoDescuento);
            grbImporte.Controls.Add(lblResultadoRecargo);
            grbImporte.Controls.Add(lblResultadoSubtotal);
            grbImporte.Controls.Add(lblTotal);
            grbImporte.Controls.Add(lblDesceunto);
            grbImporte.Controls.Add(lblRecargo);
            grbImporte.Controls.Add(lblSubtotal);
            grbImporte.Location = new Point(23, 345);
            grbImporte.Name = "grbImporte";
            grbImporte.Size = new Size(255, 145);
            grbImporte.TabIndex = 1;
            grbImporte.TabStop = false;
            grbImporte.Text = "Importe";
            // 
            // lblResultadoTotal
            // 
            lblResultadoTotal.AutoSize = true;
            lblResultadoTotal.Location = new Point(142, 117);
            lblResultadoTotal.Name = "lblResultadoTotal";
            lblResultadoTotal.Size = new Size(0, 15);
            lblResultadoTotal.TabIndex = 9;
            // 
            // lblResultadoDescuento
            // 
            lblResultadoDescuento.AutoSize = true;
            lblResultadoDescuento.Location = new Point(142, 87);
            lblResultadoDescuento.Name = "lblResultadoDescuento";
            lblResultadoDescuento.Size = new Size(0, 15);
            lblResultadoDescuento.TabIndex = 8;
            // 
            // lblResultadoRecargo
            // 
            lblResultadoRecargo.AutoSize = true;
            lblResultadoRecargo.Location = new Point(142, 60);
            lblResultadoRecargo.Name = "lblResultadoRecargo";
            lblResultadoRecargo.Size = new Size(0, 15);
            lblResultadoRecargo.TabIndex = 7;
            // 
            // lblResultadoSubtotal
            // 
            lblResultadoSubtotal.AutoSize = true;
            lblResultadoSubtotal.Location = new Point(142, 31);
            lblResultadoSubtotal.Name = "lblResultadoSubtotal";
            lblResultadoSubtotal.Size = new Size(0, 15);
            lblResultadoSubtotal.TabIndex = 6;
            // 
            // lblTotal
            // 
            lblTotal.AutoSize = true;
            lblTotal.Location = new Point(20, 117);
            lblTotal.Name = "lblTotal";
            lblTotal.Size = new Size(75, 15);
            lblTotal.TabIndex = 5;
            lblTotal.Text = "Total a pagar";
            // 
            // lblDesceunto
            // 
            lblDesceunto.AutoSize = true;
            lblDesceunto.Location = new Point(20, 87);
            lblDesceunto.Name = "lblDesceunto";
            lblDesceunto.Size = new Size(63, 15);
            lblDesceunto.TabIndex = 4;
            lblDesceunto.Text = "Descuento";
            // 
            // lblRecargo
            // 
            lblRecargo.AutoSize = true;
            lblRecargo.Location = new Point(20, 60);
            lblRecargo.Name = "lblRecargo";
            lblRecargo.Size = new Size(50, 15);
            lblRecargo.TabIndex = 3;
            lblRecargo.Text = "Recargo";
            // 
            // lblSubtotal
            // 
            lblSubtotal.AutoSize = true;
            lblSubtotal.Location = new Point(20, 31);
            lblSubtotal.Name = "lblSubtotal";
            lblSubtotal.Size = new Size(51, 15);
            lblSubtotal.TabIndex = 2;
            lblSubtotal.Text = "Subtotal";
            // 
            // frmLavados
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(304, 525);
            Controls.Add(grbImporte);
            Controls.Add(grbDatosDelLavado);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            MaximizeBox = false;
            Name = "frmLavados";
            ShowInTaskbar = false;
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Lavados";
            grbDatosDelLavado.ResumeLayout(false);
            grbDatosDelLavado.PerformLayout();
            grbEntrega.ResumeLayout(false);
            grbEntrega.PerformLayout();
            grbImporte.ResumeLayout(false);
            grbImporte.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        public GroupBox grbDatosDelLavado;
        private GroupBox grbEntrega;
        private RadioButton rdbNormal;
        private ComboBox cmbServicio;
        private TextBox txtCantidad;
        private TextBox txtPatente;
        private TextBox txtNombre;
        private Label lblCantVehiculos;
        private Label lblServicio;
        private Label lblPatente;
        private Label lblNombre;
        private Button btnLimpiar;
        private Button btnCalcular;
        private CheckBox chbClienteFrecuente;
        private RadioButton rdbExpres;
        private GroupBox grbImporte;
        private Label lblTotal;
        private Label lblDesceunto;
        private Label lblRecargo;
        private Label lblSubtotal;
        private Label lblResultadoTotal;
        private Label lblResultadoDescuento;
        private Label lblResultadoRecargo;
        private Label lblResultadoSubtotal;
    }
}
