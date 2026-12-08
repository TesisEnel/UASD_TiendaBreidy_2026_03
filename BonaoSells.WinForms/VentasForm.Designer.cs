namespace BonaoSells.WinForms
{
    partial class VentasForm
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

        private void InitializeComponent()
        {
            lblCliente = new Label();
            cmbCliente = new ComboBox();
            lblEmpleado = new Label();
            cmbEmpleado = new ComboBox();
            lblFecha = new Label();
            dtpFecha = new DateTimePicker();
            lblComprobanteFiscal = new Label();
            txtComprobanteFiscal = new TextBox();
            lblMetodoPago = new Label();
            cmbMetodoPago = new ComboBox();
            lblBuscarProducto = new Label();
            txtBuscarProducto = new TextBox();
            btnBuscarProducto = new Button();
            btnAgregarProducto = new Button();
            btnQuitarProducto = new Button();
            dgvDetalleVenta = new DataGridView();
            lblSubtotal = new Label();
            lblItbis = new Label();
            lblTotal = new Label();
            btnGuardarVenta = new Button();
            btnCancelar = new Button();
            btnImprimir = new Button();
            ((System.ComponentModel.ISupportInitialize)dgvDetalleVenta).BeginInit();
            SuspendLayout();
            // 
            // lblCliente
            // 
            lblCliente.AutoSize = true;
            lblCliente.Location = new Point(20, 18);
            lblCliente.Name = "lblCliente";
            lblCliente.Size = new Size(49, 17);
            lblCliente.TabIndex = 0;
            lblCliente.Text = "Cliente:";
            // 
            // cmbCliente
            // 
            cmbCliente.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbCliente.FormattingEnabled = true;
            cmbCliente.Location = new Point(20, 38);
            cmbCliente.Name = "cmbCliente";
            cmbCliente.Size = new Size(250, 25);
            cmbCliente.TabIndex = 1;
            // 
            // lblEmpleado
            // 
            lblEmpleado.AutoSize = true;
            lblEmpleado.Location = new Point(290, 18);
            lblEmpleado.Name = "lblEmpleado";
            lblEmpleado.Size = new Size(65, 17);
            lblEmpleado.TabIndex = 2;
            lblEmpleado.Text = "Empleado:";
            // 
            // cmbEmpleado
            // 
            cmbEmpleado.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbEmpleado.FormattingEnabled = true;
            cmbEmpleado.Location = new Point(290, 38);
            cmbEmpleado.Name = "cmbEmpleado";
            cmbEmpleado.Size = new Size(250, 25);
            cmbEmpleado.TabIndex = 3;
            // 
            // lblFecha
            // 
            lblFecha.AutoSize = true;
            lblFecha.Location = new Point(560, 18);
            lblFecha.Name = "lblFecha";
            lblFecha.Size = new Size(44, 17);
            lblFecha.TabIndex = 4;
            lblFecha.Text = "Fecha:";
            // 
            // dtpFecha
            // 
            dtpFecha.Format = DateTimePickerFormat.Short;
            dtpFecha.Location = new Point(560, 38);
            dtpFecha.Name = "dtpFecha";
            dtpFecha.Size = new Size(160, 25);
            dtpFecha.TabIndex = 5;
            // 
            // lblComprobanteFiscal
            // 
            lblComprobanteFiscal.AutoSize = true;
            lblComprobanteFiscal.Location = new Point(20, 76);
            lblComprobanteFiscal.Name = "lblComprobanteFiscal";
            lblComprobanteFiscal.Size = new Size(124, 17);
            lblComprobanteFiscal.TabIndex = 6;
            lblComprobanteFiscal.Text = "Comprobante fiscal:";
            // 
            // txtComprobanteFiscal
            // 
            txtComprobanteFiscal.Location = new Point(20, 96);
            txtComprobanteFiscal.Name = "txtComprobanteFiscal";
            txtComprobanteFiscal.Size = new Size(250, 25);
            txtComprobanteFiscal.TabIndex = 7;
            // 
            // lblMetodoPago
            // 
            lblMetodoPago.AutoSize = true;
            lblMetodoPago.Location = new Point(290, 76);
            lblMetodoPago.Name = "lblMetodoPago";
            lblMetodoPago.Size = new Size(99, 17);
            lblMetodoPago.TabIndex = 8;
            lblMetodoPago.Text = "Método de pago:";
            // 
            // cmbMetodoPago
            // 
            cmbMetodoPago.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbMetodoPago.FormattingEnabled = true;
            cmbMetodoPago.Location = new Point(290, 96);
            cmbMetodoPago.Name = "cmbMetodoPago";
            cmbMetodoPago.Size = new Size(250, 25);
            cmbMetodoPago.TabIndex = 9;
            // 
            // lblBuscarProducto
            // 
            lblBuscarProducto.AutoSize = true;
            lblBuscarProducto.Location = new Point(20, 140);
            lblBuscarProducto.Name = "lblBuscarProducto";
            lblBuscarProducto.Size = new Size(101, 17);
            lblBuscarProducto.TabIndex = 10;
            lblBuscarProducto.Text = "Buscar producto:";
            // 
            // txtBuscarProducto
            // 
            txtBuscarProducto.Location = new Point(20, 160);
            txtBuscarProducto.Name = "txtBuscarProducto";
            txtBuscarProducto.Size = new Size(320, 25);
            txtBuscarProducto.TabIndex = 11;
            // 
            // btnBuscarProducto
            // 
            btnBuscarProducto.Location = new Point(350, 159);
            btnBuscarProducto.Name = "btnBuscarProducto";
            btnBuscarProducto.Size = new Size(110, 27);
            btnBuscarProducto.TabIndex = 12;
            btnBuscarProducto.Text = "Buscar";
            btnBuscarProducto.UseVisualStyleBackColor = true;
            // 
            // btnAgregarProducto
            // 
            btnAgregarProducto.Location = new Point(470, 159);
            btnAgregarProducto.Name = "btnAgregarProducto";
            btnAgregarProducto.Size = new Size(130, 27);
            btnAgregarProducto.TabIndex = 13;
            btnAgregarProducto.Text = "Agregar producto";
            btnAgregarProducto.UseVisualStyleBackColor = true;
            // 
            // btnQuitarProducto
            // 
            btnQuitarProducto.Location = new Point(610, 159);
            btnQuitarProducto.Name = "btnQuitarProducto";
            btnQuitarProducto.Size = new Size(125, 27);
            btnQuitarProducto.TabIndex = 14;
            btnQuitarProducto.Text = "Quitar producto";
            btnQuitarProducto.UseVisualStyleBackColor = true;
            // 
            // dgvDetalleVenta
            // 
            dgvDetalleVenta.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvDetalleVenta.Location = new Point(20, 200);
            dgvDetalleVenta.Name = "dgvDetalleVenta";
            dgvDetalleVenta.Size = new Size(880, 250);
            dgvDetalleVenta.TabIndex = 15;
            // 
            // lblSubtotal
            // 
            lblSubtotal.AutoSize = true;
            lblSubtotal.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            lblSubtotal.Location = new Point(20, 466);
            lblSubtotal.Name = "lblSubtotal";
            lblSubtotal.Size = new Size(110, 17);
            lblSubtotal.TabIndex = 16;
            lblSubtotal.Text = "Subtotal: $0.00";
            // 
            // lblItbis
            // 
            lblItbis.AutoSize = true;
            lblItbis.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            lblItbis.Location = new Point(220, 466);
            lblItbis.Name = "lblItbis";
            lblItbis.Size = new Size(88, 17);
            lblItbis.TabIndex = 17;
            lblItbis.Text = "ITBIS: $0.00";
            // 
            // lblTotal
            // 
            lblTotal.AutoSize = true;
            lblTotal.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            lblTotal.Location = new Point(400, 464);
            lblTotal.Name = "lblTotal";
            lblTotal.Size = new Size(102, 20);
            lblTotal.TabIndex = 18;
            lblTotal.Text = "Total: $0.00";
            // 
            // btnGuardarVenta
            // 
            btnGuardarVenta.Location = new Point(560, 462);
            btnGuardarVenta.Name = "btnGuardarVenta";
            btnGuardarVenta.Size = new Size(115, 34);
            btnGuardarVenta.TabIndex = 19;
            btnGuardarVenta.Text = "Guardar venta";
            btnGuardarVenta.UseVisualStyleBackColor = true;
            // 
            // btnCancelar
            // 
            btnCancelar.Location = new Point(685, 462);
            btnCancelar.Name = "btnCancelar";
            btnCancelar.Size = new Size(100, 34);
            btnCancelar.TabIndex = 20;
            btnCancelar.Text = "Cancelar";
            btnCancelar.UseVisualStyleBackColor = true;
            // 
            // btnImprimir
            // 
            btnImprimir.Location = new Point(795, 462);
            btnImprimir.Name = "btnImprimir";
            btnImprimir.Size = new Size(105, 34);
            btnImprimir.TabIndex = 21;
            btnImprimir.Text = "Imprimir";
            btnImprimir.UseVisualStyleBackColor = true;
            // 
            // VentasForm
            // 
            AutoScaleDimensions = new SizeF(7F, 17F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(920, 515);
            Controls.Add(btnImprimir);
            Controls.Add(btnCancelar);
            Controls.Add(btnGuardarVenta);
            Controls.Add(lblTotal);
            Controls.Add(lblItbis);
            Controls.Add(lblSubtotal);
            Controls.Add(dgvDetalleVenta);
            Controls.Add(btnQuitarProducto);
            Controls.Add(btnAgregarProducto);
            Controls.Add(btnBuscarProducto);
            Controls.Add(txtBuscarProducto);
            Controls.Add(lblBuscarProducto);
            Controls.Add(cmbMetodoPago);
            Controls.Add(lblMetodoPago);
            Controls.Add(txtComprobanteFiscal);
            Controls.Add(lblComprobanteFiscal);
            Controls.Add(dtpFecha);
            Controls.Add(lblFecha);
            Controls.Add(cmbEmpleado);
            Controls.Add(lblEmpleado);
            Controls.Add(cmbCliente);
            Controls.Add(lblCliente);
            Name = "VentasForm";
            Text = "BonaoSells - Registrar Ventas";
            ((System.ComponentModel.ISupportInitialize)dgvDetalleVenta).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        private Label lblCliente;
        private ComboBox cmbCliente;
        private Label lblEmpleado;
        private ComboBox cmbEmpleado;
        private Label lblFecha;
        private DateTimePicker dtpFecha;
        private Label lblComprobanteFiscal;
        private TextBox txtComprobanteFiscal;
        private Label lblMetodoPago;
        private ComboBox cmbMetodoPago;
        private Label lblBuscarProducto;
        private TextBox txtBuscarProducto;
        private Button btnBuscarProducto;
        private Button btnAgregarProducto;
        private Button btnQuitarProducto;
        private DataGridView dgvDetalleVenta;
        private Label lblSubtotal;
        private Label lblItbis;
        private Label lblTotal;
        private Button btnGuardarVenta;
        private Button btnCancelar;
        private Button btnImprimir;
    }
}
