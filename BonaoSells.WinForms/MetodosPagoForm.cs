using BonaoSells.WinForms.Models;
using BonaoSells.WinForms.Services;

namespace BonaoSells.WinForms
{
    public partial class MetodosPagoForm : Form
    {
        private List<MetodoPagoDto> _metodos = [];
        private int? _metodoSeleccionadoId;

        public MetodosPagoForm()
        {
            InitializeComponent();
            StartPosition = FormStartPosition.CenterScreen;

            cmbEstado.Items.AddRange(["Activo", "Inactivo"]);
            cmbEstado.SelectedIndex = 0;

            dgvMetodosPago.ReadOnly = true;
            dgvMetodosPago.AllowUserToAddRows = false;
            dgvMetodosPago.AllowUserToDeleteRows = false;
            dgvMetodosPago.MultiSelect = false;
            dgvMetodosPago.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvMetodosPago.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            NavigationHelper.AgregarBotonVolverHome(this, new Point(20, 340), new Size(260, 34));

            Load += MetodosPagoForm_Load;
            btnBuscar.Click += (_, _) => AplicarFiltro(txtBuscar.Text);
            txtBuscar.KeyDown += TxtBuscar_KeyDown;
            dgvMetodosPago.SelectionChanged += DgvMetodosPago_SelectionChanged;
            btnNuevo.Click += (_, _) => LimpiarCampos();
            btnGuardar.Click += BtnGuardar_Click;
            btnEditar.Click += BtnEditar_Click;
            btnEliminar.Click += BtnEliminar_Click;
            btnCancelar.Click += (_, _) => LimpiarCampos();
        }

        private async void MetodosPagoForm_Load(object? sender, EventArgs e)
        {
            await CargarMetodosAsync();
        }

        private async Task CargarMetodosAsync()
        {
            var res = await ApiClient.GetListAsync<MetodoPagoDto>("api/metodopagos");
            if (!res.Exito || res.Data == null)
            {
                MessageBox.Show(res.MensajeError ?? "No se pudieron cargar los métodos de pago.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            _metodos = res.Data;
            AplicarFiltro(txtBuscar.Text);
        }

        private void AplicarFiltro(string filtro)
        {
            var term = filtro.Trim();
            var lista = _metodos
                .Where(m => string.IsNullOrWhiteSpace(term) || m.Nombre.Contains(term, StringComparison.OrdinalIgnoreCase))
                .Select(m => new MetodoPagoGridItem
                {
                    MetodoPagoId = m.MetodoPagoId,
                    Nombre = m.Nombre,
                    Estado = "Activo"
                })
                .ToList();

            dgvMetodosPago.DataSource = null;
            dgvMetodosPago.DataSource = lista;

            if (dgvMetodosPago.Columns[nameof(MetodoPagoGridItem.MetodoPagoId)] is DataGridViewColumn idCol)
            {
                idCol.HeaderText = "ID";
                idCol.FillWeight = 30;
            }

            LimpiarCampos();
        }

        private void DgvMetodosPago_SelectionChanged(object? sender, EventArgs e)
        {
            if (dgvMetodosPago.CurrentRow?.DataBoundItem is not MetodoPagoGridItem item)
                return;

            _metodoSeleccionadoId = item.MetodoPagoId;
            txtNombre.Text = item.Nombre;
            cmbEstado.SelectedIndex = 0;
        }

        private void TxtBuscar_KeyDown(object? sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                e.SuppressKeyPress = true;
                AplicarFiltro(txtBuscar.Text);
            }
        }

        private async void BtnGuardar_Click(object? sender, EventArgs e)
        {
            if (_metodoSeleccionadoId != null)
            {
                await ActualizarAsync(_metodoSeleccionadoId.Value);
                return;
            }

            var nombre = txtNombre.Text.Trim();
            if (string.IsNullOrWhiteSpace(nombre))
            {
                MessageBox.Show("El nombre del método de pago es obligatorio.", "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtNombre.Focus();
                return;
            }

            SetBotones(false);
            var res = await ApiClient.PostAsync<MetodoPagoDto, MetodoPagoDto>("api/metodopagos", new MetodoPagoDto { Nombre = nombre });
            SetBotones(true);

            if (!res.Exito)
            {
                MessageBox.Show(res.MensajeError ?? "No se pudo crear el método de pago.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            MessageBox.Show("Método de pago creado correctamente.", "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information);
            await CargarMetodosAsync();
        }

        private async void BtnEditar_Click(object? sender, EventArgs e)
        {
            if (_metodoSeleccionadoId is null)
            {
                MessageBox.Show("Seleccione un método de pago de la tabla para editar.", "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            await ActualizarAsync(_metodoSeleccionadoId.Value);
        }

        private async Task ActualizarAsync(int id)
        {
            var nombre = txtNombre.Text.Trim();
            if (string.IsNullOrWhiteSpace(nombre))
            {
                MessageBox.Show("El nombre del método de pago es obligatorio.", "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtNombre.Focus();
                return;
            }

            var dto = new MetodoPagoDto { MetodoPagoId = id, Nombre = nombre };

            SetBotones(false);
            var res = await ApiClient.PutAsync($"api/metodopagos/{id}", dto);
            SetBotones(true);

            if (!res.Exito)
            {
                MessageBox.Show(res.MensajeError ?? "No se pudo actualizar el método de pago.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            MessageBox.Show("Método de pago actualizado correctamente.", "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information);
            await CargarMetodosAsync();
        }

        private async void BtnEliminar_Click(object? sender, EventArgs e)
        {
            if (_metodoSeleccionadoId is null)
            {
                MessageBox.Show("Seleccione un método de pago de la tabla para eliminar.", "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (MessageBox.Show($"¿Está seguro de eliminar '{txtNombre.Text}'?", "Confirmar", MessageBoxButtons.YesNo, MessageBoxIcon.Warning) != DialogResult.Yes)
                return;

            SetBotones(false);
            var res = await ApiClient.DeleteAsync($"api/metodopagos/{_metodoSeleccionadoId.Value}");
            SetBotones(true);

            if (!res.Exito)
            {
                MessageBox.Show(res.MensajeError ?? "No se pudo eliminar el método de pago.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            MessageBox.Show("Método de pago eliminado correctamente.", "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information);
            await CargarMetodosAsync();
        }

        private void LimpiarCampos()
        {
            _metodoSeleccionadoId = null;
            txtNombre.Clear();
            cmbEstado.SelectedIndex = 0;
            dgvMetodosPago.ClearSelection();
            txtNombre.Focus();
        }

        private void SetBotones(bool enabled)
        {
            btnNuevo.Enabled = enabled;
            btnGuardar.Enabled = enabled;
            btnEditar.Enabled = enabled;
            btnEliminar.Enabled = enabled;
            btnCancelar.Enabled = enabled;
        }

        private sealed class MetodoPagoGridItem
        {
            public int MetodoPagoId { get; init; }
            public string Nombre { get; init; } = string.Empty;
            public string Estado { get; init; } = string.Empty;
        }
    }
}
