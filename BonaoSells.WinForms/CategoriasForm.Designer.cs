namespace BonaoSells.WinForms
{
    partial class CategoriasForm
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
            btnBuscar = new Button();
            txtBuscar = new TextBox();
            lblBuscar = new Label();
            panelMenu = new Panel();
            lblRolUsuario = new Label();
            lblUsuarioActual = new Label();
            btnCerrarSesion = new Button();
            txtNombre = new Label();
            txtNombreCategorias = new TextBox();
            textBox1 = new TextBox();
            lblDescripcion = new Label();
            dgvProductos = new DataGridView();
            btnEliminarCategoria = new Button();
            btnNuevaCategoria = new Button();
            btnCancelarCategoria = new Button();
            btnEditarCategoria = new Button();
            panelMenu.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvProductos).BeginInit();
            SuspendLayout();
            // 
            // btnBuscar
            // 
            btnBuscar.Location = new Point(333, 33);
            btnBuscar.Name = "btnBuscar";
            btnBuscar.Size = new Size(75, 25);
            btnBuscar.TabIndex = 21;
            btnBuscar.Text = "Buscar";
            btnBuscar.UseVisualStyleBackColor = true;
            // 
            // txtBuscar
            // 
            txtBuscar.Location = new Point(64, 33);
            txtBuscar.Name = "txtBuscar";
            txtBuscar.Size = new Size(252, 25);
            txtBuscar.TabIndex = 23;
            // 
            // lblBuscar
            // 
            lblBuscar.AutoSize = true;
            lblBuscar.Location = new Point(12, 41);
            lblBuscar.Name = "lblBuscar";
            lblBuscar.Size = new Size(46, 17);
            lblBuscar.TabIndex = 22;
            lblBuscar.Text = "Buscar";
            // 
            // panelMenu
            // 
            panelMenu.Controls.Add(lblRolUsuario);
            panelMenu.Controls.Add(lblUsuarioActual);
            panelMenu.Controls.Add(btnCerrarSesion);
            panelMenu.Location = new Point(508, 12);
            panelMenu.Name = "panelMenu";
            panelMenu.Size = new Size(280, 46);
            panelMenu.TabIndex = 24;
            // 
            // lblRolUsuario
            // 
            lblRolUsuario.AutoSize = true;
            lblRolUsuario.Location = new Point(98, 14);
            lblRolUsuario.Name = "lblRolUsuario";
            lblRolUsuario.Size = new Size(43, 17);
            lblRolUsuario.TabIndex = 16;
            lblRolUsuario.Text = "label2";
            // 
            // lblUsuarioActual
            // 
            lblUsuarioActual.AutoSize = true;
            lblUsuarioActual.Location = new Point(22, 14);
            lblUsuarioActual.Name = "lblUsuarioActual";
            lblUsuarioActual.Size = new Size(43, 17);
            lblUsuarioActual.TabIndex = 15;
            lblUsuarioActual.Text = "label1";
            // 
            // btnCerrarSesion
            // 
            btnCerrarSesion.Location = new Point(168, 11);
            btnCerrarSesion.Name = "btnCerrarSesion";
            btnCerrarSesion.Size = new Size(109, 23);
            btnCerrarSesion.TabIndex = 14;
            btnCerrarSesion.Text = "Cerrar sesion";
            btnCerrarSesion.UseVisualStyleBackColor = true;
            // 
            // txtNombre
            // 
            txtNombre.AutoSize = true;
            txtNombre.Location = new Point(25, 113);
            txtNombre.Name = "txtNombre";
            txtNombre.Size = new Size(57, 17);
            txtNombre.TabIndex = 25;
            txtNombre.Text = "Nombre";
            // 
            // txtNombreCategorias
            // 
            txtNombreCategorias.Location = new Point(107, 110);
            txtNombreCategorias.Name = "txtNombreCategorias";
            txtNombreCategorias.Size = new Size(252, 25);
            txtNombreCategorias.TabIndex = 26;
            // 
            // textBox1
            // 
            textBox1.Location = new Point(107, 156);
            textBox1.Name = "textBox1";
            textBox1.Size = new Size(252, 25);
            textBox1.TabIndex = 28;
            // 
            // lblDescripcion
            // 
            lblDescripcion.AutoSize = true;
            lblDescripcion.Location = new Point(25, 159);
            lblDescripcion.Name = "lblDescripcion";
            lblDescripcion.Size = new Size(76, 17);
            lblDescripcion.TabIndex = 27;
            lblDescripcion.Text = "Descripcion";
            // 
            // dgvProductos
            // 
            dgvProductos.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvProductos.Location = new Point(365, 110);
            dgvProductos.Name = "dgvProductos";
            dgvProductos.Size = new Size(423, 328);
            dgvProductos.TabIndex = 29;
            // 
            // btnEliminarCategoria
            // 
            btnEliminarCategoria.Location = new Point(40, 274);
            btnEliminarCategoria.Name = "btnEliminarCategoria";
            btnEliminarCategoria.Size = new Size(135, 37);
            btnEliminarCategoria.TabIndex = 32;
            btnEliminarCategoria.Text = "Eliminar";
            btnEliminarCategoria.UseVisualStyleBackColor = true;
            btnEliminarCategoria.Click += btnEliminarProducto_Click;
            // 
            // btnNuevaCategoria
            // 
            btnNuevaCategoria.Location = new Point(40, 231);
            btnNuevaCategoria.Name = "btnNuevaCategoria";
            btnNuevaCategoria.Size = new Size(135, 34);
            btnNuevaCategoria.TabIndex = 31;
            btnNuevaCategoria.Text = "Crear";
            btnNuevaCategoria.UseVisualStyleBackColor = true;
            // 
            // btnCancelarCategoria
            // 
            btnCancelarCategoria.Location = new Point(195, 274);
            btnCancelarCategoria.Name = "btnCancelarCategoria";
            btnCancelarCategoria.Size = new Size(135, 37);
            btnCancelarCategoria.TabIndex = 34;
            btnCancelarCategoria.Text = "Eliminar";
            btnCancelarCategoria.UseVisualStyleBackColor = true;
            // 
            // btnEditarCategoria
            // 
            btnEditarCategoria.Location = new Point(195, 231);
            btnEditarCategoria.Name = "btnEditarCategoria";
            btnEditarCategoria.Size = new Size(135, 34);
            btnEditarCategoria.TabIndex = 33;
            btnEditarCategoria.Text = "Editar";
            btnEditarCategoria.UseVisualStyleBackColor = true;
            // 
            // CategoriasForm
            // 
            AutoScaleDimensions = new SizeF(7F, 17F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(btnCancelarCategoria);
            Controls.Add(btnEditarCategoria);
            Controls.Add(btnEliminarCategoria);
            Controls.Add(btnNuevaCategoria);
            Controls.Add(dgvProductos);
            Controls.Add(textBox1);
            Controls.Add(lblDescripcion);
            Controls.Add(txtNombreCategorias);
            Controls.Add(txtNombre);
            Controls.Add(panelMenu);
            Controls.Add(btnBuscar);
            Controls.Add(txtBuscar);
            Controls.Add(lblBuscar);
            Name = "CategoriasForm";
            Text = "CategoriasForm";
            panelMenu.ResumeLayout(false);
            panelMenu.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dgvProductos).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Button btnBuscar;
        private TextBox txtBuscar;
        private Label lblBuscar;
        private Panel panelMenu;
        private Label lblRolUsuario;
        private Label lblUsuarioActual;
        private Button btnCerrarSesion;
        private Label txtNombre;
        private TextBox txtNombreCategorias;
        private TextBox textBox1;
        private Label lblDescripcion;
        private DataGridView dgvProductos;
        private Button BtnCancelar;
        private Button btnEditar;
        private Button btnEliminarCategoria;
        private Button btnNuevaCategoria;
        private Button btnCancelarCategoria;
        private Button btnEditarCategoria;
    }
}