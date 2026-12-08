namespace BonaoSells.WinForms
{
    partial class home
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
            panelContenido = new Panel();
            btnUsuarios = new Button();
            btnMetodosPago = new Button();
            btnCiudades = new Button();
            btnMarcas = new Button();
            btnCategorias = new Button();
            btnEmpleados = new Button();
            button2 = new Button();
            btnReportes = new Button();
            btnConfiguracion = new Button();
            btnProveedores = new Button();
            btnClientes = new Button();
            btnVentas = new Button();
            btnProductos = new Button();
            btnInicio = new Button();
            button1 = new Button();
            panelMenu = new Panel();
            lblRolUsuario = new Label();
            lblUsuarioActual = new Label();
            panelContenido.SuspendLayout();
            panelMenu.SuspendLayout();
            SuspendLayout();
            // 
            // panelContenido
            // 
            panelContenido.Controls.Add(btnUsuarios);
            panelContenido.Controls.Add(btnMetodosPago);
            panelContenido.Controls.Add(btnCiudades);
            panelContenido.Controls.Add(btnMarcas);
            panelContenido.Controls.Add(btnCategorias);
            panelContenido.Controls.Add(btnEmpleados);
            panelContenido.Controls.Add(button2);
            panelContenido.Controls.Add(btnReportes);
            panelContenido.Controls.Add(btnConfiguracion);
            panelContenido.Controls.Add(btnProveedores);
            panelContenido.Controls.Add(btnClientes);
            panelContenido.Controls.Add(btnVentas);
            panelContenido.Controls.Add(btnProductos);
            panelContenido.Controls.Add(btnInicio);
            panelContenido.Location = new Point(70, 60);
            panelContenido.Name = "panelContenido";
            panelContenido.Size = new Size(660, 313);
            panelContenido.TabIndex = 13;
            panelContenido.Paint += panel1_Paint;
            // 
            // btnUsuarios
            // 
            btnUsuarios.Location = new Point(455, 131);
            btnUsuarios.Name = "btnUsuarios";
            btnUsuarios.Size = new Size(165, 34);
            btnUsuarios.TabIndex = 12;
            btnUsuarios.Text = "Usuarios";
            btnUsuarios.UseVisualStyleBackColor = true;
            // 
            // btnMetodosPago
            // 
            btnMetodosPago.Location = new Point(455, 81);
            btnMetodosPago.Name = "btnMetodosPago";
            btnMetodosPago.Size = new Size(165, 34);
            btnMetodosPago.TabIndex = 11;
            btnMetodosPago.Text = "Métodos de Pago";
            btnMetodosPago.UseVisualStyleBackColor = true;
            // 
            // btnCiudades
            // 
            btnCiudades.Location = new Point(455, 32);
            btnCiudades.Name = "btnCiudades";
            btnCiudades.Size = new Size(165, 34);
            btnCiudades.TabIndex = 10;
            btnCiudades.Text = "Ciudades";
            btnCiudades.UseVisualStyleBackColor = true;
            // 
            // btnMarcas
            // 
            btnMarcas.Location = new Point(245, 229);
            btnMarcas.Name = "btnMarcas";
            btnMarcas.Size = new Size(165, 34);
            btnMarcas.TabIndex = 9;
            btnMarcas.Text = "Marcas";
            btnMarcas.UseVisualStyleBackColor = true;
            // 
            // btnCategorias
            // 
            btnCategorias.Location = new Point(245, 180);
            btnCategorias.Name = "btnCategorias";
            btnCategorias.Size = new Size(165, 34);
            btnCategorias.TabIndex = 8;
            btnCategorias.Text = "Categorías";
            btnCategorias.UseVisualStyleBackColor = true;
            // 
            // btnEmpleados
            // 
            btnEmpleados.Location = new Point(245, 131);
            btnEmpleados.Name = "btnEmpleados";
            btnEmpleados.Size = new Size(165, 34);
            btnEmpleados.TabIndex = 7;
            btnEmpleados.Text = "Empleados";
            btnEmpleados.UseVisualStyleBackColor = true;
            // 
            // button2
            // 
            button2.Location = new Point(35, 180);
            button2.Name = "button2";
            button2.Size = new Size(165, 34);
            button2.TabIndex = 3;
            button2.Text = "Compras";
            button2.UseVisualStyleBackColor = true;
            // 
            // btnReportes
            // 
            btnReportes.Location = new Point(35, 229);
            btnReportes.Name = "btnReportes";
            btnReportes.Size = new Size(165, 34);
            btnReportes.TabIndex = 4;
            btnReportes.Text = "Reportes";
            btnReportes.UseVisualStyleBackColor = true;
            // 
            // btnConfiguracion
            // 
            btnConfiguracion.Location = new Point(455, 180);
            btnConfiguracion.Name = "btnConfiguracion";
            btnConfiguracion.Size = new Size(165, 34);
            btnConfiguracion.TabIndex = 13;
            btnConfiguracion.Text = "Configuración";
            btnConfiguracion.UseVisualStyleBackColor = true;
            // 
            // btnProveedores
            // 
            btnProveedores.Location = new Point(245, 81);
            btnProveedores.Name = "btnProveedores";
            btnProveedores.Size = new Size(165, 34);
            btnProveedores.TabIndex = 6;
            btnProveedores.Text = "Proveedores";
            btnProveedores.UseVisualStyleBackColor = true;
            // 
            // btnClientes
            // 
            btnClientes.Location = new Point(245, 32);
            btnClientes.Name = "btnClientes";
            btnClientes.Size = new Size(165, 34);
            btnClientes.TabIndex = 5;
            btnClientes.Text = "Clientes";
            btnClientes.UseVisualStyleBackColor = true;
            btnClientes.Click += btnClientes_Click;
            // 
            // btnVentas
            // 
            btnVentas.Location = new Point(35, 81);
            btnVentas.Name = "btnVentas";
            btnVentas.Size = new Size(165, 34);
            btnVentas.TabIndex = 1;
            btnVentas.Text = "Ventas";
            btnVentas.UseVisualStyleBackColor = true;
            // 
            // btnProductos
            // 
            btnProductos.Location = new Point(35, 131);
            btnProductos.Name = "btnProductos";
            btnProductos.Size = new Size(165, 34);
            btnProductos.TabIndex = 2;
            btnProductos.Text = "Productos";
            btnProductos.UseVisualStyleBackColor = true;
            // 
            // btnInicio
            // 
            btnInicio.Location = new Point(35, 32);
            btnInicio.Name = "btnInicio";
            btnInicio.Size = new Size(165, 34);
            btnInicio.TabIndex = 0;
            btnInicio.Text = "Inicio";
            btnInicio.UseVisualStyleBackColor = true;
            // 
            // button1
            // 
            button1.Location = new Point(192, 10);
            button1.Name = "button1";
            button1.Size = new Size(92, 21);
            button1.TabIndex = 14;
            button1.Text = "Cerrar sesión";
            button1.UseVisualStyleBackColor = true;
            button1.Click += button1_Click;
            // 
            // panelMenu
            // 
            panelMenu.Controls.Add(lblRolUsuario);
            panelMenu.Controls.Add(lblUsuarioActual);
            panelMenu.Controls.Add(button1);
            panelMenu.Location = new Point(480, 11);
            panelMenu.Name = "panelMenu";
            panelMenu.Size = new Size(295, 41);
            panelMenu.TabIndex = 17;
            panelMenu.Paint += panel2_Paint;
            // 
            // lblRolUsuario
            // 
            lblRolUsuario.AutoSize = true;
            lblRolUsuario.Location = new Point(112, 13);
            lblRolUsuario.Name = "lblRolUsuario";
            lblRolUsuario.Size = new Size(38, 15);
            lblRolUsuario.TabIndex = 16;
            lblRolUsuario.Text = "label2";
            // 
            // lblUsuarioActual
            // 
            lblUsuarioActual.AutoSize = true;
            lblUsuarioActual.Location = new Point(16, 13);
            lblUsuarioActual.Name = "lblUsuarioActual";
            lblUsuarioActual.Size = new Size(38, 15);
            lblUsuarioActual.TabIndex = 15;
            lblUsuarioActual.Text = "label1";
            // 
            // home
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 397);
            Controls.Add(panelMenu);
            Controls.Add(panelContenido);
            Name = "home";
            Text = "BonaoSells - Menú Principal";
            Load += home_Load_1;
            panelContenido.ResumeLayout(false);
            panelMenu.ResumeLayout(false);
            panelMenu.PerformLayout();
            ResumeLayout(false);
        }

        private Panel panelContenido;
        private Button button1;
        private Panel panelMenu;
        private Button btnReportes;
        private Button btnProveedores;
        private Button btnClientes;
        private Button btnVentas;
        private Button btnProductos;
        private Button btnInicio;
        private Label lblRolUsuario;
        private Label lblUsuarioActual;
        private Button button2;
        private Button btnEmpleados;
        private Button btnConfiguracion;
        private Button btnCategorias;
        private Button btnMarcas;
        private Button btnCiudades;
        private Button btnMetodosPago;
        private Button btnUsuarios;
    }
}
