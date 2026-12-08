using BonaoSells.WinForms.Controls;

namespace BonaoSells.WinForms
{
    partial class ReportesForm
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
            tabReportes = new TabControl();
            tabVentas = new TabPage();
            tabCompras = new TabPage();
            tabInventario = new TabPage();
            tabProductosMasVendidos = new TabPage();
            lblFechaInicio = new Label();
            dtpFechaInicio = new DateTimePicker();
            lblFechaFin = new Label();
            dtpFechaFin = new DateTimePicker();
            cmbTipoReporte = new ComboBox();
            btnGenerar = new Button();
            btnExportar = new Button();
            dgvReporte = new DataGridView();
            chartReporte = new Chart();
            lblTotal = new Label();
            tabReportes.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvReporte).BeginInit();
            SuspendLayout();
            // 
            // tabReportes
            // 
            tabReportes.Controls.Add(tabVentas);
            tabReportes.Controls.Add(tabCompras);
            tabReportes.Controls.Add(tabInventario);
            tabReportes.Controls.Add(tabProductosMasVendidos);
            tabReportes.Location = new Point(20, 14);
            tabReportes.Name = "tabReportes";
            tabReportes.SelectedIndex = 0;
            tabReportes.Size = new Size(940, 32);
            tabReportes.TabIndex = 0;
            // 
            // tabVentas
            // 
            tabVentas.Location = new Point(4, 26);
            tabVentas.Name = "tabVentas";
            tabVentas.Size = new Size(932, 2);
            tabVentas.TabIndex = 0;
            tabVentas.Text = "Ventas";
            // 
            // tabCompras
            // 
            tabCompras.Location = new Point(4, 26);
            tabCompras.Name = "tabCompras";
            tabCompras.Size = new Size(932, 2);
            tabCompras.TabIndex = 1;
            tabCompras.Text = "Compras";
            // 
            // tabInventario
            // 
            tabInventario.Location = new Point(4, 26);
            tabInventario.Name = "tabInventario";
            tabInventario.Size = new Size(932, 2);
            tabInventario.TabIndex = 2;
            tabInventario.Text = "Inventario";
            // 
            // tabProductosMasVendidos
            // 
            tabProductosMasVendidos.Location = new Point(4, 26);
            tabProductosMasVendidos.Name = "tabProductosMasVendidos";
            tabProductosMasVendidos.Size = new Size(932, 2);
            tabProductosMasVendidos.TabIndex = 3;
            tabProductosMasVendidos.Text = "Productos más vendidos";
            // 
            // lblFechaInicio
            // 
            lblFechaInicio.AutoSize = true;
            lblFechaInicio.Location = new Point(20, 62);
            lblFechaInicio.Name = "lblFechaInicio";
            lblFechaInicio.Size = new Size(76, 17);
            lblFechaInicio.TabIndex = 1;
            lblFechaInicio.Text = "Fecha inicio:";
            // 
            // dtpFechaInicio
            // 
            dtpFechaInicio.Format = DateTimePickerFormat.Short;
            dtpFechaInicio.Location = new Point(102, 58);
            dtpFechaInicio.Name = "dtpFechaInicio";
            dtpFechaInicio.Size = new Size(125, 25);
            dtpFechaInicio.TabIndex = 2;
            // 
            // lblFechaFin
            // 
            lblFechaFin.AutoSize = true;
            lblFechaFin.Location = new Point(242, 62);
            lblFechaFin.Name = "lblFechaFin";
            lblFechaFin.Size = new Size(63, 17);
            lblFechaFin.TabIndex = 3;
            lblFechaFin.Text = "Fecha fin:";
            // 
            // dtpFechaFin
            // 
            dtpFechaFin.Format = DateTimePickerFormat.Short;
            dtpFechaFin.Location = new Point(312, 58);
            dtpFechaFin.Name = "dtpFechaFin";
            dtpFechaFin.Size = new Size(125, 25);
            dtpFechaFin.TabIndex = 4;
            // 
            // cmbTipoReporte
            // 
            cmbTipoReporte.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbTipoReporte.FormattingEnabled = true;
            cmbTipoReporte.Location = new Point(455, 58);
            cmbTipoReporte.Name = "cmbTipoReporte";
            cmbTipoReporte.Size = new Size(210, 25);
            cmbTipoReporte.TabIndex = 5;
            // 
            // btnGenerar
            // 
            btnGenerar.Location = new Point(680, 56);
            btnGenerar.Name = "btnGenerar";
            btnGenerar.Size = new Size(130, 29);
            btnGenerar.TabIndex = 6;
            btnGenerar.Text = "Generar reporte";
            btnGenerar.UseVisualStyleBackColor = true;
            // 
            // btnExportar
            // 
            btnExportar.Location = new Point(820, 56);
            btnExportar.Name = "btnExportar";
            btnExportar.Size = new Size(140, 29);
            btnExportar.TabIndex = 7;
            btnExportar.Text = "Exportar CSV";
            btnExportar.UseVisualStyleBackColor = true;
            // 
            // dgvReporte
            // 
            dgvReporte.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvReporte.Location = new Point(20, 100);
            dgvReporte.Name = "dgvReporte";
            dgvReporte.Size = new Size(940, 220);
            dgvReporte.TabIndex = 8;
            // 
            // chartReporte
            // 
            chartReporte.Location = new Point(20, 332);
            chartReporte.Name = "chartReporte";
            chartReporte.Size = new Size(940, 210);
            chartReporte.TabIndex = 9;
            // 
            // lblTotal
            // 
            lblTotal.AutoSize = true;
            lblTotal.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            lblTotal.Location = new Point(20, 554);
            lblTotal.Name = "lblTotal";
            lblTotal.Size = new Size(102, 20);
            lblTotal.TabIndex = 10;
            lblTotal.Text = "Total: $0.00";
            // 
            // ReportesForm
            // 
            AutoScaleDimensions = new SizeF(7F, 17F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(980, 590);
            Controls.Add(lblTotal);
            Controls.Add(chartReporte);
            Controls.Add(dgvReporte);
            Controls.Add(btnExportar);
            Controls.Add(btnGenerar);
            Controls.Add(cmbTipoReporte);
            Controls.Add(dtpFechaFin);
            Controls.Add(lblFechaFin);
            Controls.Add(dtpFechaInicio);
            Controls.Add(lblFechaInicio);
            Controls.Add(tabReportes);
            Name = "ReportesForm";
            Text = "BonaoSells - Reportes";
            tabReportes.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dgvReporte).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        private TabControl tabReportes;
        private TabPage tabVentas;
        private TabPage tabCompras;
        private TabPage tabInventario;
        private TabPage tabProductosMasVendidos;
        private Label lblFechaInicio;
        private DateTimePicker dtpFechaInicio;
        private Label lblFechaFin;
        private DateTimePicker dtpFechaFin;
        private ComboBox cmbTipoReporte;
        private Button btnGenerar;
        private Button btnExportar;
        private DataGridView dgvReporte;
        private Chart chartReporte;
        private Label lblTotal;
    }
}
