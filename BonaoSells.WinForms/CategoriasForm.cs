using BonaoSells.WinForms.Models;
using BonaoSells.WinForms.Services;

namespace BonaoSells.WinForms
{
    public partial class CategoriasForm : Form
    {
        private List<CategoriaDto> _categorias = [];
        private int? _categoriaSeleccionadaId;

        public CategoriasForm()
        {
            InitializeComponent();
            StartPosition = FormStartPosition.CenterScreen;
            Text = "BonaoSells - Categorías";
            btnCancelarCategoria.Text = "Cancelar";

            ConfigurarGrid();
            NavigationHelper.AgregarBotonVolverHome(this, new Point(40, 326), new Size(290, 34));

            Load += CategoriasForm_Load;
            btnBuscar.Click += BtnBuscar_Click;
            txtBuscar.KeyDown += TxtBuscar_KeyDown;
            dgvProductos.SelectionChanged += DgvProductos_SelectionChanged;
            btnNuevaCategoria.Click += BtnNuevaCategoria_Click;
            btnEditarCategoria.Click += BtnEditarCategoria_Click;
            btnCancelarCategoria.Click += BtnCancelarCategoria_Click;
            btnCerrarSesion.Click += BtnCerrarSesion_Click;
        }

        private void ConfigurarGrid()
        {
            dgvProductos.ReadOnly = true;
            dgvProductos.AllowUserToAddRows = false;
            dgvProductos.AllowUserToDeleteRows = false;
            dgvProductos.MultiSelect = false;
            dgvProductos.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvProductos.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
        }

        private async void CategoriasForm_Load(object? sender, EventArgs e)
        {
            UserSession.AplicarEnMenu(lblUsuarioActual, lblRolUsuario);
            await CargarCategoriasAsync();
        }

        private async Task CargarCategoriasAsync()
        {
            var res = await ApiClient.GetListAsync<CategoriaDto>("api/categorias");
            if (!res.Exito || res.Data == null)
            {
                MessageBox.Show(
                    res.MensajeError ?? "No se pudieron cargar las categorías.",
                    "Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
                return;
            }

            _categorias = res.Data;
            AplicarFiltro(txtBuscar.Text);
        }

        private void AplicarFiltro(string filtro)
        {
            var termino = filtro.Trim();
            var lista = string.IsNullOrWhiteSpace(termino)
                ? _categorias
                : _categorias.Where(c =>
                    (!string.IsNullOrEmpty(c.Nombre) && c.Nombre.Contains(termino, StringComparison.OrdinalIgnoreCase)) ||
                    (!string.IsNullOrEmpty(c.Descripcion) && c.Descripcion.Contains(termino, StringComparison.OrdinalIgnoreCase)))
                    .ToList();

            dgvProductos.DataSource = null;
            dgvProductos.DataSource = lista;

            if (dgvProductos.Columns[nameof(CategoriaDto.CategoriaId)] is DataGridViewColumn idCol)
            {
                idCol.HeaderText = "ID";
                idCol.FillWeight = 25;
            }
            if (dgvProductos.Columns[nameof(CategoriaDto.Nombre)] is DataGridViewColumn nomCol)
                nomCol.HeaderText = "Nombre";
            if (dgvProductos.Columns[nameof(CategoriaDto.Descripcion)] is DataGridViewColumn descCol)
                descCol.HeaderText = "Descripción";

            LimpiarCampos();
        }

        private void DgvProductos_SelectionChanged(object? sender, EventArgs e)
        {
            if (dgvProductos.CurrentRow?.DataBoundItem is not CategoriaDto categoria)
                return;

            _categoriaSeleccionadaId = categoria.CategoriaId;
            txtNombreCategorias.Text = categoria.Nombre ?? string.Empty;
            textBox1.Text = categoria.Descripcion ?? string.Empty;
        }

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

        private async void BtnNuevaCategoria_Click(object? sender, EventArgs e)
        {
            var nombre = txtNombreCategorias.Text.Trim();
            if (string.IsNullOrWhiteSpace(nombre))
            {
                MessageBox.Show("El nombre de la categoría es obligatorio.", "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtNombreCategorias.Focus();
                return;
            }

            var dto = new CategoriaDto
            {
                Nombre = nombre,
                Descripcion = string.IsNullOrWhiteSpace(textBox1.Text) ? null : textBox1.Text.Trim()
            };

            SetBotonesHabilitados(false);
            var res = await ApiClient.PostAsync<CategoriaDto, CategoriaDto>("api/categorias", dto);
            SetBotonesHabilitados(true);

            if (!res.Exito)
            {
                MessageBox.Show(res.MensajeError ?? "No se pudo crear la categoría.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            MessageBox.Show("Categoría creada correctamente.", "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information);
            await CargarCategoriasAsync();
        }

        private async void BtnEditarCategoria_Click(object? sender, EventArgs e)
        {
            if (_categoriaSeleccionadaId is null)
            {
                MessageBox.Show("Seleccione una categoría de la tabla para editar.", "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            var nombre = txtNombreCategorias.Text.Trim();
            if (string.IsNullOrWhiteSpace(nombre))
            {
                MessageBox.Show("El nombre de la categoría es obligatorio.", "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtNombreCategorias.Focus();
                return;
            }

            var dto = new CategoriaDto
            {
                CategoriaId = _categoriaSeleccionadaId.Value,
                Nombre = nombre,
                Descripcion = string.IsNullOrWhiteSpace(textBox1.Text) ? null : textBox1.Text.Trim()
            };

            SetBotonesHabilitados(false);
            var res = await ApiClient.PutAsync($"api/categorias/{_categoriaSeleccionadaId.Value}", dto);
            SetBotonesHabilitados(true);

            if (!res.Exito)
            {
                MessageBox.Show(res.MensajeError ?? "No se pudo actualizar la categoría.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            MessageBox.Show("Categoría actualizada correctamente.", "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information);
            await CargarCategoriasAsync();
        }

        private async void btnEliminarProducto_Click(object sender, EventArgs e)
        {
            if (_categoriaSeleccionadaId is null)
            {
                MessageBox.Show("Seleccione una categoría de la tabla para eliminar.", "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            var confirmar = MessageBox.Show(
                $"¿Está seguro de eliminar la categoría '{txtNombreCategorias.Text}'?",
                "Confirmar eliminación",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Warning);

            if (confirmar != DialogResult.Yes)
                return;

            SetBotonesHabilitados(false);
            var res = await ApiClient.DeleteAsync($"api/categorias/{_categoriaSeleccionadaId.Value}");
            SetBotonesHabilitados(true);

            if (!res.Exito)
            {
                MessageBox.Show(res.MensajeError ?? "No se pudo eliminar la categoría.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            MessageBox.Show("Categoría eliminada correctamente.", "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information);
            await CargarCategoriasAsync();
        }

        private void BtnCancelarCategoria_Click(object? sender, EventArgs e)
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

        private void LimpiarCampos()
        {
            _categoriaSeleccionadaId = null;
            txtNombreCategorias.Clear();
            textBox1.Clear();
            dgvProductos.ClearSelection();
        }

        private void SetBotonesHabilitados(bool habilitado)
        {
            btnNuevaCategoria.Enabled = habilitado;
            btnEditarCategoria.Enabled = habilitado;
            btnEliminarCategoria.Enabled = habilitado;
            btnCancelarCategoria.Enabled = habilitado;
        }
    }
}
