using System.Drawing.Printing;
using BonaoSells.WinForms.Models;
using BonaoSells.WinForms.Services;

namespace BonaoSells.WinForms
{
    public partial class VentasForm : Form
    {
        private List<ClienteDto> _clientes = [];
        private List<EmpleadoDto> _empleados = [];
        private List<MetodoPagoDto> _metodosPago = [];
        private List<ProductoDto> _productos = [];
        private readonly List<DetalleVentaItem> _detalles = [];

        public VentasForm()
        {
            InitializeComponent();
            StartPosition = FormStartPosition.CenterScreen;

            ConfigurarGrid();
            NavigationHelper.AgregarBotonVolverHome(this, new Point(740, 34), new Size(160, 32));

            Load += VentasForm_Load;
            btnBuscarProducto.Click += (_, _) => SeleccionarYAgregarProducto();
            btnAgregarProducto.Click += (_, _) => SeleccionarYAgregarProducto();
            txtBuscarProducto.KeyDown += TxtBuscarProducto_KeyDown;
            btnQuitarProducto.Click += BtnQuitarProducto_Click;
            btnGuardarVenta.Click += BtnGuardarVenta_Click;
            btnCancelar.Click += (_, _) => LimpiarFormulario();
            btnImprimir.Click += BtnImprimir_Click;
        }

        private void ConfigurarGrid()
        {
            dgvDetalleVenta.AutoGenerateColumns = false;
            dgvDetalleVenta.ReadOnly = true;
            dgvDetalleVenta.AllowUserToAddRows = false;
            dgvDetalleVenta.AllowUserToDeleteRows = false;
            dgvDetalleVenta.MultiSelect = false;
            dgvDetalleVenta.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvDetalleVenta.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;

            dgvDetalleVenta.Columns.AddRange(
                new DataGridViewTextBoxColumn { DataPropertyName = nameof(DetalleVentaItem.Producto), Name = "Producto", HeaderText = "Producto" },
                new DataGridViewTextBoxColumn { DataPropertyName = nameof(DetalleVentaItem.Cantidad), Name = "Cantidad", HeaderText = "Cantidad" },
                new DataGridViewTextBoxColumn { DataPropertyName = nameof(DetalleVentaItem.Precio), Name = "Precio", HeaderText = "Precio", DefaultCellStyle = { Format = "C2" } },
                new DataGridViewTextBoxColumn { DataPropertyName = nameof(DetalleVentaItem.Itbis), Name = "Itbis", HeaderText = "Itbis", DefaultCellStyle = { Format = "C2" } },
                new DataGridViewTextBoxColumn { DataPropertyName = nameof(DetalleVentaItem.Subtotal), Name = "Subtotal", HeaderText = "Subtotal", DefaultCellStyle = { Format = "C2" } },
                new DataGridViewTextBoxColumn { DataPropertyName = nameof(DetalleVentaItem.Total), Name = "Total", HeaderText = "Total", DefaultCellStyle = { Format = "C2" } }
            );
        }

        private async void VentasForm_Load(object? sender, EventArgs e)
        {
            await CargarCatalogosAsync();
        }

        private async Task CargarCatalogosAsync()
        {
            var clientesTask = ApiClient.GetListAsync<ClienteDto>("api/clientes");
            var empleadosTask = ApiClient.GetListAsync<EmpleadoDto>("api/empleados");
            var metodosTask = ApiClient.GetListAsync<MetodoPagoDto>("api/metodopagos");
            var productosTask = ApiClient.GetListAsync<ProductoDto>("api/productos");

            await Task.WhenAll(clientesTask, empleadosTask, metodosTask, productosTask);

            var cliRes = await clientesTask;
            if (cliRes.Exito && cliRes.Data != null)
            {
                _clientes = cliRes.Data;
                cmbCliente.DataSource = _clientes;
                cmbCliente.DisplayMember = nameof(ClienteDto.NombreCompleto);
                cmbCliente.ValueMember = nameof(ClienteDto.ClienteId);
            }

            var empRes = await empleadosTask;
            if (empRes.Exito && empRes.Data != null)
            {
                _empleados = empRes.Data;
                cmbEmpleado.DataSource = _empleados;
                cmbEmpleado.DisplayMember = nameof(EmpleadoDto.NombreCompleto);
                cmbEmpleado.ValueMember = nameof(EmpleadoDto.EmpleadoId);
                if (UserSession.EmpleadoId > 0 && _empleados.Any(x => x.EmpleadoId == UserSession.EmpleadoId))
                    cmbEmpleado.SelectedValue = UserSession.EmpleadoId;
            }

            var metRes = await metodosTask;
            if (metRes.Exito && metRes.Data != null)
            {
                _metodosPago = metRes.Data;
                cmbMetodoPago.DataSource = _metodosPago;
                cmbMetodoPago.DisplayMember = nameof(MetodoPagoDto.Nombre);
                cmbMetodoPago.ValueMember = nameof(MetodoPagoDto.MetodoPagoId);
            }

            var prodRes = await productosTask;
            if (prodRes.Exito && prodRes.Data != null)
                _productos = prodRes.Data;
            else
                MessageBox.Show(prodRes.MensajeError ?? "No se pudieron cargar los productos.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }

        private void TxtBuscarProducto_KeyDown(object? sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                e.SuppressKeyPress = true;
                SeleccionarYAgregarProducto();
            }
        }

        private void SeleccionarYAgregarProducto()
        {
            if (_productos.Count == 0)
            {
                MessageBox.Show("No hay productos disponibles.", "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            var seleccion = PromptHelper.SeleccionarProducto(this, _productos, txtBuscarProducto.Text, usarCosto: false);
            if (seleccion is null)
                return;

            var (producto, cantidad, precio) = seleccion.Value;
            var existente = _detalles.FirstOrDefault(d => d.ProductoId == producto.ProductoId);
            var cantidadTotal = (existente?.Cantidad ?? 0) + cantidad;

            if (producto.Stock.HasValue && cantidadTotal > producto.Stock.Value)
            {
                MessageBox.Show($"Stock insuficiente para '{producto.Nombre}'. Disponible: {producto.Stock.Value}.", "Stock", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            var tasaItbis = producto.Itbis is > 0 and <= 1 ? producto.Itbis.Value : 0.18m;
            var subtotal = precio * cantidadTotal;
            var itbis = Math.Round(subtotal * tasaItbis, 2);

            if (existente != null)
            {
                existente.Cantidad = cantidadTotal;
                existente.Precio = precio;
                existente.Itbis = itbis;
                existente.Subtotal = subtotal;
                existente.Total = subtotal + itbis;
            }
            else
            {
                _detalles.Add(new DetalleVentaItem
                {
                    ProductoId = producto.ProductoId,
                    Producto = producto.Nombre ?? producto.Sku ?? $"Producto #{producto.ProductoId}",
                    Cantidad = cantidadTotal,
                    Precio = precio,
                    Costo = producto.Costo,
                    Itbis = itbis,
                    Subtotal = subtotal,
                    Total = subtotal + itbis
                });
            }

            RefrescarGrid();
            txtBuscarProducto.Clear();
        }

        private void BtnQuitarProducto_Click(object? sender, EventArgs e)
        {
            if (dgvDetalleVenta.CurrentRow?.DataBoundItem is not DetalleVentaItem item)
                return;

            _detalles.Remove(item);
            RefrescarGrid();
        }

        private void RefrescarGrid()
        {
            dgvDetalleVenta.DataSource = null;
            dgvDetalleVenta.DataSource = _detalles.ToList();

            var subtotal = _detalles.Sum(d => d.Subtotal);
            var itbis = _detalles.Sum(d => d.Itbis);
            var total = _detalles.Sum(d => d.Total);

            lblSubtotal.Text = $"Subtotal: {subtotal:C2}";
            lblItbis.Text = $"ITBIS: {itbis:C2}";
            lblTotal.Text = $"Total: {total:C2}";
        }

        private async void BtnGuardarVenta_Click(object? sender, EventArgs e)
        {
            if (cmbCliente.SelectedValue is not int clienteId || clienteId <= 0)
            {
                MessageBox.Show("Debe seleccionar un cliente.", "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (cmbEmpleado.SelectedValue is not int empleadoId || empleadoId <= 0)
            {
                MessageBox.Show("Debe seleccionar un empleado.", "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (_detalles.Count == 0)
            {
                MessageBox.Show("Debe agregar al menos un producto a la venta.", "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            var subtotal = _detalles.Sum(d => d.Subtotal);
            var itbis = _detalles.Sum(d => d.Itbis);
            var total = _detalles.Sum(d => d.Total);

            var ventaDto = new VentaDto
            {
                ClienteId = clienteId,
                EmpleadoId = empleadoId,
                Fecha = dtpFecha.Value,
                ComprobanteFiscal = string.IsNullOrWhiteSpace(txtComprobanteFiscal.Text) ? null : txtComprobanteFiscal.Text.Trim(),
                MetodoPagoId = cmbMetodoPago.SelectedValue as int?,
                Subtotal = subtotal,
                Itbis = itbis,
                Total = total
            };

            btnGuardarVenta.Enabled = false;
            var ventaRes = await ApiClient.PostAsync<VentaDto, VentaDto>("api/ventas", ventaDto);
            if (!ventaRes.Exito || ventaRes.Data == null)
            {
                btnGuardarVenta.Enabled = true;
                MessageBox.Show(ventaRes.MensajeError ?? "No se pudo registrar la venta.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            foreach (var item in _detalles)
            {
                var detalle = new VentaDetalleDto
                {
                    VentaId = ventaRes.Data.VentaId,
                    ProductoId = item.ProductoId,
                    Cantidad = item.Cantidad,
                    Precio = item.Precio,
                    Costo = item.Costo,
                    Itbis = item.Itbis
                };
                var detRes = await ApiClient.PostAsync<VentaDetalleDto, VentaDetalleDto>("api/ventadetalles", detalle);
                if (!detRes.Exito)
                {
                    btnGuardarVenta.Enabled = true;
                    MessageBox.Show(detRes.MensajeError ?? $"No se pudo guardar el detalle de '{item.Producto}'.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }

                var prod = _productos.FirstOrDefault(p => p.ProductoId == item.ProductoId);
                if (prod != null && prod.Stock.HasValue)
                {
                    prod.Stock = Math.Max(0, prod.Stock.Value - item.Cantidad);
                    var stockRes = await ApiClient.PutAsync($"api/productos/{prod.ProductoId}", prod);
                    if (!stockRes.Exito)
                    {
                        btnGuardarVenta.Enabled = true;
                        MessageBox.Show(stockRes.MensajeError ?? $"La venta se guardó, pero no se pudo actualizar el stock de '{item.Producto}'.", "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        return;
                    }
                }
            }

            btnGuardarVenta.Enabled = true;
            MessageBox.Show($"Venta #{ventaRes.Data.VentaId} registrada correctamente.", "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information);
            LimpiarFormulario();
        }

        private void BtnImprimir_Click(object? sender, EventArgs e)
        {
            if (_detalles.Count == 0)
            {
                MessageBox.Show("No hay productos en el detalle para imprimir.", "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            using var doc = new PrintDocument();
            doc.PrintPage += (_, args) =>
            {
                var g = args.Graphics!;
                using var titleFont = new Font("Segoe UI", 12, FontStyle.Bold);
                using var bodyFont = new Font("Segoe UI", 9);
                float y = 30;

                g.DrawString("BonaoSells - Comprobante de Venta", titleFont, Brushes.Black, 30, y);
                y += 30;
                g.DrawString($"Fecha: {dtpFecha.Value:dd/MM/yyyy} | Cliente: {cmbCliente.Text}", bodyFont, Brushes.Black, 30, y);
                y += 20;
                g.DrawString($"Empleado: {cmbEmpleado.Text} | NCF: {txtComprobanteFiscal.Text}", bodyFont, Brushes.Black, 30, y);
                y += 28;

                foreach (var d in _detalles)
                {
                    g.DrawString($"{d.Producto} x{d.Cantidad} - {d.Total:C2}", bodyFont, Brushes.Black, 30, y);
                    y += 20;
                }

                y += 14;
                g.DrawString($"{lblSubtotal.Text} | {lblItbis.Text} | {lblTotal.Text}", titleFont, Brushes.Black, 30, y);
            };

            using var preview = new PrintPreviewDialog { Document = doc, Width = 700, Height = 500 };
            preview.ShowDialog(this);
        }

        private void LimpiarFormulario()
        {
            _detalles.Clear();
            txtComprobanteFiscal.Clear();
            txtBuscarProducto.Clear();
            dtpFecha.Value = DateTime.Now;
            RefrescarGrid();
        }

        private sealed class DetalleVentaItem
        {
            public int ProductoId { get; init; }
            public string Producto { get; init; } = string.Empty;
            public int Cantidad { get; set; }
            public decimal Precio { get; set; }
            public decimal Costo { get; init; }
            public decimal Itbis { get; set; }
            public decimal Subtotal { get; set; }
            public decimal Total { get; set; }
        }
    }
}
