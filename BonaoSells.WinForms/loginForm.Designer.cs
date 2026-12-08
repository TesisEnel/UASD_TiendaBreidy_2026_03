namespace BonaoSells.WinForms
{
    partial class loginForm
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
            lblTitulo = new Label();
            logo = new PictureBox();
            panelLogin = new FlowLayoutPanel();
            lblUsuario = new Label();
            txtUsuario = new TextBox();
            lblContrasena = new Label();
            txtContrasena = new TextBox();
            button1 = new Button();
            label3 = new Label();
            lblEstadoLogin = new Label();
            ((System.ComponentModel.ISupportInitialize)logo).BeginInit();
            panelLogin.SuspendLayout();
            SuspendLayout();
            // 
            // lblTitulo
            // 
            lblTitulo.AutoSize = true;
            lblTitulo.Location = new Point(365, 24);
            lblTitulo.Name = "lblTitulo";
            lblTitulo.Size = new Size(83, 17);
            lblTitulo.TabIndex = 0;
            lblTitulo.Text = "Iniciar sesión";
            lblTitulo.Click += label2_Click_1;
            // 
            // logo
            // 
            logo.Location = new Point(33, 24);
            logo.Name = "logo";
            logo.Size = new Size(100, 50);
            logo.SizeMode = PictureBoxSizeMode.Zoom;
            logo.TabIndex = 1;
            logo.TabStop = false;
            // 
            // panelLogin
            // 
            panelLogin.AllowDrop = true;
            panelLogin.Controls.Add(lblUsuario);
            panelLogin.Controls.Add(txtUsuario);
            panelLogin.Controls.Add(lblContrasena);
            panelLogin.Controls.Add(txtContrasena);
            panelLogin.Controls.Add(button1);
            panelLogin.Controls.Add(label3);
            panelLogin.Controls.Add(lblEstadoLogin);
            panelLogin.FlowDirection = FlowDirection.TopDown;
            panelLogin.Location = new Point(260, 85);
            panelLogin.Name = "panelLogin";
            panelLogin.Padding = new Padding(16);
            panelLogin.Size = new Size(280, 290);
            panelLogin.TabIndex = 2;
            panelLogin.WrapContents = false;
            // 
            // lblUsuario
            // 
            lblUsuario.AutoSize = true;
            lblUsuario.Location = new Point(16, 16);
            lblUsuario.Margin = new Padding(0, 0, 0, 4);
            lblUsuario.Name = "lblUsuario";
            lblUsuario.Size = new Size(53, 17);
            lblUsuario.TabIndex = 0;
            lblUsuario.Text = "Usuario";
            lblUsuario.Click += label2_Click;
            // 
            // txtUsuario
            // 
            txtUsuario.Location = new Point(16, 37);
            txtUsuario.Margin = new Padding(0, 0, 0, 12);
            txtUsuario.Name = "txtUsuario";
            txtUsuario.Size = new Size(230, 25);
            txtUsuario.TabIndex = 1;
            // 
            // lblContrasena
            // 
            lblContrasena.AutoSize = true;
            lblContrasena.Location = new Point(16, 74);
            lblContrasena.Margin = new Padding(0, 0, 0, 4);
            lblContrasena.Name = "lblContrasena";
            lblContrasena.Size = new Size(74, 17);
            lblContrasena.TabIndex = 2;
            lblContrasena.Text = "Contraseña";
            lblContrasena.Click += label1_Click;
            // 
            // txtContrasena
            // 
            txtContrasena.Location = new Point(16, 95);
            txtContrasena.Margin = new Padding(0, 0, 0, 16);
            txtContrasena.Name = "txtContrasena";
            txtContrasena.Size = new Size(230, 25);
            txtContrasena.TabIndex = 3;
            txtContrasena.UseSystemPasswordChar = true;
            // 
            // button1
            // 
            button1.Location = new Point(16, 136);
            button1.Margin = new Padding(0, 0, 0, 10);
            button1.Name = "button1";
            button1.Size = new Size(230, 32);
            button1.TabIndex = 4;
            button1.Text = "Iniciar sesión";
            button1.UseVisualStyleBackColor = true;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Cursor = Cursors.Hand;
            label3.Location = new Point(16, 178);
            label3.Margin = new Padding(0, 0, 0, 10);
            label3.Name = "label3";
            label3.Size = new Size(87, 17);
            label3.TabIndex = 5;
            label3.Text = "Crear usuario";
            label3.Click += label3_Click;
            // 
            // lblEstadoLogin
            // 
            lblEstadoLogin.AutoSize = true;
            lblEstadoLogin.Location = new Point(19, 205);
            lblEstadoLogin.Name = "lblEstadoLogin";
            lblEstadoLogin.Size = new Size(103, 17);
            lblEstadoLogin.TabIndex = 6;
            lblEstadoLogin.Text = "Estado del login";
            lblEstadoLogin.Click += lblEstadoLogin_Click;
            // 
            // loginForm
            // 
            AutoScaleDimensions = new SizeF(7F, 17F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(panelLogin);
            Controls.Add(logo);
            Controls.Add(lblTitulo);
            Name = "loginForm";
            Text = "BonaoSells - Iniciar sesión";
            Load += Form1_Load;
            ((System.ComponentModel.ISupportInitialize)logo).EndInit();
            panelLogin.ResumeLayout(false);
            panelLogin.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblTitulo;
        private PictureBox logo;
        private FlowLayoutPanel panelLogin;
        private Label lblUsuario;
        private TextBox txtUsuario;
        private Label lblContrasena;
        private TextBox txtContrasena;
        private Button button1;
        private Label label3;
        private Label lblEstadoLogin;
    }
}
