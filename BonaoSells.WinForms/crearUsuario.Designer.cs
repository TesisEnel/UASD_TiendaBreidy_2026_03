namespace BonaoSells.WinForms
{
    partial class crearUsuario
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
            label4 = new Label();
            textBox2 = new TextBox();
            textBox1 = new TextBox();
            lblNombreUsuario = new Label();
            label1 = new Label();
            button1 = new Button();
            panel1 = new Panel();
            panel1.SuspendLayout();
            SuspendLayout();
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(60, 298);
            label4.Name = "label4";
            label4.Size = new Size(196, 17);
            label4.TabIndex = 13;
            label4.Text = "Estado de la creacio del usuario";
            // 
            // textBox2
            // 
            textBox2.Location = new Point(108, 149);
            textBox2.Name = "textBox2";
            textBox2.Size = new Size(100, 25);
            textBox2.TabIndex = 12;
            // 
            // textBox1
            // 
            textBox1.Location = new Point(108, 74);
            textBox1.Name = "textBox1";
            textBox1.Size = new Size(100, 25);
            textBox1.TabIndex = 11;
            // 
            // lblNombreUsuario
            // 
            lblNombreUsuario.AutoSize = true;
            lblNombreUsuario.Location = new Point(129, 54);
            lblNombreUsuario.Name = "lblNombreUsuario";
            lblNombreUsuario.Size = new Size(53, 17);
            lblNombreUsuario.TabIndex = 9;
            lblNombreUsuario.Text = "Usuario";
            lblNombreUsuario.Click += label2_Click;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(120, 113);
            label1.Name = "label1";
            label1.Size = new Size(74, 17);
            label1.TabIndex = 8;
            label1.Text = "Contraseña";
            // 
            // button1
            // 
            button1.Location = new Point(98, 212);
            button1.Name = "button1";
            button1.Size = new Size(123, 23);
            button1.TabIndex = 7;
            button1.Text = "Crear usuario";
            button1.UseVisualStyleBackColor = true;
            // 
            // panel1
            // 
            panel1.Controls.Add(lblNombreUsuario);
            panel1.Controls.Add(label4);
            panel1.Controls.Add(button1);
            panel1.Controls.Add(textBox2);
            panel1.Controls.Add(label1);
            panel1.Controls.Add(textBox1);
            panel1.Location = new Point(233, 36);
            panel1.Name = "panel1";
            panel1.Size = new Size(316, 375);
            panel1.TabIndex = 14;
            // 
            // crearUsuario
            // 
            AutoScaleDimensions = new SizeF(7F, 17F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(panel1);
            Name = "crearUsuario";
            Text = "Form1";
            panel1.ResumeLayout(false);
            panel1.PerformLayout();
            ResumeLayout(false);
        }

        private Label label4;
        private TextBox textBox2;
        private TextBox textBox1;
        private Label lblNombreUsuario;
        private Label label1;
        private Button button1;
        private Panel panel1;
    }
}
