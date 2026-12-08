using BonaoSells.WinForms.Models;
using BonaoSells.WinForms.Services;

namespace BonaoSells.WinForms
{
    public partial class MarcasForm : Form
    {
        private List<MarcaDto> _marcas = [];
        private int? _marcaSeleccionadaId;

        public MarcasForm()
        {
            InitializeComponent();
            StartPosition = FormStartPosition.CenterScreen;
            Text = "BonaoSells - Marcas";

            FormHelper.ConfigurarGridSoloLectura(dgvMarcas);
            NavigationHelper.AgregarBotonVolverHome(this, new Point(80, 485), new Size(517, 34));

            Load += MarcasForm_Load;
            btnBuscar.Click += (_, _) => AplicarFiltro(txtBuscar.Text);
            txtBuscar.TextChanged += (_, _) => AplicarFiltro(txtBuscar.Text);
            txtBuscar.KeyDown += TxtBuscar_KeyDown;
            dgvMarcas.SelectionChanged += DgvMarcas_SelectionChanged;
            dgvMarcas.CellClick += DgvMarcas_SelectionChanged;
            btnNuevo.Click += (_, _) => LimpiarCampos();
            btnGuardar.Click += BtnGuardar_Click;
            btnEditar.Click += BtnEditar_Click;
            btnEliminar.Click += BtnEliminar_Click;
            btnCancelar.Click += (_, _) => LimpiarCampos();
        }

        private async void MarcasForm_Load(object? sender, EventArgs e)
        {
            await CargarMarcasAsync();
        }

        private async Task CargarMarcasAsync()
        {
            var res = await ApiClient.GetListAsync<MarcaDto>("api/marcas");
            if (!res.Exito || res.Data == null)
            {
                MessageBox.Show(res.MensajeError ?? "No se pudieron cargar las marcas.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            _marcas = res.Data;
            AplicarFiltro(txtBuscar.Text);
        }

        private void AplicarFiltro(string filtro)
        {
            var term = filtro.Trim();
            var lista = string.IsNullOrWhiteSpace(term)
                ? _marcas.ToList()
                : _marcas.Where(m =>
                    (!string.IsNullOrEmpty(m.Nombre) && m.Nombre.Contains(term, StringComparison.OrdinalIgnoreCase)) ||
                    (!string.IsNullOrEmpty(m.PaisOrigen) && m.PaisOrigen.Contains(term, StringComparison.OrdinalIgnoreCase)) ||
                    (!string.IsNullOrEmpty(m.SitioWeb) && m.SitioWeb.Contains(term, StringComparison.OrdinalIgnoreCase)))
                    .ToList();

            dgvMarcas.DataSource = null;
            dgvMarcas.DataSource = lista;

            if (dgvMarcas.Columns[nameof(MarcaDto.MarcaId)] is DataGridViewColumn idCol)
            {
                idCol.HeaderText = "ID";
                idCol.FillWeight = 25;
            }
            if (dgvMarcas.Columns[nameof(MarcaDto.Nombre)] is DataGridViewColumn nomCol)
                nomCol.HeaderText = "Nombre";
            if (dgvMarcas.Columns[nameof(MarcaDto.PaisOrigen)] is DataGridViewColumn paisCol)
                paisCol.HeaderText = "País de Origen";
            if (dgvMarcas.Columns[nameof(MarcaDto.SitioWeb)] is DataGridViewColumn webCol)
                webCol.HeaderText = "Sitio Web";

            LimpiarCampos();
        }

        private void DgvMarcas_SelectionChanged(object? sender, EventArgs e)
        {
            if (FormHelper.ObtenerSeleccionado<MarcaDto>(dgvMarcas) is not { } marca)
                return;

            _marcaSeleccionadaId = marca.MarcaId;
            txtNombre.Text = marca.Nombre ?? string.Empty;
            txtPaisOrigen.Text = marca.PaisOrigen ?? string.Empty;
            txtSitioWeb.Text = marca.SitioWeb ?? string.Empty;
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
            if (_marcaSeleccionadaId != null)
            {
                await ActualizarAsync(_marcaSeleccionadaId.Value);
                return;
            }

            if (!TryConstruirDto(out var dto, idExistente: 0))
                return;

            SetBotones(false);
            var res = await ApiClient.PostAsync<MarcaDto, MarcaDto>("api/marcas", dto);
            SetBotones(true);

            if (!res.Exito)
            {
                MessageBox.Show(res.MensajeError ?? "No se pudo crear la marca.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            MessageBox.Show("Marca creada correctamente.", "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information);
            await CargarMarcasAsync();
        }

        private async void BtnEditar_Click(object? sender, EventArgs e)
        {
            if (_marcaSeleccionadaId is null)
            {
                MessageBox.Show("Seleccione una marca de la tabla para editar.", "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            await ActualizarAsync(_marcaSeleccionadaId.Value);
        }

        private async Task ActualizarAsync(int id)
        {
            if (!TryConstruirDto(out var dto, idExistente: id))
                return;

            SetBotones(false);
            var res = await ApiClient.PutAsync($"api/marcas/{id}", dto);
            SetBotones(true);

            if (!res.Exito)
            {
                MessageBox.Show(res.MensajeError ?? "No se pudo actualizar la marca.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            MessageBox.Show("Marca actualizada correctamente.", "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information);
            await CargarMarcasAsync();
        }

        private async void BtnEliminar_Click(object? sender, EventArgs e)
        {
            if (_marcaSeleccionadaId is null)
            {
                MessageBox.Show("Seleccione una marca de la tabla para eliminar.", "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (!FormHelper.ConfirmarEliminacion(this, "la marca", txtNombre.Text))
                return;

            SetBotones(false);
            var res = await ApiClient.DeleteAsync($"api/marcas/{_marcaSeleccionadaId.Value}");
            SetBotones(true);

            if (!res.Exito)
            {
                MessageBox.Show(res.MensajeError ?? "No se pudo eliminar la marca.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            MessageBox.Show("Marca eliminada correctamente.", "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information);
            await CargarMarcasAsync();
        }

        private bool TryConstruirDto(out MarcaDto dto, int idExistente)
        {
            dto = new MarcaDto();
            var nombre = txtNombre.Text.Trim();
            if (string.IsNullOrWhiteSpace(nombre))
            {
                MessageBox.Show("El nombre de la marca es obligatorio.", "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtNombre.Focus();
                return false;
            }

            dto = new MarcaDto
            {
                MarcaId = idExistente,
                Nombre = nombre,
                PaisOrigen = FormHelper.TextoONull(txtPaisOrigen.Text),
                SitioWeb = FormHelper.TextoONull(txtSitioWeb.Text)
            };
            return true;
        }

        private void LimpiarCampos()
        {
            _marcaSeleccionadaId = null;
            txtNombre.Clear();
            txtPaisOrigen.Clear();
            txtSitioWeb.Clear();
            dgvMarcas.ClearSelection();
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
