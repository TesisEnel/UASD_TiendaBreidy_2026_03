namespace BonaoSells.WinForms
{
    partial class MarcasForm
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
            btnBuscar = new Button();
            lblNombre = new Label();
            txtNombre = new TextBox();
            lblPaisOrigen = new Label();
            txtPaisOrigen = new TextBox();
            lblSitioWeb = new Label();
            txtSitioWeb = new TextBox();
            btnNuevo = new Button();
            btnGuardar = new Button();
            btnEditar = new Button();
            btnEliminar = new Button();
            btnCancelar = new Button();
            dgvMarcas = new DataGridView();
            txtBuscar = new TextBox();
            ((System.ComponentModel.ISupportInitialize)dgvMarcas).BeginInit();
            SuspendLayout();
            // 
            // lblBuscar
            // 
            lblBuscar.AutoSize = true;
            lblBuscar.Location = new Point(80, 18);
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
            // lblNombre
            // 
            lblNombre.AutoSize = true;
            lblNombre.Location = new Point(80, 77);
            lblNombre.Name = "lblNombre";
            lblNombre.Size = new Size(51, 15);
            lblNombre.TabIndex = 3;
            lblNombre.Text = "Nombre";
            // 
            // txtNombre
            // 
            txtNombre.Location = new Point(80, 95);
            txtNombre.Name = "txtNombre";
            txtNombre.Size = new Size(249, 23);
            txtNombre.TabIndex = 4;
            // 
            // lblPaisOrigen
            // 
            lblPaisOrigen.AutoSize = true;
            lblPaisOrigen.Location = new Point(348, 77);
            lblPaisOrigen.Name = "lblPaisOrigen";
            lblPaisOrigen.Size = new Size(86, 15);
            lblPaisOrigen.TabIndex = 5;
            lblPaisOrigen.Text = "País de Origen";
            // 
            // txtPaisOrigen
            // 
            txtPaisOrigen.Location = new Point(348, 95);
            txtPaisOrigen.Name = "txtPaisOrigen";
            txtPaisOrigen.Size = new Size(249, 23);
            txtPaisOrigen.TabIndex = 6;
            // 
            // lblSitioWeb
            // 
            lblSitioWeb.AutoSize = true;
            lblSitioWeb.Location = new Point(80, 128);
            lblSitioWeb.Name = "lblSitioWeb";
            lblSitioWeb.Size = new Size(57, 15);
            lblSitioWeb.TabIndex = 7;
            lblSitioWeb.Text = "Sitio Web";
            // 
            // txtSitioWeb
            // 
            txtSitioWeb.Location = new Point(80, 146);
            txtSitioWeb.Name = "txtSitioWeb";
            txtSitioWeb.Size = new Size(517, 23);
            txtSitioWeb.TabIndex = 8;
            // 
            // btnNuevo
            // 
            btnNuevo.Location = new Point(80, 186);
            btnNuevo.Name = "btnNuevo";
            btnNuevo.Size = new Size(75, 25);
            btnNuevo.TabIndex = 9;
            btnNuevo.Text = "Nuevo";
            btnNuevo.UseVisualStyleBackColor = true;
            // 
            // btnGuardar
            // 
            btnGuardar.Location = new Point(191, 186);
            btnGuardar.Name = "btnGuardar";
            btnGuardar.Size = new Size(75, 25);
            btnGuardar.TabIndex = 10;
            btnGuardar.Text = "Guardar";
            btnGuardar.UseVisualStyleBackColor = true;
            // 
            // btnEditar
            // 
            btnEditar.Location = new Point(302, 186);
            btnEditar.Name = "btnEditar";
            btnEditar.Size = new Size(75, 25);
            btnEditar.TabIndex = 11;
            btnEditar.Text = "Editar";
            btnEditar.UseVisualStyleBackColor = true;
            // 
            // btnEliminar
            // 
            btnEliminar.Location = new Point(413, 186);
            btnEliminar.Name = "btnEliminar";
            btnEliminar.Size = new Size(75, 25);
            btnEliminar.TabIndex = 12;
            btnEliminar.Text = "Eliminar";
            btnEliminar.UseVisualStyleBackColor = true;
            // 
            // btnCancelar
            // 
            btnCancelar.Location = new Point(519, 186);
            btnCancelar.Name = "btnCancelar";
            btnCancelar.Size = new Size(78, 25);
            btnCancelar.TabIndex = 13;
            btnCancelar.Text = "Cancelar";
            btnCancelar.UseVisualStyleBackColor = true;
            // 
            // dgvMarcas
            // 
            dgvMarcas.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvMarcas.Location = new Point(80, 230);
            dgvMarcas.Name = "dgvMarcas";
            dgvMarcas.Size = new Size(517, 240);
            dgvMarcas.TabIndex = 14;
            // 
            // MarcasForm
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(696, 537);
            Controls.Add(dgvMarcas);
            Controls.Add(btnCancelar);
            Controls.Add(btnEliminar);
            Controls.Add(btnEditar);
            Controls.Add(btnGuardar);
            Controls.Add(btnNuevo);
            Controls.Add(txtSitioWeb);
            Controls.Add(lblSitioWeb);
            Controls.Add(txtPaisOrigen);
            Controls.Add(lblPaisOrigen);
            Controls.Add(txtNombre);
            Controls.Add(lblNombre);
            Controls.Add(btnBuscar);
            Controls.Add(txtBuscar);
            Controls.Add(lblBuscar);
            Name = "MarcasForm";
            Text = "BonaoSells - Marcas";
            ((System.ComponentModel.ISupportInitialize)dgvMarcas).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblBuscar;
        private Button btnBuscar;
        private Label lblNombre;
        private TextBox txtNombre;
        private Label lblPaisOrigen;
        private TextBox txtPaisOrigen;
        private Label lblSitioWeb;
        private TextBox txtSitioWeb;
        private Button btnNuevo;
        private Button btnGuardar;
        private Button btnEditar;
        private Button btnEliminar;
        private Button btnCancelar;
        private DataGridView dgvMarcas;
        private TextBox txtBuscar;
    }
}
