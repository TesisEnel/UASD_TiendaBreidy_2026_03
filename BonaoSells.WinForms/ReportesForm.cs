using System.Text;
using BonaoSells.WinForms.Controls;
using BonaoSells.WinForms.Models;
using BonaoSells.WinForms.Services;

namespace BonaoSells.WinForms
{
    public partial class ReportesForm : Form
    {
        private bool _sincronizando;

        public ReportesForm()
        {
            InitializeComponent();
            StartPosition = FormStartPosition.CenterScreen;

            dtpFechaInicio.Value = DateTime.Today.AddMonths(-1);
            dtpFechaFin.Value = DateTime.Today;

            cmbTipoReporte.Items.AddRange([
                "Ventas",
                "Compras",
                "Inventario",
                "Productos más vendidos"
            ]);
            cmbTipoReporte.SelectedIndex = 0;

            dgvReporte.ReadOnly = true;
            dgvReporte.AllowUserToAddRows = false;
            dgvReporte.AllowUserToDeleteRows = false;
            dgvReporte.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvReporte.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            NavigationHelper.AgregarBotonVolverHome(this, new Point(820, 548), new Size(140, 32));

            Load += async (_, _) => await GenerarReporteAsync();
            tabReportes.SelectedIndexChanged += TabReportes_SelectedIndexChanged;
            cmbTipoReporte.SelectedIndexChanged += CmbTipoReporte_SelectedIndexChanged;
            btnGenerar.Click += async (_, _) => await GenerarReporteAsync();
            btnExportar.Click += BtnExportar_Click;
        }

        private async void TabReportes_SelectedIndexChanged(object? sender, EventArgs e)
        {
            if (_sincronizando) return;
            _sincronizando = true;
            cmbTipoReporte.SelectedIndex = tabReportes.SelectedIndex;
            _sincronizando = false;
            await GenerarReporteAsync();
        }

        private async void CmbTipoReporte_SelectedIndexChanged(object? sender, EventArgs e)
        {
            if (_sincronizando) return;
            _sincronizando = true;
            if (cmbTipoReporte.SelectedIndex >= 0 && cmbTipoReporte.SelectedIndex < tabReportes.TabCount)
                tabReportes.SelectedIndex = cmbTipoReporte.SelectedIndex;
            _sincronizando = false;
            await GenerarReporteAsync();
        }

        private async Task GenerarReporteAsync()
        {
            var inicio = dtpFechaInicio.Value.Date;
            var fin = dtpFechaFin.Value.Date.AddDays(1).AddTicks(-1);
            var tipo = cmbTipoReporte.SelectedIndex;

            btnGenerar.Enabled = false;
            try
            {
                switch (tipo)
                {
                    case 0:
                        await GenerarReporteVentasAsync(inicio, fin);
                        break;
                    case 1:
                        await GenerarReporteComprasAsync(inicio, fin);
                        break;
                    case 2:
                        await GenerarReporteInventarioAsync();
                        break;
                    case 3:
                        await GenerarProductosMasVendidosAsync(inicio, fin);
                        break;
                }
            }
            finally
            {
                btnGenerar.Enabled = true;
            }
        }

        private async Task GenerarReporteVentasAsync(DateTime inicio, DateTime fin)
        {
            var ventasRes = await ApiClient.GetListAsync<VentaDto>("api/ventas");
            var clientesRes = await ApiClient.GetListAsync<ClienteDto>("api/clientes");
            if (!ventasRes.Exito || ventasRes.Data == null)
            {
                MessageBox.Show(ventasRes.MensajeError ?? "No se pudieron cargar las ventas.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            var clientes = clientesRes.Data ?? [];
            var filtradas = ventasRes.Data
                .Where(v => v.Fecha >= inicio && v.Fecha <= fin)
                .OrderByDescending(v => v.Fecha)
                .Select(v => new
                {
                    ID = v.VentaId,
                    Fecha = v.Fecha.ToString("dd/MM/yyyy"),
                    Cliente = clientes.FirstOrDefault(c => c.ClienteId == v.ClienteId)?.NombreCompleto ?? $"Cliente #{v.ClienteId}",
                    NCF = v.ComprobanteFiscal ?? "-",
                    v.Subtotal,
                    v.Itbis,
                    v.Total
                })
                .ToList();

            dgvReporte.DataSource = filtradas;
            lblTotal.Text = $"Total Ventas: {filtradas.Sum(x => x.Total):C2} ({filtradas.Count} registros)";

            var puntos = filtradas
                .GroupBy(v => v.Fecha)
                .Select(g => new ChartPoint(g.Key, g.Sum(x => x.Total)));
            chartReporte.SetData("Ventas por Fecha", puntos);
        }

        private async Task GenerarReporteComprasAsync(DateTime inicio, DateTime fin)
        {
            var comprasRes = await ApiClient.GetListAsync<CompraDto>("api/compras");
            var provRes = await ApiClient.GetListAsync<ProveedorDto>("api/proveedores");
            if (!comprasRes.Exito || comprasRes.Data == null)
            {
                MessageBox.Show(comprasRes.MensajeError ?? "No se pudieron cargar las compras.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            var proveedores = provRes.Data ?? [];
            var filtradas = comprasRes.Data
                .Where(c => !c.Fecha.HasValue || (c.Fecha.Value >= inicio && c.Fecha.Value <= fin))
                .OrderByDescending(c => c.Fecha)
                .Select(c => new
                {
                    ID = c.CompraId,
                    Fecha = c.Fecha?.ToString("dd/MM/yyyy") ?? "-",
                    Proveedor = proveedores.FirstOrDefault(p => p.ProveedorId == c.ProveedorId)?.NombreEmpresa ?? $"Proveedor #{c.ProveedorId}",
                    Estado = c.Estado ?? "-",
                    c.Total
                })
                .ToList();

            dgvReporte.DataSource = filtradas;
            lblTotal.Text = $"Total Compras: {filtradas.Sum(x => x.Total):C2} ({filtradas.Count} registros)";

            var puntos = filtradas
                .GroupBy(c => c.Proveedor)
                .Select(g => new ChartPoint(g.Key, g.Sum(x => x.Total)));
            chartReporte.SetData("Compras por Proveedor", puntos);
        }

        private async Task GenerarReporteInventarioAsync()
        {
            var prodRes = await ApiClient.GetListAsync<ProductoDto>("api/productos");
            if (!prodRes.Exito || prodRes.Data == null)
            {
                MessageBox.Show(prodRes.MensajeError ?? "No se pudo cargar el inventario.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            var lista = prodRes.Data
                .Select(p => new
                {
                    ID = p.ProductoId,
                    SKU = p.Sku ?? "-",
                    Producto = p.Nombre ?? "-",
                    Stock = p.Stock ?? 0,
                    p.Costo,
                    p.Precio,
                    ValorInventario = (p.Stock ?? 0) * p.Costo
                })
                .OrderBy(x => x.Stock)
                .ToList();

            dgvReporte.DataSource = lista;
            lblTotal.Text = $"Valor Total Inventario: {lista.Sum(x => x.ValorInventario):C2} ({lista.Sum(x => x.Stock)} unidades)";

            var puntos = lista
                .OrderByDescending(x => x.Stock)
                .Select(x => new ChartPoint(x.Producto, x.Stock));
            chartReporte.SetData("Stock por Producto (Top 10)", puntos);
        }

        private async Task GenerarProductosMasVendidosAsync(DateTime inicio, DateTime fin)
        {
            var ventasTask = ApiClient.GetListAsync<VentaDto>("api/ventas");
            var detallesTask = ApiClient.GetListAsync<VentaDetalleDto>("api/ventadetalles");
            var productosTask = ApiClient.GetListAsync<ProductoDto>("api/productos");
            await Task.WhenAll(ventasTask, detallesTask, productosTask);

            var ventas = (await ventasTask).Data ?? [];
            var detalles = (await detallesTask).Data ?? [];
            var productos = (await productosTask).Data ?? [];

            var ventaIdsEnRango = ventas
                .Where(v => v.Fecha >= inicio && v.Fecha <= fin)
                .Select(v => v.VentaId)
                .ToHashSet();

            var agrupado = detalles
                .Where(d => ventaIdsEnRango.Contains(d.VentaId))
                .GroupBy(d => d.ProductoId)
                .Select(g =>
                {
                    var prod = productos.FirstOrDefault(p => p.ProductoId == g.Key);
                    var cantidad = g.Sum(x => x.Cantidad ?? 0);
                    var monto = g.Sum(x => (x.Cantidad ?? 0) * x.Precio + x.Itbis);
                    return new
                    {
                        ProductoId = g.Key,
                        Producto = prod?.Nombre ?? $"Producto #{g.Key}",
                        CantidadVendida = cantidad,
                        TotalVendido = monto
                    };
                })
                .OrderByDescending(x => x.CantidadVendida)
                .ToList();

            dgvReporte.DataSource = agrupado;
            lblTotal.Text = $"Total Vendido: {agrupado.Sum(x => x.TotalVendido):C2} ({agrupado.Sum(x => x.CantidadVendida)} unidades)";

            var puntos = agrupado.Select(x => new ChartPoint(x.Producto, x.CantidadVendida));
            chartReporte.SetData("Productos Más Vendidos (Unidades)", puntos);
        }

        private void BtnExportar_Click(object? sender, EventArgs e)
        {
            if (dgvReporte.Rows.Count == 0)
            {
                MessageBox.Show("No hay datos para exportar.", "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            using var sfd = new SaveFileDialog
            {
                Filter = "Archivo CSV (*.csv)|*.csv",
                FileName = $"Reporte_{cmbTipoReporte.Text.Replace(' ', '_')}_{DateTime.Now:yyyyMMdd}.csv"
            };

            if (sfd.ShowDialog(this) != DialogResult.OK)
                return;

            var sb = new StringBuilder();
            var headers = dgvReporte.Columns.Cast<DataGridViewColumn>().Select(c => EscaparCsv(c.HeaderText));
            sb.AppendLine(string.Join(",", headers));

            foreach (DataGridViewRow row in dgvReporte.Rows)
            {
                var valores = row.Cells.Cast<DataGridViewCell>().Select(c => EscaparCsv(c.Value?.ToString() ?? string.Empty));
                sb.AppendLine(string.Join(",", valores));
            }

            File.WriteAllText(sfd.FileName, sb.ToString(), new UTF8Encoding(encoderShouldEmitUTF8Identifier: true));
            MessageBox.Show("Reporte exportado correctamente.", "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private static string EscaparCsv(string valor)
        {
            if (valor.Contains(',') || valor.Contains('"') || valor.Contains('\n'))
                return $"\"{valor.Replace("\"", "\"\"")}\"";
            return valor;
        }
    }
}
