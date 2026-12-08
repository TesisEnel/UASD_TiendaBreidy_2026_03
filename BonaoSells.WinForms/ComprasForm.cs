using BonaoSells.WinForms.Models;
using BonaoSells.WinForms.Services;

namespace BonaoSells.WinForms
{
    public partial class ComprasForm : Form
    {
        private List<ProveedorDto> _proveedores = [];
        private List<EmpleadoDto> _empleados = [];
        private List<ProductoDto> _productos = [];
        private readonly List<DetalleCompraItem> _detalles = [];

        public ComprasForm()
        {
            InitializeComponent();
            StartPosition = FormStartPosition.CenterScreen;

            cmbEstado.Items.AddRange(["Pendiente", "Recibida", "Cancelada"]);
            cmbEstado.SelectedIndex = 0;

            ConfigurarGrid();
            NavigationHelper.AgregarBotonVolverHome(this, new Point(745, 100), new Size(155, 30));

            Load += ComprasForm_Load;
            btnBuscarProducto.Click += (_, _) => SeleccionarYAgregarProducto();
            btnAgregarProducto.Click += (_, _) => SeleccionarYAgregarProducto();
            txtBuscarProducto.KeyDown += TxtBuscarProducto_KeyDown;
            btnQuitarProducto.Click += BtnQuitarProducto_Click;
            btnGuardarCompra.Click += BtnGuardarCompra_Click;
            btnActualizarInventario.Click += BtnActualizarInventario_Click;
            btnCancelar.Click += (_, _) => LimpiarFormulario();
        }

        private void ConfigurarGrid()
        {
            dgvDetalleCompra.AutoGenerateColumns = false;
            dgvDetalleCompra.ReadOnly = true;
            dgvDetalleCompra.AllowUserToAddRows = false;
            dgvDetalleCompra.AllowUserToDeleteRows = false;
            dgvDetalleCompra.MultiSelect = false;
            dgvDetalleCompra.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvDetalleCompra.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;

            dgvDetalleCompra.Columns.AddRange(
                new DataGridViewTextBoxColumn { DataPropertyName = nameof(DetalleCompraItem.Producto), Name = "Producto", HeaderText = "Producto" },
                new DataGridViewTextBoxColumn { DataPropertyName = nameof(DetalleCompraItem.Cantidad), Name = "Cantidad", HeaderText = "Cantidad" },
                new DataGridViewTextBoxColumn { DataPropertyName = nameof(DetalleCompraItem.Costo), Name = "Costo", HeaderText = "Costo", DefaultCellStyle = { Format = "C2" } },
                new DataGridViewTextBoxColumn { DataPropertyName = nameof(DetalleCompraItem.Subtotal), Name = "Subtotal", HeaderText = "Subtotal", DefaultCellStyle = { Format = "C2" } }
            );
        }

        private async void ComprasForm_Load(object? sender, EventArgs e)
        {
            await CargarCatalogosAsync();
        }

        private async Task CargarCatalogosAsync()
        {
            var proveedoresTask = ApiClient.GetListAsync<ProveedorDto>("api/proveedores");
            var empleadosTask = ApiClient.GetListAsync<EmpleadoDto>("api/empleados");
            var productosTask = ApiClient.GetListAsync<ProductoDto>("api/productos");

            await Task.WhenAll(proveedoresTask, empleadosTask, productosTask);

            var provRes = await proveedoresTask;
            if (provRes.Exito && provRes.Data != null)
            {
                _proveedores = provRes.Data;
                cmbProveedor.DataSource = _proveedores;
                cmbProveedor.DisplayMember = nameof(ProveedorDto.NombreEmpresa);
                cmbProveedor.ValueMember = nameof(ProveedorDto.ProveedorId);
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

            var seleccion = PromptHelper.SeleccionarProducto(this, _productos, txtBuscarProducto.Text, usarCosto: true);
            if (seleccion is null)
                return;

            var (producto, cantidad, costo) = seleccion.Value;
            var existente = _detalles.FirstOrDefault(d => d.ProductoId == producto.ProductoId);
            if (existente != null)
            {
                existente.Cantidad += cantidad;
                existente.Costo = costo;
                existente.Subtotal = existente.Cantidad * costo;
            }
            else
            {
                _detalles.Add(new DetalleCompraItem
                {
                    ProductoId = producto.ProductoId,
                    Producto = producto.Nombre ?? producto.Sku ?? $"Producto #{producto.ProductoId}",
                    Cantidad = cantidad,
                    Costo = costo,
                    Subtotal = cantidad * costo
                });
            }

            RefrescarGrid();
            txtBuscarProducto.Clear();
        }

        private void BtnQuitarProducto_Click(object? sender, EventArgs e)
        {
            if (dgvDetalleCompra.CurrentRow?.DataBoundItem is not DetalleCompraItem item)
                return;

            _detalles.Remove(item);
            RefrescarGrid();
        }

        private void RefrescarGrid()
        {
            dgvDetalleCompra.DataSource = null;
            dgvDetalleCompra.DataSource = _detalles.ToList();
            lblTotal.Text = $"Total: {_detalles.Sum(d => d.Subtotal):C2}";
        }

        private async void BtnGuardarCompra_Click(object? sender, EventArgs e)
        {
            if (cmbProveedor.SelectedValue is not int proveedorId || proveedorId <= 0)
            {
                MessageBox.Show("Debe seleccionar un proveedor.", "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (cmbEmpleado.SelectedValue is not int empleadoId || empleadoId <= 0)
            {
                MessageBox.Show("Debe seleccionar un empleado.", "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (_detalles.Count == 0)
            {
                MessageBox.Show("Debe agregar al menos un producto a la compra.", "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            var compraDto = new CompraDto
            {
                ProveedorId = proveedorId,
                EmpleadoId = empleadoId,
                Fecha = dtpFecha.Value,
                Estado = cmbEstado.Text,
                Total = _detalles.Sum(d => d.Subtotal)
            };

            btnGuardarCompra.Enabled = false;
            var compraRes = await ApiClient.PostAsync<CompraDto, CompraDto>("api/compras", compraDto);
            if (!compraRes.Exito || compraRes.Data == null)
            {
                btnGuardarCompra.Enabled = true;
                MessageBox.Show(compraRes.MensajeError ?? "No se pudo registrar la compra.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            foreach (var item in _detalles)
            {
                var detalle = new CompraDetalleDto
                {
                    CompraId = compraRes.Data.CompraId,
                    ProductoId = item.ProductoId,
                    Cantidad = item.Cantidad,
                    CostoUnitario = item.Costo,
                    Subtotal = item.Subtotal
                };
                var detRes = await ApiClient.PostAsync<CompraDetalleDto, CompraDetalleDto>("api/compradetalles", detalle);
                if (!detRes.Exito)
                {
                    btnGuardarCompra.Enabled = true;
                    MessageBox.Show(detRes.MensajeError ?? $"No se pudo guardar el detalle de '{item.Producto}'.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }
            }

            if (string.Equals(cmbEstado.Text, "Recibida", StringComparison.OrdinalIgnoreCase))
            {
                var errorStock = await ActualizarStockProductosAsync();
                if (errorStock != null)
                {
                    btnGuardarCompra.Enabled = true;
                    MessageBox.Show($"Compra #{compraRes.Data.CompraId} guardada, pero hubo un error al actualizar inventario: {errorStock}", "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }
            }

            btnGuardarCompra.Enabled = true;
            MessageBox.Show($"Compra #{compraRes.Data.CompraId} registrada correctamente.", "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information);

            LimpiarFormulario();
        }

        private async void BtnActualizarInventario_Click(object? sender, EventArgs e)
        {
            if (_detalles.Count == 0)
            {
                MessageBox.Show("Agregue productos en el detalle para actualizar el inventario.", "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            btnActualizarInventario.Enabled = false;
            var errorStock = await ActualizarStockProductosAsync();
            btnActualizarInventario.Enabled = true;

            if (errorStock != null)
            {
                MessageBox.Show(errorStock, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            MessageBox.Show("Inventario y costos actualizados correctamente.", "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private async Task<string?> ActualizarStockProductosAsync()
        {
            foreach (var item in _detalles)
            {
                var prod = _productos.FirstOrDefault(p => p.ProductoId == item.ProductoId);
                if (prod == null)
                    continue;

                prod.Stock = (prod.Stock ?? 0) + item.Cantidad;
                prod.Costo = item.Costo;
                var res = await ApiClient.PutAsync($"api/productos/{prod.ProductoId}", prod);
                if (!res.Exito)
                    return res.MensajeError ?? $"No se pudo actualizar el stock de '{item.Producto}'.";
            }

            return null;
        }

        private void LimpiarFormulario()
        {
            _detalles.Clear();
            txtBuscarProducto.Clear();
            dtpFecha.Value = DateTime.Now;
            cmbEstado.SelectedIndex = 0;
            RefrescarGrid();
        }

        private sealed class DetalleCompraItem
        {
            public int ProductoId { get; init; }
            public string Producto { get; init; } = string.Empty;
            public int Cantidad { get; set; }
            public decimal Costo { get; set; }
            public decimal Subtotal { get; set; }
        }
    }
}
