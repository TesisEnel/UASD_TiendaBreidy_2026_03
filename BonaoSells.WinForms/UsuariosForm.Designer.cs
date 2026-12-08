namespace BonaoSells.WinForms
{
    partial class UsuariosForm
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
            lblBuscar = new Label();
            txtBuscar = new TextBox();
            btnBuscar = new Button();
            lblNombreUsuario = new Label();
            txtNombreUsuario = new TextBox();
            lblEmpleado = new Label();
            cmbEmpleado = new ComboBox();
            lblEstado = new Label();
            cmbEstado = new ComboBox();
            btnNuevo = new Button();
            btnGuardar = new Button();
            btnEditar = new Button();
            btnActivar = new Button();
            btnDesactivar = new Button();
            btnEliminar = new Button();
            dgvUsuarios = new DataGridView();
            ((System.ComponentModel.ISupportInitialize)dgvUsuarios).BeginInit();
            SuspendLayout();
            // 
            // lblBuscar
            // 
            lblBuscar.AutoSize = true;
            lblBuscar.Location = new Point(20, 22);
            lblBuscar.Name = "lblBuscar";
            lblBuscar.Size = new Size(46, 17);
            lblBuscar.TabIndex = 0;
            lblBuscar.Text = "Buscar:";
            // 
            // txtBuscar
            // 
            txtBuscar.Location = new Point(74, 18);
            txtBuscar.Name = "txtBuscar";
            txtBuscar.Size = new Size(260, 25);
            txtBuscar.TabIndex = 1;
            // 
            // btnBuscar
            // 
            btnBuscar.Location = new Point(344, 17);
            btnBuscar.Name = "btnBuscar";
            btnBuscar.Size = new Size(90, 27);
            btnBuscar.TabIndex = 2;
            btnBuscar.Text = "Buscar";
            btnBuscar.UseVisualStyleBackColor = true;
            // 
            // lblNombreUsuario
            // 
            lblNombreUsuario.AutoSize = true;
            lblNombreUsuario.Location = new Point(20, 74);
            lblNombreUsuario.Name = "lblNombreUsuario";
            lblNombreUsuario.Size = new Size(105, 17);
            lblNombreUsuario.TabIndex = 3;
            lblNombreUsuario.Text = "Nombre usuario:";
            // 
            // txtNombreUsuario
            // 
            txtNombreUsuario.Location = new Point(20, 96);
            txtNombreUsuario.Name = "txtNombreUsuario";
            txtNombreUsuario.Size = new Size(260, 25);
            txtNombreUsuario.TabIndex = 4;
            // 
            // lblEmpleado
            // 
            lblEmpleado.AutoSize = true;
            lblEmpleado.Location = new Point(20, 134);
            lblEmpleado.Name = "lblEmpleado";
            lblEmpleado.Size = new Size(65, 17);
            lblEmpleado.TabIndex = 5;
            lblEmpleado.Text = "Empleado:";
            // 
            // cmbEmpleado
            // 
            cmbEmpleado.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbEmpleado.FormattingEnabled = true;
            cmbEmpleado.Location = new Point(20, 156);
            cmbEmpleado.Name = "cmbEmpleado";
            cmbEmpleado.Size = new Size(260, 25);
            cmbEmpleado.TabIndex = 6;
            // 
            // lblEstado
            // 
            lblEstado.AutoSize = true;
            lblEstado.Location = new Point(20, 194);
            lblEstado.Name = "lblEstado";
            lblEstado.Size = new Size(49, 17);
            lblEstado.TabIndex = 7;
            lblEstado.Text = "Estado:";
            // 
            // cmbEstado
            // 
            cmbEstado.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbEstado.FormattingEnabled = true;
            cmbEstado.Location = new Point(20, 216);
            cmbEstado.Name = "cmbEstado";
            cmbEstado.Size = new Size(260, 25);
            cmbEstado.TabIndex = 8;
            // 
            // btnNuevo
            // 
            btnNuevo.Location = new Point(20, 265);
            btnNuevo.Name = "btnNuevo";
            btnNuevo.Size = new Size(124, 34);
            btnNuevo.TabIndex = 9;
            btnNuevo.Text = "Nuevo";
            btnNuevo.UseVisualStyleBackColor = true;
            // 
            // btnGuardar
            // 
            btnGuardar.Location = new Point(156, 265);
            btnGuardar.Name = "btnGuardar";
            btnGuardar.Size = new Size(124, 34);
            btnGuardar.TabIndex = 10;
            btnGuardar.Text = "Guardar";
            btnGuardar.UseVisualStyleBackColor = true;
            // 
            // btnEditar
            // 
            btnEditar.Location = new Point(20, 308);
            btnEditar.Name = "btnEditar";
            btnEditar.Size = new Size(124, 34);
            btnEditar.TabIndex = 11;
            btnEditar.Text = "Editar";
            btnEditar.UseVisualStyleBackColor = true;
            // 
            // btnEliminar
            // 
            btnEliminar.Location = new Point(156, 308);
            btnEliminar.Name = "btnEliminar";
            btnEliminar.Size = new Size(124, 34);
            btnEliminar.TabIndex = 12;
            btnEliminar.Text = "Eliminar";
            btnEliminar.UseVisualStyleBackColor = true;
            // 
            // btnActivar
            // 
            btnActivar.Location = new Point(20, 351);
            btnActivar.Name = "btnActivar";
            btnActivar.Size = new Size(124, 34);
            btnActivar.TabIndex = 13;
            btnActivar.Text = "Activar";
            btnActivar.UseVisualStyleBackColor = true;
            // 
            // btnDesactivar
            // 
            btnDesactivar.Location = new Point(156, 351);
            btnDesactivar.Name = "btnDesactivar";
            btnDesactivar.Size = new Size(124, 34);
            btnDesactivar.TabIndex = 14;
            btnDesactivar.Text = "Desactivar";
            btnDesactivar.UseVisualStyleBackColor = true;
            // 
            // dgvUsuarios
            // 
            dgvUsuarios.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvUsuarios.Location = new Point(304, 64);
            dgvUsuarios.Name = "dgvUsuarios";
            dgvUsuarios.Size = new Size(570, 370);
            dgvUsuarios.TabIndex = 15;
            // 
            // UsuariosForm
            // 
            AutoScaleDimensions = new SizeF(7F, 17F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(896, 460);
            Controls.Add(dgvUsuarios);
            Controls.Add(btnDesactivar);
            Controls.Add(btnActivar);
            Controls.Add(btnEliminar);
            Controls.Add(btnEditar);
            Controls.Add(btnGuardar);
            Controls.Add(btnNuevo);
            Controls.Add(cmbEstado);
            Controls.Add(lblEstado);
            Controls.Add(cmbEmpleado);
            Controls.Add(lblEmpleado);
            Controls.Add(txtNombreUsuario);
            Controls.Add(lblNombreUsuario);
            Controls.Add(btnBuscar);
            Controls.Add(txtBuscar);
            Controls.Add(lblBuscar);
            Name = "UsuariosForm";
            Text = "BonaoSells - Administrar Usuarios";
            ((System.ComponentModel.ISupportInitialize)dgvUsuarios).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        private Label lblBuscar;
        private TextBox txtBuscar;
        private Button btnBuscar;
        private Label lblNombreUsuario;
        private TextBox txtNombreUsuario;
        private Label lblEmpleado;
        private ComboBox cmbEmpleado;
        private Label lblEstado;
        private ComboBox cmbEstado;
        private Button btnNuevo;
        private Button btnGuardar;
        private Button btnEditar;
        private Button btnActivar;
        private Button btnDesactivar;
        private Button btnEliminar;
        private DataGridView dgvUsuarios;
    }
}
