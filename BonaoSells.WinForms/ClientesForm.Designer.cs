namespace BonaoSells.WinForms
{
    partial class ClientesForm
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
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
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            lblBuscar = new Label();
            txtBuscar = new TextBox();
            btnBuscar = new Button();
            lblNombreCompleto = new Label();
            txtNombreCompleto = new TextBox();
            lblDocumentoIdentidad = new Label();
            txtDocumentoIdentidad = new TextBox();
            lblEmail = new Label();
            txtEmail = new TextBox();
            lblTelefono = new Label();
            mtxtTelefono = new MaskedTextBox();
            lblDireccion = new Label();
            txtDireccion = new RichTextBox();
            lblFechaRegistro = new Label();
            dtpFechaRegistro = new DateTimePicker();
            lblCiudad = new Label();
            cmbCiudad = new ComboBox();
            btnNuevo = new Button();
            btnGuardar = new Button();
            btnEditar = new Button();
            btnEliminar = new Button();
            btnCancelar = new Button();
            dgvClientes = new DataGridView();
            label1 = new Label();
            ((System.ComponentModel.ISupportInitialize)dgvClientes).BeginInit();
            SuspendLayout();
            // 
            // lblBuscar
            // 
            lblBuscar.AutoSize = true;
            lblBuscar.Location = new Point(80, 19);
            lblBuscar.Name = "lblBuscar";
            lblBuscar.Size = new Size(42, 15);
            lblBuscar.TabIndex = 0;
            lblBuscar.Text = "Buscar";
            // 
            // txtBuscar
            // 
            txtBuscar.Location = new Point(80, 37);
            txtBuscar.Name = "txtBuscar";
            txtBuscar.Size = new Size(445, 23);
            txtBuscar.TabIndex = 1;
            // 
            // btnBuscar
            // 
            btnBuscar.Location = new Point(531, 36);
            btnBuscar.Name = "btnBuscar";
            btnBuscar.Size = new Size(66, 23);
            btnBuscar.TabIndex = 2;
            btnBuscar.Text = "Buscar";
            btnBuscar.UseVisualStyleBackColor = true;
            // 
            // lblNombreCompleto
            // 
            lblNombreCompleto.AutoSize = true;
            lblNombreCompleto.Location = new Point(80, 76);
            lblNombreCompleto.Name = "lblNombreCompleto";
            lblNombreCompleto.Size = new Size(107, 15);
            lblNombreCompleto.TabIndex = 3;
            lblNombreCompleto.Text = "Nombre Completo";
            // 
            // txtNombreCompleto
            // 
            txtNombreCompleto.Location = new Point(80, 94);
            txtNombreCompleto.Name = "txtNombreCompleto";
            txtNombreCompleto.Size = new Size(249, 23);
            txtNombreCompleto.TabIndex = 4;
            // 
            // lblDocumentoIdentidad
            // 
            lblDocumentoIdentidad.AutoSize = true;
            lblDocumentoIdentidad.Location = new Point(348, 76);
            lblDocumentoIdentidad.Name = "lblDocumentoIdentidad";
            lblDocumentoIdentidad.Size = new Size(139, 15);
            lblDocumentoIdentidad.TabIndex = 5;
            lblDocumentoIdentidad.Text = "Documento de Identidad";
            // 
            // txtDocumentoIdentidad
            // 
            txtDocumentoIdentidad.Location = new Point(348, 94);
            txtDocumentoIdentidad.Name = "txtDocumentoIdentidad";
            txtDocumentoIdentidad.Size = new Size(249, 23);
            txtDocumentoIdentidad.TabIndex = 6;
            // 
            // lblEmail
            // 
            lblEmail.AutoSize = true;
            lblEmail.Location = new Point(80, 128);
            lblEmail.Name = "lblEmail";
            lblEmail.Size = new Size(36, 15);
            lblEmail.TabIndex = 7;
            lblEmail.Text = "Email";
            // 
            // txtEmail
            // 
            txtEmail.Location = new Point(80, 146);
            txtEmail.Name = "txtEmail";
            txtEmail.Size = new Size(249, 23);
            txtEmail.TabIndex = 8;
            // 
            // lblTelefono
            // 
            lblTelefono.AutoSize = true;
            lblTelefono.Location = new Point(348, 128);
            lblTelefono.Name = "lblTelefono";
            lblTelefono.Size = new Size(52, 15);
            lblTelefono.TabIndex = 9;
            lblTelefono.Text = "Telefono";
            // 
            // mtxtTelefono
            // 
            mtxtTelefono.Location = new Point(348, 146);
            mtxtTelefono.Name = "mtxtTelefono";
            mtxtTelefono.Size = new Size(249, 23);
            mtxtTelefono.TabIndex = 10;
            // 
            // lblDireccion
            // 
            lblDireccion.AutoSize = true;
            lblDireccion.Location = new Point(80, 177);
            lblDireccion.Name = "lblDireccion";
            lblDireccion.Size = new Size(57, 15);
            lblDireccion.TabIndex = 11;
            lblDireccion.Text = "Dirección";
            // 
            // txtDireccion
            // 
            txtDireccion.Location = new Point(80, 203);
            txtDireccion.Name = "txtDireccion";
            txtDireccion.Size = new Size(517, 31);
            txtDireccion.TabIndex = 12;
            txtDireccion.Text = "";
            // 
            // lblFechaRegistro
            // 
            lblFechaRegistro.AutoSize = true;
            lblFechaRegistro.Location = new Point(80, 242);
            lblFechaRegistro.Name = "lblFechaRegistro";
            lblFechaRegistro.Size = new Size(84, 15);
            lblFechaRegistro.TabIndex = 13;
            lblFechaRegistro.Text = "Fecha Registro";
            // 
            // dtpFechaRegistro
            // 
            dtpFechaRegistro.Location = new Point(80, 260);
            dtpFechaRegistro.Name = "dtpFechaRegistro";
            dtpFechaRegistro.Size = new Size(249, 23);
            dtpFechaRegistro.TabIndex = 14;
            // 
            // lblCiudad
            // 
            lblCiudad.AutoSize = true;
            lblCiudad.Location = new Point(355, 242);
            lblCiudad.Name = "lblCiudad";
            lblCiudad.Size = new Size(45, 15);
            lblCiudad.TabIndex = 15;
            lblCiudad.Text = "Ciudad";
            // 
            // cmbCiudad
            // 
            cmbCiudad.FormattingEnabled = true;
            cmbCiudad.Location = new Point(348, 260);
            cmbCiudad.Name = "cmbCiudad";
            cmbCiudad.Size = new Size(249, 23);
            cmbCiudad.TabIndex = 16;
            // 
            // btnNuevo
            // 
            btnNuevo.Location = new Point(80, 303);
            btnNuevo.Name = "btnNuevo";
            btnNuevo.Size = new Size(75, 21);
            btnNuevo.TabIndex = 17;
            btnNuevo.Text = "Nuevo";
            btnNuevo.UseVisualStyleBackColor = true;
            // 
            // btnGuardar
            // 
            btnGuardar.Location = new Point(181, 303);
            btnGuardar.Name = "btnGuardar";
            btnGuardar.Size = new Size(75, 21);
            btnGuardar.TabIndex = 18;
            btnGuardar.Text = "Guardar";
            btnGuardar.UseVisualStyleBackColor = true;
            // 
            // btnEditar
            // 
            btnEditar.Location = new Point(305, 303);
            btnEditar.Name = "btnEditar";
            btnEditar.Size = new Size(75, 21);
            btnEditar.TabIndex = 19;
            btnEditar.Text = "Editar";
            btnEditar.UseVisualStyleBackColor = true;
            // 
            // btnEliminar
            // 
            btnEliminar.Location = new Point(412, 303);
            btnEliminar.Name = "btnEliminar";
            btnEliminar.Size = new Size(75, 21);
            btnEliminar.TabIndex = 20;
            btnEliminar.Text = "Eliminar";
            btnEliminar.UseVisualStyleBackColor = true;
            // 
            // btnCancelar
            // 
            btnCancelar.Location = new Point(522, 303);
            btnCancelar.Name = "btnCancelar";
            btnCancelar.Size = new Size(75, 21);
            btnCancelar.TabIndex = 21;
            btnCancelar.Text = "Cancelar";
            btnCancelar.UseVisualStyleBackColor = true;
            // 
            // dgvClientes
            // 
            dgvClientes.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvClientes.Location = new Point(80, 375);
            dgvClientes.Name = "dgvClientes";
            dgvClientes.Size = new Size(517, 150);
            dgvClientes.TabIndex = 22;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(81, 357);
            label1.Name = "label1";
            label1.Size = new Size(106, 15);
            label1.TabIndex = 23;
            label1.Text = "Listado de Clientes";
            // 
            // ClientesForm
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(696, 537);
            Controls.Add(label1);
            Controls.Add(dgvClientes);
            Controls.Add(btnCancelar);
            Controls.Add(btnEliminar);
            Controls.Add(btnEditar);
            Controls.Add(btnGuardar);
            Controls.Add(btnNuevo);
            Controls.Add(cmbCiudad);
            Controls.Add(lblCiudad);
            Controls.Add(dtpFechaRegistro);
            Controls.Add(lblFechaRegistro);
            Controls.Add(txtDireccion);
            Controls.Add(lblDireccion);
            Controls.Add(mtxtTelefono);
            Controls.Add(lblTelefono);
            Controls.Add(txtEmail);
            Controls.Add(lblEmail);
            Controls.Add(txtDocumentoIdentidad);
            Controls.Add(lblDocumentoIdentidad);
            Controls.Add(txtNombreCompleto);
            Controls.Add(lblNombreCompleto);
            Controls.Add(btnBuscar);
            Controls.Add(txtBuscar);
            Controls.Add(lblBuscar);
            Name = "ClientesForm";
            Text = "ClientesForm";
            ((System.ComponentModel.ISupportInitialize)dgvClientes).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblBuscar;
        private TextBox txtBuscar;
        private Button btnBuscar;
        private Label lblNombreCompleto;
        private TextBox txtNombreCompleto;
        private Label lblDocumentoIdentidad;
        private TextBox txtDocumentoIdentidad;
        private Label lblEmail;
        private TextBox txtEmail;
        private Label lblTelefono;
        private MaskedTextBox mtxtTelefono;
        private Label lblDireccion;
        private RichTextBox txtDireccion;
        private Label lblFechaRegistro;
        private DateTimePicker dtpFechaRegistro;
        private Label lblCiudad;
        private ComboBox cmbCiudad;
        private Button btnNuevo;
        private Button btnGuardar;
        private Button btnEditar;
        private Button btnEliminar;
        private Button btnCancelar;
        private DataGridView dgvClientes;
        private Label label1;
    }
}