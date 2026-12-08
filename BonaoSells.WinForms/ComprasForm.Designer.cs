namespace BonaoSells.WinForms
{
    partial class ComprasForm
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
            lblProveedor = new Label();
            cmbProveedor = new ComboBox();
            lblEmpleado = new Label();
            cmbEmpleado = new ComboBox();
            lblFecha = new Label();
            dtpFecha = new DateTimePicker();
            lblEstado = new Label();
            cmbEstado = new ComboBox();
            lblBuscarProducto = new Label();
            txtBuscarProducto = new TextBox();
            btnBuscarProducto = new Button();
            btnAgregarProducto = new Button();
            btnQuitarProducto = new Button();
            dgvDetalleCompra = new DataGridView();
            lblTotal = new Label();
            btnGuardarCompra = new Button();
            btnCancelar = new Button();
            btnActualizarInventario = new Button();
            ((System.ComponentModel.ISupportInitialize)dgvDetalleCompra).BeginInit();
            SuspendLayout();
            // 
            // lblProveedor
            // 
            lblProveedor.AutoSize = true;
            lblProveedor.Location = new Point(20, 18);
            lblProveedor.Name = "lblProveedor";
            lblProveedor.Size = new Size(68, 17);
            lblProveedor.TabIndex = 0;
            lblProveedor.Text = "Proveedor:";
            // 
            // cmbProveedor
            // 
            cmbProveedor.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbProveedor.FormattingEnabled = true;
            cmbProveedor.Location = new Point(20, 38);
            cmbProveedor.Name = "cmbProveedor";
            cmbProveedor.Size = new Size(250, 25);
            cmbProveedor.TabIndex = 1;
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
            dtpFecha.Size = new Size(150, 25);
            dtpFecha.TabIndex = 5;
            // 
            // lblEstado
            // 
            lblEstado.AutoSize = true;
            lblEstado.Location = new Point(730, 18);
            lblEstado.Name = "lblEstado";
            lblEstado.Size = new Size(49, 17);
            lblEstado.TabIndex = 6;
            lblEstado.Text = "Estado:";
            // 
            // cmbEstado
            // 
            cmbEstado.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbEstado.FormattingEnabled = true;
            cmbEstado.Location = new Point(730, 38);
            cmbEstado.Name = "cmbEstado";
            cmbEstado.Size = new Size(170, 25);
            cmbEstado.TabIndex = 7;
            // 
            // lblBuscarProducto
            // 
            lblBuscarProducto.AutoSize = true;
            lblBuscarProducto.Location = new Point(20, 82);
            lblBuscarProducto.Name = "lblBuscarProducto";
            lblBuscarProducto.Size = new Size(101, 17);
            lblBuscarProducto.TabIndex = 8;
            lblBuscarProducto.Text = "Buscar producto:";
            // 
            // txtBuscarProducto
            // 
            txtBuscarProducto.Location = new Point(20, 102);
            txtBuscarProducto.Name = "txtBuscarProducto";
            txtBuscarProducto.Size = new Size(320, 25);
            txtBuscarProducto.TabIndex = 9;
            // 
            // btnBuscarProducto
            // 
            btnBuscarProducto.Location = new Point(350, 101);
            btnBuscarProducto.Name = "btnBuscarProducto";
            btnBuscarProducto.Size = new Size(110, 27);
            btnBuscarProducto.TabIndex = 10;
            btnBuscarProducto.Text = "Buscar";
            btnBuscarProducto.UseVisualStyleBackColor = true;
            // 
            // btnAgregarProducto
            // 
            btnAgregarProducto.Location = new Point(470, 101);
            btnAgregarProducto.Name = "btnAgregarProducto";
            btnAgregarProducto.Size = new Size(130, 27);
            btnAgregarProducto.TabIndex = 11;
            btnAgregarProducto.Text = "Agregar producto";
            btnAgregarProducto.UseVisualStyleBackColor = true;
            // 
            // btnQuitarProducto
            // 
            btnQuitarProducto.Location = new Point(610, 101);
            btnQuitarProducto.Name = "btnQuitarProducto";
            btnQuitarProducto.Size = new Size(125, 27);
            btnQuitarProducto.TabIndex = 12;
            btnQuitarProducto.Text = "Quitar producto";
            btnQuitarProducto.UseVisualStyleBackColor = true;
            // 
            // dgvDetalleCompra
            // 
            dgvDetalleCompra.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvDetalleCompra.Location = new Point(20, 144);
            dgvDetalleCompra.Name = "dgvDetalleCompra";
            dgvDetalleCompra.Size = new Size(880, 275);
            dgvDetalleCompra.TabIndex = 13;
            // 
            // lblTotal
            // 
            lblTotal.AutoSize = true;
            lblTotal.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            lblTotal.Location = new Point(20, 438);
            lblTotal.Name = "lblTotal";
            lblTotal.Size = new Size(102, 20);
            lblTotal.TabIndex = 14;
            lblTotal.Text = "Total: $0.00";
            // 
            // btnGuardarCompra
            // 
            btnGuardarCompra.Location = new Point(470, 434);
            btnGuardarCompra.Name = "btnGuardarCompra";
            btnGuardarCompra.Size = new Size(130, 34);
            btnGuardarCompra.TabIndex = 15;
            btnGuardarCompra.Text = "Guardar compra";
            btnGuardarCompra.UseVisualStyleBackColor = true;
            // 
            // btnCancelar
            // 
            btnCancelar.Location = new Point(610, 434);
            btnCancelar.Name = "btnCancelar";
            btnCancelar.Size = new Size(110, 34);
            btnCancelar.TabIndex = 16;
            btnCancelar.Text = "Cancelar";
            btnCancelar.UseVisualStyleBackColor = true;
            // 
            // btnActualizarInventario
            // 
            btnActualizarInventario.Location = new Point(730, 434);
            btnActualizarInventario.Name = "btnActualizarInventario";
            btnActualizarInventario.Size = new Size(170, 34);
            btnActualizarInventario.TabIndex = 17;
            btnActualizarInventario.Text = "Actualizar inventario";
            btnActualizarInventario.UseVisualStyleBackColor = true;
            // 
            // ComprasForm
            // 
            AutoScaleDimensions = new SizeF(7F, 17F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(920, 490);
            Controls.Add(btnActualizarInventario);
            Controls.Add(btnCancelar);
            Controls.Add(btnGuardarCompra);
            Controls.Add(lblTotal);
            Controls.Add(dgvDetalleCompra);
            Controls.Add(btnQuitarProducto);
            Controls.Add(btnAgregarProducto);
            Controls.Add(btnBuscarProducto);
            Controls.Add(txtBuscarProducto);
            Controls.Add(lblBuscarProducto);
            Controls.Add(cmbEstado);
            Controls.Add(lblEstado);
            Controls.Add(dtpFecha);
            Controls.Add(lblFecha);
            Controls.Add(cmbEmpleado);
            Controls.Add(lblEmpleado);
            Controls.Add(cmbProveedor);
            Controls.Add(lblProveedor);
            Name = "ComprasForm";
            Text = "BonaoSells - Registrar Compras";
            ((System.ComponentModel.ISupportInitialize)dgvDetalleCompra).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        private Label lblProveedor;
        private ComboBox cmbProveedor;
        private Label lblEmpleado;
        private ComboBox cmbEmpleado;
        private Label lblFecha;
        private DateTimePicker dtpFecha;
        private Label lblEstado;
        private ComboBox cmbEstado;
        private Label lblBuscarProducto;
        private TextBox txtBuscarProducto;
        private Button btnBuscarProducto;
        private Button btnAgregarProducto;
        private Button btnQuitarProducto;
        private DataGridView dgvDetalleCompra;
        private Label lblTotal;
        private Button btnGuardarCompra;
        private Button btnCancelar;
        private Button btnActualizarInventario;
    }
}
