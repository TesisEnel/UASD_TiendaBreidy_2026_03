namespace BonaoSells.WinForms
{
    partial class ProductosForm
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
            panelMenu = new Panel();
            lblRolUsuario = new Label();
            lblUsuarioActual = new Label();
            btnCerrarSesion = new Button();
            panelBusqueda = new Panel();
            dgvProductos = new DataGridView();
            BtnCancelar = new Button();
            btnEditar = new Button();
            btnEliminarProducto = new Button();
            btnNuevoProducto = new Button();
            grpDatosProducto = new GroupBox();
            lblMarca = new Label();
            lblCategoria = new Label();
            lblPrecio = new Label();
            lblStock = new Label();
            lblCosto = new Label();
            lblDescripcion = new Label();
            groupBox1 = new GroupBox();
            txtDescripcion = new TextBox();
            txtSKU = new TextBox();
            txtNombre = new Label();
            SKU = new Label();
            btnBuscar = new Button();
            txtBuscar = new TextBox();
            lblBuscar = new Label();
            panelMenu.SuspendLayout();
            panelBusqueda.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvProductos).BeginInit();
            grpDatosProducto.SuspendLayout();
            SuspendLayout();
            // 
            // panelMenu
            // 
            panelMenu.Controls.Add(lblRolUsuario);
            panelMenu.Controls.Add(lblUsuarioActual);
            panelMenu.Controls.Add(btnCerrarSesion);
            panelMenu.Location = new Point(1089, 12);
            panelMenu.Name = "panelMenu";
            panelMenu.Size = new Size(280, 46);
            panelMenu.TabIndex = 19;
            // 
            // lblRolUsuario
            // 
            lblRolUsuario.AutoSize = true;
            lblRolUsuario.Location = new Point(98, 14);
            lblRolUsuario.Name = "lblRolUsuario";
            lblRolUsuario.Size = new Size(43, 17);
            lblRolUsuario.TabIndex = 16;
            lblRolUsuario.Text = "label2";
            lblRolUsuario.Click += lblRolUsuario_Click;
            // 
            // lblUsuarioActual
            // 
            lblUsuarioActual.AutoSize = true;
            lblUsuarioActual.Location = new Point(22, 14);
            lblUsuarioActual.Name = "lblUsuarioActual";
            lblUsuarioActual.Size = new Size(43, 17);
            lblUsuarioActual.TabIndex = 15;
            lblUsuarioActual.Text = "label1";
            lblUsuarioActual.Click += lblUsuarioActual_Click;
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
            // panelBusqueda
            // 
            panelBusqueda.Controls.Add(dgvProductos);
            panelBusqueda.Controls.Add(BtnCancelar);
            panelBusqueda.Controls.Add(btnEditar);
            panelBusqueda.Controls.Add(btnEliminarProducto);
            panelBusqueda.Controls.Add(btnNuevoProducto);
            panelBusqueda.Controls.Add(grpDatosProducto);
            panelBusqueda.Location = new Point(71, 106);
            panelBusqueda.Name = "panelBusqueda";
            panelBusqueda.Size = new Size(1232, 710);
            panelBusqueda.TabIndex = 18;
            panelBusqueda.Paint += panelContenido_Paint;
            // 
            // dgvProductos
            // 
            dgvProductos.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvProductos.Location = new Point(478, 81);
            dgvProductos.Name = "dgvProductos";
            dgvProductos.Size = new Size(725, 150);
            dgvProductos.TabIndex = 24;
            // 
            // BtnCancelar
            // 
            BtnCancelar.Location = new Point(203, 621);
            BtnCancelar.Name = "BtnCancelar";
            BtnCancelar.Size = new Size(135, 37);
            BtnCancelar.TabIndex = 17;
            BtnCancelar.Text = "Cancelar";
            BtnCancelar.UseVisualStyleBackColor = true;
            // 
            // btnEditar
            // 
            btnEditar.Location = new Point(203, 578);
            btnEditar.Name = "btnEditar";
            btnEditar.Size = new Size(135, 37);
            btnEditar.TabIndex = 23;
            btnEditar.Text = "Editar";
            btnEditar.UseVisualStyleBackColor = true;
            // 
            // btnEliminarProducto
            // 
            btnEliminarProducto.Location = new Point(40, 621);
            btnEliminarProducto.Name = "btnEliminarProducto";
            btnEliminarProducto.Size = new Size(135, 37);
            btnEliminarProducto.TabIndex = 22;
            btnEliminarProducto.Text = "Eliminar";
            btnEliminarProducto.UseVisualStyleBackColor = true;
            // 
            // btnNuevoProducto
            // 
            btnNuevoProducto.Location = new Point(40, 578);
            btnNuevoProducto.Name = "btnNuevoProducto";
            btnNuevoProducto.Size = new Size(135, 34);
            btnNuevoProducto.TabIndex = 17;
            btnNuevoProducto.Text = "Crear ";
            btnNuevoProducto.UseVisualStyleBackColor = true;
            // 
            // grpDatosProducto
            // 
            grpDatosProducto.Controls.Add(lblMarca);
            grpDatosProducto.Controls.Add(lblCategoria);
            grpDatosProducto.Controls.Add(lblPrecio);
            grpDatosProducto.Controls.Add(lblStock);
            grpDatosProducto.Controls.Add(lblCosto);
            grpDatosProducto.Controls.Add(lblDescripcion);
            grpDatosProducto.Controls.Add(groupBox1);
            grpDatosProducto.Controls.Add(txtDescripcion);
            grpDatosProducto.Controls.Add(txtSKU);
            grpDatosProducto.Controls.Add(txtNombre);
            grpDatosProducto.Controls.Add(SKU);
            grpDatosProducto.Location = new Point(17, 70);
            grpDatosProducto.Name = "grpDatosProducto";
            grpDatosProducto.Size = new Size(405, 490);
            grpDatosProducto.TabIndex = 21;
            grpDatosProducto.TabStop = false;
            // 
            // lblMarca
            // 
            lblMarca.AutoSize = true;
            lblMarca.Location = new Point(26, 399);
            lblMarca.Name = "lblMarca";
            lblMarca.Size = new Size(48, 17);
            lblMarca.TabIndex = 33;
            lblMarca.Text = "Marca:";
            // 
            // lblCategoria
            // 
            lblCategoria.AutoSize = true;
            lblCategoria.Location = new Point(23, 369);
            lblCategoria.Name = "lblCategoria";
            lblCategoria.Size = new Size(68, 17);
            lblCategoria.TabIndex = 32;
            lblCategoria.Text = "Categoria:";
            // 
            // lblPrecio
            // 
            lblPrecio.AutoSize = true;
            lblPrecio.Location = new Point(23, 338);
            lblPrecio.Name = "lblPrecio";
            lblPrecio.Size = new Size(47, 17);
            lblPrecio.TabIndex = 31;
            lblPrecio.Text = "Precio:";
            // 
            // lblStock
            // 
            lblStock.AutoSize = true;
            lblStock.Location = new Point(26, 295);
            lblStock.Name = "lblStock";
            lblStock.Size = new Size(42, 17);
            lblStock.TabIndex = 30;
            lblStock.Text = "Stock:";
            // 
            // lblCosto
            // 
            lblCosto.AutoSize = true;
            lblCosto.Location = new Point(26, 247);
            lblCosto.Name = "lblCosto";
            lblCosto.Size = new Size(45, 17);
            lblCosto.TabIndex = 29;
            lblCosto.Text = "Costo:";
            // 
            // lblDescripcion
            // 
            lblDescripcion.AutoSize = true;
            lblDescripcion.Location = new Point(26, 130);
            lblDescripcion.Name = "lblDescripcion";
            lblDescripcion.Size = new Size(76, 17);
            lblDescripcion.TabIndex = 28;
            lblDescripcion.Text = "Descripcion";
            // 
            // groupBox1
            // 
            groupBox1.Location = new Point(108, 130);
            groupBox1.Name = "groupBox1";
            groupBox1.Size = new Size(200, 100);
            groupBox1.TabIndex = 27;
            groupBox1.TabStop = false;
            groupBox1.Text = "groupBox1";
            // 
            // txtDescripcion
            // 
            txtDescripcion.Location = new Point(108, 70);
            txtDescripcion.Name = "txtDescripcion";
            txtDescripcion.Size = new Size(252, 25);
            txtDescripcion.TabIndex = 26;
            // 
            // txtSKU
            // 
            txtSKU.Location = new Point(106, 29);
            txtSKU.Name = "txtSKU";
            txtSKU.Size = new Size(252, 25);
            txtSKU.TabIndex = 22;
            // 
            // txtNombre
            // 
            txtNombre.AutoSize = true;
            txtNombre.Location = new Point(26, 70);
            txtNombre.Name = "txtNombre";
            txtNombre.Size = new Size(57, 17);
            txtNombre.TabIndex = 25;
            txtNombre.Text = "Nombre";
            // 
            // SKU
            // 
            SKU.AutoSize = true;
            SKU.Location = new Point(26, 32);
            SKU.Name = "SKU";
            SKU.Size = new Size(32, 17);
            SKU.TabIndex = 23;
            SKU.Text = "SKU";
            // 
            // btnBuscar
            // 
            btnBuscar.Location = new Point(334, 38);
            btnBuscar.Name = "btnBuscar";
            btnBuscar.Size = new Size(75, 25);
            btnBuscar.TabIndex = 17;
            btnBuscar.Text = "Buscar";
            btnBuscar.UseVisualStyleBackColor = true;
            // 
            // txtBuscar
            // 
            txtBuscar.Location = new Point(65, 38);
            txtBuscar.Name = "txtBuscar";
            txtBuscar.Size = new Size(252, 25);
            txtBuscar.TabIndex = 20;
            // 
            // lblBuscar
            // 
            lblBuscar.AutoSize = true;
            lblBuscar.Location = new Point(13, 46);
            lblBuscar.Name = "lblBuscar";
            lblBuscar.Size = new Size(46, 17);
            lblBuscar.TabIndex = 17;
            lblBuscar.Text = "Buscar";
            // 
            // ProductosForm
            // 
            AutoScaleDimensions = new SizeF(7F, 17F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1381, 801);
            Controls.Add(panelMenu);
            Controls.Add(panelBusqueda);
            Controls.Add(btnBuscar);
            Controls.Add(txtBuscar);
            Controls.Add(lblBuscar);
            Name = "ProductosForm";
            Text = "Form1";
            Load += ProductosForm_Load;
            panelMenu.ResumeLayout(false);
            panelMenu.PerformLayout();
            panelBusqueda.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dgvProductos).EndInit();
            grpDatosProducto.ResumeLayout(false);
            grpDatosProducto.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Panel panelMenu;
        private Label lblRolUsuario;
        private Label lblUsuarioActual;
        private Button btnCerrarSesion;
        private Panel panelBusqueda;
        private GroupBox grpDatosProducto;
        private Button btnBuscar;
        private TextBox txtBuscar;
        private Label lblBuscar;
        private Button btnNuevoProducto;
        private TextBox txtDescripcion;
        private Label SKU;
        private Label txtNombre;
        private TextBox txtSKU;
        private Label lblDescripcion;
        private GroupBox groupBox1;
        private Label lblCosto;
        private Label lblMarca;
        private Label lblCategoria;
        private Label lblPrecio;
        private Label lblStock;
        private Button btnEditar;
        private Button btnEliminarProducto;
        private DataGridView dgvProductos;
        private Button BtnCancelar;
    }
}