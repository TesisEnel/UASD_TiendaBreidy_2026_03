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
            label2 = new Label();
            label1 = new Label();
            button1 = new Button();
            SuspendLayout();
            label4.AutoSize = true;
            label4.Location = new Point(264, 316);
            label4.Name = "label4";
            label4.Size = new Size(196, 17);
            label4.TabIndex = 13;
            label4.Text = "Estado de la creacio del usuario";
            textBox2.Location = new Point(312, 167);
            textBox2.Name = "textBox2";
            textBox2.Size = new Size(100, 25);
            textBox2.TabIndex = 12;
            textBox1.Location = new Point(312, 92);
            textBox1.Name = "textBox1";
            textBox1.Size = new Size(100, 25);
            textBox1.TabIndex = 11;
            label2.AutoSize = true;
            label2.Location = new Point(333, 72);
            label2.Name = "label2";
            label2.Size = new Size(53, 17);
            label2.TabIndex = 9;
            label2.Text = "Usuario";
            label1.AutoSize = true;
            label1.Location = new Point(324, 131);
            label1.Name = "label1";
            label1.Size = new Size(74, 17);
            label1.TabIndex = 8;
            label1.Text = "Contraseña";
            button1.Location = new Point(302, 230);
            button1.Name = "button1";
            button1.Size = new Size(123, 23);
            button1.TabIndex = 7;
            button1.Text = "Crear usuario";
            button1.UseVisualStyleBackColor = true;
            AutoScaleDimensions = new SizeF(7F, 17F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(label4);
            Controls.Add(textBox2);
            Controls.Add(textBox1);
            Controls.Add(label2);
            Controls.Add(label1);
            Controls.Add(button1);
            Name = "crearUsuario";
            Text = "Form1";
            ResumeLayout(false);
            PerformLayout();
        }

        private Label label4;
        private TextBox textBox2;
        private TextBox textBox1;
        private Label label2;
        private Label label1;
        private Button button1;
    }
}
