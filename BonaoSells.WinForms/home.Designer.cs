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
            panelContenido.Controls.Add(btnEmpleados);
            panelContenido.Controls.Add(button2);
            panelContenido.Controls.Add(btnReportes);
            panelContenido.Controls.Add(btnConfiguracion);
            panelContenido.Controls.Add(btnProveedores);
            panelContenido.Controls.Add(btnClientes);
            panelContenido.Controls.Add(btnVentas);
            panelContenido.Controls.Add(btnProductos);
            panelContenido.Controls.Add(btnInicio);
            panelContenido.Location = new Point(105, 64);
            panelContenido.Name = "panelContenido";
            panelContenido.Size = new Size(622, 364);
            panelContenido.TabIndex = 13;
            panelContenido.Paint += panel1_Paint;
            // 
            // btnEmpleados
            // 
            btnEmpleados.Location = new Point(343, 104);
            btnEmpleados.Name = "btnEmpleados";
            btnEmpleados.Size = new Size(103, 32);
            btnEmpleados.TabIndex = 11;
            btnEmpleados.Text = "empleados";
            btnEmpleados.UseVisualStyleBackColor = true;
            // 
            // button2
            // 
            button2.Location = new Point(82, 188);
            button2.Name = "button2";
            button2.Size = new Size(107, 31);
            button2.TabIndex = 10;
            button2.Text = "Compras";
            button2.UseVisualStyleBackColor = true;
            // 
            // btnReportes
            // 
            btnReportes.Location = new Point(82, 228);
            btnReportes.Name = "btnReportes";
            btnReportes.Size = new Size(107, 31);
            btnReportes.TabIndex = 8;
            btnReportes.Text = "Reportes";
            btnReportes.UseVisualStyleBackColor = true;
            // 
            // btnConfiguracion
            // 
            btnConfiguracion.Location = new Point(343, 147);
            btnConfiguracion.Name = "btnConfiguracion";
            btnConfiguracion.Size = new Size(103, 35);
            btnConfiguracion.TabIndex = 6;
            btnConfiguracion.Text = "Configuracion";
            btnConfiguracion.UseVisualStyleBackColor = true;
            // 
            // btnProveedores
            // 
            btnProveedores.Location = new Point(343, 66);
            btnProveedores.Name = "btnProveedores";
            btnProveedores.Size = new Size(103, 32);
            btnProveedores.TabIndex = 5;
            btnProveedores.Text = "Proveedores";
            btnProveedores.UseVisualStyleBackColor = true;
            // 
            // btnClientes
            // 
            btnClientes.Location = new Point(343, 188);
            btnClientes.Name = "btnClientes";
            btnClientes.Size = new Size(103, 31);
            btnClientes.TabIndex = 3;
            btnClientes.Text = "Clientes";
            btnClientes.UseVisualStyleBackColor = true;
            btnClientes.Click += btnClientes_Click;
            // 
            // btnVentas
            // 
            btnVentas.Location = new Point(82, 104);
            btnVentas.Name = "btnVentas";
            btnVentas.Size = new Size(107, 32);
            btnVentas.TabIndex = 2;
            btnVentas.Text = "Ventas";
            btnVentas.UseVisualStyleBackColor = true;
            // 
            // btnProductos
            // 
            btnProductos.Location = new Point(82, 147);
            btnProductos.Name = "btnProductos";
            btnProductos.Size = new Size(107, 35);
            btnProductos.TabIndex = 1;
            btnProductos.Text = "Productos";
            btnProductos.UseVisualStyleBackColor = true;
            // 
            // btnInicio
            // 
            btnInicio.Location = new Point(82, 66);
            btnInicio.Name = "btnInicio";
            btnInicio.Size = new Size(107, 32);
            btnInicio.TabIndex = 0;
            btnInicio.Text = "Inicio";
            btnInicio.UseVisualStyleBackColor = true;
            // 
            // button1
            // 
            button1.Location = new Point(202, 11);
            button1.Name = "button1";
            button1.Size = new Size(75, 23);
            button1.TabIndex = 14;
            button1.Text = "cerrar sesion";
            button1.UseVisualStyleBackColor = true;
            button1.Click += button1_Click;
            // 
            // panelMenu
            // 
            panelMenu.Controls.Add(lblRolUsuario);
            panelMenu.Controls.Add(lblUsuarioActual);
            panelMenu.Controls.Add(button1);
            panelMenu.Location = new Point(486, 12);
            panelMenu.Name = "panelMenu";
            panelMenu.Size = new Size(280, 46);
            panelMenu.TabIndex = 17;
            panelMenu.Paint += panel2_Paint;
            // 
            // lblRolUsuario
            // 
            lblRolUsuario.AutoSize = true;
            lblRolUsuario.Location = new Point(119, 15);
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
            // home
            // 
            AutoScaleDimensions = new SizeF(7F, 17F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(panelMenu);
            Controls.Add(panelContenido);
            Name = "home";
            Text = "Form2";
            panelContenido.ResumeLayout(false);
            panelMenu.ResumeLayout(false);
            panelMenu.PerformLayout();
            ResumeLayout(false);
        }
        private Panel panelContenido;
        private Button button1;
        private Panel panelMenu;
        private Button button7;
        private Button btnReportes;
        private Button button9;
        private Button button10;
        private Button btnProveedores;
        private Button button6;
        private Button btnClientes;
        private Button btnVentas;
        private Button btnProductos;
        private Button btnInicio;
        private Label lblRolUsuario;
        private Label lblUsuarioActual;
        private Button button2;
        private Button btnEmpleados;
        private Button btnConfiguracion;
    }
}
