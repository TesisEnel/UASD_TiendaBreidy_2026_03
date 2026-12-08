using BonaoSells.WinForms.Models;
using BonaoSells.WinForms.Services;

namespace BonaoSells.WinForms
{
    public partial class CiudadesForm : Form
    {
        private List<CiudadDto> _ciudades = [];
        private int? _ciudadSeleccionadaId;

        public CiudadesForm()
        {
            InitializeComponent();
            StartPosition = FormStartPosition.CenterScreen;
            Text = "BonaoSells - Ciudades";

            FormHelper.ConfigurarGridSoloLectura(dgvCiudades);
            NavigationHelper.AgregarBotonVolverHome(this, new Point(80, 428), new Size(517, 34));

            btnBuscar.Click += (_, _) => AplicarFiltro(txtBuscar.Text);
            txtBuscar.TextChanged += (_, _) => AplicarFiltro(txtBuscar.Text);
            txtBuscar.KeyDown += TxtBuscar_KeyDown;
            dgvCiudades.SelectionChanged += DgvCiudades_SelectionChanged;
            dgvCiudades.CellClick += DgvCiudades_SelectionChanged;
            btnNuevo.Click += (_, _) => LimpiarCampos();
            btnGuardar.Click += BtnGuardar_Click;
            btnEditar.Click += BtnEditar_Click;
            btnEliminar.Click += BtnEliminar_Click;
            btnCancelar.Click += (_, _) => LimpiarCampos();
        }

        private async void CiudadesForm_Load(object? sender, EventArgs e)
        {
            await CargarCiudadesAsync();
        }

        private async Task CargarCiudadesAsync()
        {
            var res = await ApiClient.GetListAsync<CiudadDto>("api/ciudades");
            if (!res.Exito || res.Data == null)
            {
                MessageBox.Show(res.MensajeError ?? "No se pudieron cargar las ciudades.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            _ciudades = res.Data;
            AplicarFiltro(txtBuscar.Text);
        }

        private void AplicarFiltro(string filtro)
        {
            var term = filtro.Trim();
            var lista = string.IsNullOrWhiteSpace(term)
                ? _ciudades.ToList()
                : _ciudades
                    .Where(c => !string.IsNullOrEmpty(c.Nombre) && c.Nombre.Contains(term, StringComparison.OrdinalIgnoreCase))
                    .ToList();

            dgvCiudades.DataSource = null;
            dgvCiudades.DataSource = lista;

            if (dgvCiudades.Columns[nameof(CiudadDto.CiudadId)] is DataGridViewColumn idCol)
            {
                idCol.HeaderText = "ID";
                idCol.FillWeight = 25;
            }
            if (dgvCiudades.Columns[nameof(CiudadDto.Nombre)] is DataGridViewColumn nomCol)
                nomCol.HeaderText = "Nombre";

            LimpiarCampos();
        }

        private void DgvCiudades_SelectionChanged(object? sender, EventArgs e)
        {
            if (FormHelper.ObtenerSeleccionado<CiudadDto>(dgvCiudades) is not { } ciudad)
                return;

            _ciudadSeleccionadaId = ciudad.CiudadId;
            txtNombre.Text = ciudad.Nombre;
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
            if (_ciudadSeleccionadaId != null)
            {
                await ActualizarAsync(_ciudadSeleccionadaId.Value);
                return;
            }

            var nombre = txtNombre.Text.Trim();
            if (string.IsNullOrWhiteSpace(nombre))
            {
                MessageBox.Show("El nombre de la ciudad es obligatorio.", "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtNombre.Focus();
                return;
            }

            SetBotones(false);
            var res = await ApiClient.PostAsync<CiudadDto, CiudadDto>("api/ciudades", new CiudadDto { Nombre = nombre });
            SetBotones(true);

            if (!res.Exito)
            {
                MessageBox.Show(res.MensajeError ?? "No se pudo crear la ciudad.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            MessageBox.Show("Ciudad creada correctamente.", "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information);
            await CargarCiudadesAsync();
        }

        private async void BtnEditar_Click(object? sender, EventArgs e)
        {
            if (_ciudadSeleccionadaId is null)
            {
                MessageBox.Show("Seleccione una ciudad de la tabla para editar.", "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            await ActualizarAsync(_ciudadSeleccionadaId.Value);
        }

        private async Task ActualizarAsync(int id)
        {
            var nombre = txtNombre.Text.Trim();
            if (string.IsNullOrWhiteSpace(nombre))
            {
                MessageBox.Show("El nombre de la ciudad es obligatorio.", "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtNombre.Focus();
                return;
            }

            var dto = new CiudadDto { CiudadId = id, Nombre = nombre };

            SetBotones(false);
            var res = await ApiClient.PutAsync($"api/ciudades/{id}", dto);
            SetBotones(true);

            if (!res.Exito)
            {
                MessageBox.Show(res.MensajeError ?? "No se pudo actualizar la ciudad.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            MessageBox.Show("Ciudad actualizada correctamente.", "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information);
            await CargarCiudadesAsync();
        }

        private async void BtnEliminar_Click(object? sender, EventArgs e)
        {
            if (_ciudadSeleccionadaId is null)
            {
                MessageBox.Show("Seleccione una ciudad de la tabla para eliminar.", "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (!FormHelper.ConfirmarEliminacion(this, "la ciudad", txtNombre.Text))
                return;

            SetBotones(false);
            var res = await ApiClient.DeleteAsync($"api/ciudades/{_ciudadSeleccionadaId.Value}");
            SetBotones(true);

            if (!res.Exito)
            {
                MessageBox.Show(res.MensajeError ?? "No se pudo eliminar la ciudad.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            MessageBox.Show("Ciudad eliminada correctamente.", "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information);
            await CargarCiudadesAsync();
        }

        private void LimpiarCampos()
        {
            _ciudadSeleccionadaId = null;
            txtNombre.Clear();
            dgvCiudades.ClearSelection();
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
    }
}
