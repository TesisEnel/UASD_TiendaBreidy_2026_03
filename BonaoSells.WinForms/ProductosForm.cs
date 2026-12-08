using BonaoSells.WinForms.Models;
using BonaoSells.WinForms.Services;

namespace BonaoSells.WinForms
{
    public partial class ProductosForm : Form
    {
        private readonly TextBox txtDetalleDescripcion = new();
        private readonly NumericUpDown numCosto = new();
        private readonly NumericUpDown numStock = new();
        private readonly NumericUpDown numPrecio = new();
        private readonly ComboBox cmbCategoria = new();
        private readonly ComboBox cmbMarca = new();
        private readonly Label lblPuntoReorden = new();
        private readonly NumericUpDown numPuntoReorden = new();
        private readonly Label lblItbis = new();
        private readonly NumericUpDown numItbis = new();
        private readonly Label lblGarantia = new();
        private readonly TextBox txtGarantia = new();

        private List<ProductoDto> _productos = [];
        private List<CategoriaDto> _categorias = [];
        private List<MarcaDto> _marcas = [];
        private int? _productoSeleccionadoId;

        public ProductosForm()
        {
            InitializeComponent();
            StartPosition = FormStartPosition.CenterScreen;
            Text = "BonaoSells - Productos";

            InicializarControlesDatos();
            ConfigurarGrid();
            NavigationHelper.AgregarBotonVolverHome(this, new Point(965, 22), new Size(112, 30));

            btnBuscar.Click += BtnBuscar_Click;
            txtBuscar.KeyDown += TxtBuscar_KeyDown;
            txtBuscar.TextChanged += textBox1_TextChanged;
            dgvProductos.SelectionChanged += DgvProductos_SelectionChanged;
            dgvProductos.CellClick += DgvProductos_SelectionChanged;
            btnNuevoProducto.Click += BtnNuevoProducto_Click;
            btnEditar.Click += BtnEditar_Click;
            btnEliminarProducto.Click += BtnEliminarProducto_Click;
            BtnCancelar.Click += BtnCancelar_Click;
            btnCerrarSesion.Click += BtnCerrarSesion_Click;
        }

        private void InicializarControlesDatos()
        {
            groupBox1.Visible = false;

            txtDetalleDescripcion.Location = new Point(108, 130);
            txtDetalleDescripcion.Multiline = true;
            txtDetalleDescripcion.ScrollBars = ScrollBars.Vertical;
            txtDetalleDescripcion.Size = new Size(252, 95);
            txtDetalleDescripcion.TabIndex = 27;

            numCosto.Location = new Point(108, 244);
            numCosto.Size = new Size(252, 25);
            numCosto.DecimalPlaces = 2;
            numCosto.Maximum = 9_999_999m;
            numCosto.TabIndex = 29;

            numStock.Location = new Point(108, 292);
            numStock.Size = new Size(252, 25);
            numStock.Maximum = 999_999;
            numStock.TabIndex = 30;

            numPrecio.Location = new Point(108, 335);
            numPrecio.Size = new Size(252, 25);
            numPrecio.DecimalPlaces = 2;
            numPrecio.Maximum = 9_999_999m;
            numPrecio.TabIndex = 31;

            cmbCategoria.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbCategoria.FormattingEnabled = true;
            cmbCategoria.Location = new Point(108, 366);
            cmbCategoria.Size = new Size(252, 25);
            cmbCategoria.TabIndex = 32;

            cmbMarca.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbMarca.FormattingEnabled = true;
            cmbMarca.Location = new Point(108, 396);
            cmbMarca.Size = new Size(252, 25);
            cmbMarca.TabIndex = 33;

            lblPuntoReorden.AutoSize = true;
            lblPuntoReorden.Location = new Point(26, 430);
            lblPuntoReorden.Text = "Reorden:";

            numPuntoReorden.Location = new Point(108, 427);
            numPuntoReorden.Size = new Size(85, 25);
            numPuntoReorden.Maximum = 999_999;
            numPuntoReorden.TabIndex = 34;

            lblItbis.AutoSize = true;
            lblItbis.Location = new Point(204, 430);
            lblItbis.Text = "ITBIS:";

            numItbis.Location = new Point(250, 427);
            numItbis.Size = new Size(110, 25);
            numItbis.DecimalPlaces = 2;
            numItbis.Increment = 0.01m;
            numItbis.Maximum = 100m;
            numItbis.Value = 0.18m;
            numItbis.TabIndex = 35;

            lblGarantia.AutoSize = true;
            lblGarantia.Location = new Point(26, 460);
            lblGarantia.Text = "Garantía:";

            txtGarantia.Location = new Point(108, 457);
            txtGarantia.Size = new Size(252, 25);
            txtGarantia.TabIndex = 36;

            grpDatosProducto.Controls.Add(txtDetalleDescripcion);
            grpDatosProducto.Controls.Add(numCosto);
            grpDatosProducto.Controls.Add(numStock);
            grpDatosProducto.Controls.Add(numPrecio);
            grpDatosProducto.Controls.Add(cmbCategoria);
            grpDatosProducto.Controls.Add(cmbMarca);
            grpDatosProducto.Controls.Add(lblPuntoReorden);
            grpDatosProducto.Controls.Add(numPuntoReorden);
            grpDatosProducto.Controls.Add(lblItbis);
            grpDatosProducto.Controls.Add(numItbis);
            grpDatosProducto.Controls.Add(lblGarantia);
            grpDatosProducto.Controls.Add(txtGarantia);
        }

        private void ConfigurarGrid()
        {
            dgvProductos.Height = 480;
            FormHelper.ConfigurarGridSoloLectura(dgvProductos);
        }

        private async void ProductosForm_Load(object sender, EventArgs e)
        {
            UserSession.AplicarEnMenu(lblUsuarioActual, lblRolUsuario);
            await CargarCatalogosYProductosAsync();
        }

        private async Task CargarCatalogosYProductosAsync()
        {
            var categoriasTask = ApiClient.GetListAsync<CategoriaDto>("api/categorias");
            var marcasTask = ApiClient.GetListAsync<MarcaDto>("api/marcas");
            var productosTask = ApiClient.GetListAsync<ProductoDto>("api/productos");

            await Task.WhenAll(categoriasTask, marcasTask, productosTask);

            var catRes = await categoriasTask;
            if (catRes.Exito && catRes.Data != null)
            {
                _categorias = catRes.Data;
                cmbCategoria.DataSource = _categorias;
                cmbCategoria.DisplayMember = nameof(CategoriaDto.Nombre);
                cmbCategoria.ValueMember = nameof(CategoriaDto.CategoriaId);
            }

            var marcaRes = await marcasTask;
            if (marcaRes.Exito && marcaRes.Data != null)
            {
                _marcas = marcaRes.Data;
                cmbMarca.DataSource = _marcas;
                cmbMarca.DisplayMember = nameof(MarcaDto.Nombre);
                cmbMarca.ValueMember = nameof(MarcaDto.MarcaId);
            }

            var prodRes = await productosTask;
            if (!prodRes.Exito || prodRes.Data == null)
            {
                MessageBox.Show(
                    prodRes.MensajeError ?? "No se pudieron cargar los productos.",
                    "Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
                return;
            }

            _productos = prodRes.Data;
            AplicarFiltro(txtBuscar.Text);
        }

        private async Task RecargarProductosAsync()
        {
            var prodRes = await ApiClient.GetListAsync<ProductoDto>("api/productos");
            if (!prodRes.Exito || prodRes.Data == null)
            {
                MessageBox.Show(
                    prodRes.MensajeError ?? "No se pudieron cargar los productos.",
                    "Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
                return;
            }

            _productos = prodRes.Data;
            AplicarFiltro(txtBuscar.Text);
        }

        private void AplicarFiltro(string filtro)
        {
            var termino = filtro.Trim();
            var lista = _productos
                .Where(p =>
                    string.IsNullOrWhiteSpace(termino) ||
                    (!string.IsNullOrEmpty(p.Sku) && p.Sku.Contains(termino, StringComparison.OrdinalIgnoreCase)) ||
                    (!string.IsNullOrEmpty(p.Nombre) && p.Nombre.Contains(termino, StringComparison.OrdinalIgnoreCase)) ||
                    (!string.IsNullOrEmpty(p.Descripcion) && p.Descripcion.Contains(termino, StringComparison.OrdinalIgnoreCase)) ||
                    ObtenerNombreCategoria(p.CategoriaId).Contains(termino, StringComparison.OrdinalIgnoreCase) ||
                    ObtenerNombreMarca(p.MarcaId).Contains(termino, StringComparison.OrdinalIgnoreCase))
                .Select(p => new ProductoGridItem
                {
                    ProductoId = p.ProductoId,
                    Sku = p.Sku ?? "-",
                    Nombre = p.Nombre ?? "-",
                    Categoria = ObtenerNombreCategoria(p.CategoriaId),
                    Marca = ObtenerNombreMarca(p.MarcaId),
                    Costo = p.Costo,
                    Precio = p.Precio,
                    Stock = p.Stock ?? 0
                })
                .ToList();

            dgvProductos.DataSource = null;
            dgvProductos.DataSource = lista;

            if (dgvProductos.Columns[nameof(ProductoGridItem.ProductoId)] is DataGridViewColumn idCol)
            {
                idCol.HeaderText = "ID";
                idCol.FillWeight = 35;
            }
            if (dgvProductos.Columns[nameof(ProductoGridItem.Sku)] is DataGridViewColumn skuCol)
                skuCol.HeaderText = "SKU";
            if (dgvProductos.Columns[nameof(ProductoGridItem.Categoria)] is DataGridViewColumn catCol)
                catCol.HeaderText = "Categoría";

            LimpiarCampos();
        }

        private string ObtenerNombreCategoria(int categoriaId) =>
            _categorias.FirstOrDefault(c => c.CategoriaId == categoriaId)?.Nombre ?? "-";

        private string ObtenerNombreMarca(int marcaId) =>
            _marcas.FirstOrDefault(m => m.MarcaId == marcaId)?.Nombre ?? "-";

        private void DgvProductos_SelectionChanged(object? sender, EventArgs e)
        {
            if (FormHelper.ObtenerSeleccionado<ProductoGridItem>(dgvProductos) is not { } item)
                return;

            var producto = _productos.FirstOrDefault(p => p.ProductoId == item.ProductoId);
            if (producto == null)
                return;

            _productoSeleccionadoId = producto.ProductoId;
            txtSKU.Text = producto.Sku ?? string.Empty;
            txtDescripcion.Text = producto.Nombre ?? string.Empty;
            txtDetalleDescripcion.Text = producto.Descripcion ?? string.Empty;
            numCosto.Value = ClampDecimal(producto.Costo, numCosto.Minimum, numCosto.Maximum);
            numStock.Value = ClampDecimal(producto.Stock ?? 0, numStock.Minimum, numStock.Maximum);
            numPrecio.Value = ClampDecimal(producto.Precio, numPrecio.Minimum, numPrecio.Maximum);
            numPuntoReorden.Value = ClampDecimal(producto.PuntoReorden ?? 0, numPuntoReorden.Minimum, numPuntoReorden.Maximum);
            numItbis.Value = ClampDecimal(producto.Itbis ?? 0.18m, numItbis.Minimum, numItbis.Maximum);
            txtGarantia.Text = producto.Garantia ?? string.Empty;

            if (_categorias.Any(c => c.CategoriaId == producto.CategoriaId))
                cmbCategoria.SelectedValue = producto.CategoriaId;

            if (_marcas.Any(m => m.MarcaId == producto.MarcaId))
                cmbMarca.SelectedValue = producto.MarcaId;
        }

        private static decimal ClampDecimal(decimal valor, decimal min, decimal max) =>
            Math.Min(max, Math.Max(min, valor));

        private void BtnBuscar_Click(object? sender, EventArgs e)
        {
            AplicarFiltro(txtBuscar.Text);
        }

        private void TxtBuscar_KeyDown(object? sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                e.SuppressKeyPress = true;
                AplicarFiltro(txtBuscar.Text);
            }
        }

        private async void BtnNuevoProducto_Click(object? sender, EventArgs e)
        {
            if (!TryConstruirDto(out var dto, idExistente: 0))
                return;

            SetBotonesHabilitados(false);
            var res = await ApiClient.PostAsync<ProductoDto, ProductoDto>("api/productos", dto);
            SetBotonesHabilitados(true);

            if (!res.Exito)
            {
                MessageBox.Show(res.MensajeError ?? "No se pudo crear el producto.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            MessageBox.Show("Producto creado correctamente.", "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information);
            await RecargarProductosAsync();
        }

        private async void BtnEditar_Click(object? sender, EventArgs e)
        {
            if (_productoSeleccionadoId is null)
            {
                MessageBox.Show("Seleccione un producto de la tabla para editar.", "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (!TryConstruirDto(out var dto, idExistente: _productoSeleccionadoId.Value))
                return;

            SetBotonesHabilitados(false);
            var res = await ApiClient.PutAsync($"api/productos/{_productoSeleccionadoId.Value}", dto);
            SetBotonesHabilitados(true);

            if (!res.Exito)
            {
                MessageBox.Show(res.MensajeError ?? "No se pudo actualizar el producto.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            MessageBox.Show("Producto actualizado correctamente.", "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information);
            await RecargarProductosAsync();
        }

        private async void BtnEliminarProducto_Click(object? sender, EventArgs e)
        {
            if (_productoSeleccionadoId is null)
            {
                MessageBox.Show("Seleccione un producto de la tabla para eliminar.", "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            var confirmar = MessageBox.Show(
                $"¿Está seguro de eliminar el producto '{txtDescripcion.Text}'?",
                "Confirmar eliminación",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Warning);

            if (confirmar != DialogResult.Yes)
                return;

            SetBotonesHabilitados(false);
            var res = await ApiClient.DeleteAsync($"api/productos/{_productoSeleccionadoId.Value}");
            SetBotonesHabilitados(true);

            if (!res.Exito)
            {
                MessageBox.Show(res.MensajeError ?? "No se pudo eliminar el producto.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            MessageBox.Show("Producto eliminado correctamente.", "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information);
            await RecargarProductosAsync();
        }

        private void BtnCancelar_Click(object? sender, EventArgs e)
        {
            LimpiarCampos();
        }

        private void BtnCerrarSesion_Click(object? sender, EventArgs e)
        {
            var confirmar = MessageBox.Show(
                "¿Desea cerrar la sesión actual?",
                "Cerrar sesión",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (confirmar != DialogResult.Yes)
                return;

            UserSession.Cerrar();
            DialogResult = DialogResult.Retry;
            Close();
        }

        private bool TryConstruirDto(out ProductoDto dto, int idExistente)
        {
            dto = new ProductoDto();

            var sku = txtSKU.Text.Trim();
            var nombre = txtDescripcion.Text.Trim();

            if (string.IsNullOrWhiteSpace(sku))
            {
                MessageBox.Show("El SKU es obligatorio.", "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtSKU.Focus();
                return false;
            }

            if (string.IsNullOrWhiteSpace(nombre))
            {
                MessageBox.Show("El nombre del producto es obligatorio.", "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtDescripcion.Focus();
                return false;
            }

            if (cmbCategoria.SelectedValue is not int categoriaId || categoriaId <= 0)
            {
                MessageBox.Show("Debe seleccionar una categoría.", "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                cmbCategoria.Focus();
                return false;
            }

            if (cmbMarca.SelectedValue is not int marcaId || marcaId <= 0)
            {
                MessageBox.Show("Debe seleccionar una marca.", "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                cmbMarca.Focus();
                return false;
            }

            decimal? margen = numCosto.Value > 0
                ? Math.Round((numPrecio.Value - numCosto.Value) / numCosto.Value * 100m, 2)
                : null;

            dto = new ProductoDto
            {
                ProductoId = idExistente,
                Sku = sku,
                Nombre = nombre,
                Descripcion = FormHelper.TextoONull(txtDetalleDescripcion.Text),
                Costo = numCosto.Value,
                Precio = numPrecio.Value,
                Stock = (int)numStock.Value,
                PuntoReorden = (int)numPuntoReorden.Value,
                Garantia = FormHelper.TextoONull(txtGarantia.Text),
                MargenGanancia = margen,
                Itbis = numItbis.Value,
                CategoriaId = categoriaId,
                MarcaId = marcaId
            };

            return true;
        }

        private void LimpiarCampos()
        {
            _productoSeleccionadoId = null;
            txtSKU.Clear();
            txtDescripcion.Clear();
            txtDetalleDescripcion.Clear();
            numCosto.Value = 0;
            numStock.Value = 0;
            numPrecio.Value = 0;
            numPuntoReorden.Value = 0;
            numItbis.Value = 0.18m;
            txtGarantia.Clear();
            if (cmbCategoria.Items.Count > 0)
                cmbCategoria.SelectedIndex = 0;
            if (cmbMarca.Items.Count > 0)
                cmbMarca.SelectedIndex = 0;
            dgvProductos.ClearSelection();
        }

        private void SetBotonesHabilitados(bool habilitado)
        {
            btnNuevoProducto.Enabled = habilitado;
            btnEditar.Enabled = habilitado;
            btnEliminarProducto.Enabled = habilitado;
            BtnCancelar.Enabled = habilitado;
        }

        private void panelContenido_Paint(object sender, PaintEventArgs e)
        {
            // Evento requerido por el diseñador de Windows Forms; no requiere lógica adicional.
        }

        private void lblUsuarioActual_Click(object sender, EventArgs e)
        {
            // Evento requerido por el diseñador de Windows Forms; no requiere lógica adicional.
        }

        private void textBox1_TextChanged(object? sender, EventArgs e)
        {
            AplicarFiltro(txtBuscar.Text);
        }

        private void lblRolUsuario_Click(object sender, EventArgs e)
        {
            // Evento requerido por el diseñador de Windows Forms; no requiere lógica adicional.
        }

        private sealed class ProductoGridItem
        {
            public int ProductoId { get; init; }
            public string Sku { get; init; } = string.Empty;
            public string Nombre { get; init; } = string.Empty;
            public string Categoria { get; init; } = string.Empty;
            public string Marca { get; init; } = string.Empty;
            public decimal Costo { get; init; }
            public decimal Precio { get; init; }
            public int Stock { get; init; }
        }
    }
}
