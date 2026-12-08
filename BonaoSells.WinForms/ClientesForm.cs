using BonaoSells.WinForms.Models;
using BonaoSells.WinForms.Services;

namespace BonaoSells.WinForms
{
    public partial class ClientesForm : Form
    {
        private List<ClienteDto> _clientes = [];
        private List<CiudadDto> _ciudades = [];
        private int? _clienteSeleccionadoId;

        public ClientesForm()
        {
            InitializeComponent();
            StartPosition = FormStartPosition.CenterScreen;
            Text = "BonaoSells - Clientes";
            ClientSize = new Size(696, 585);

            cmbCiudad.DropDownStyle = ComboBoxStyle.DropDownList;
            dtpFechaRegistro.Format = DateTimePickerFormat.Short;

            FormHelper.ConfigurarGridSoloLectura(dgvClientes);
            NavigationHelper.AgregarBotonVolverHome(this, new Point(80, 538), new Size(517, 34));

            Load += ClientesForm_Load;
            btnBuscar.Click += (_, _) => AplicarFiltro(txtBuscar.Text);
            txtBuscar.TextChanged += (_, _) => AplicarFiltro(txtBuscar.Text);
            txtBuscar.KeyDown += TxtBuscar_KeyDown;
            dgvClientes.SelectionChanged += DgvClientes_SelectionChanged;
            dgvClientes.CellClick += DgvClientes_SelectionChanged;
            btnNuevo.Click += (_, _) => LimpiarCampos();
            btnGuardar.Click += BtnGuardar_Click;
            btnEditar.Click += BtnEditar_Click;
            btnEliminar.Click += BtnEliminar_Click;
            btnCancelar.Click += (_, _) => LimpiarCampos();
        }

        private async void ClientesForm_Load(object? sender, EventArgs e)
        {
            await CargarDatosAsync();
        }

        private async Task CargarDatosAsync()
        {
            var ciudadesTask = ApiClient.GetListAsync<CiudadDto>("api/ciudades");
            var clientesTask = ApiClient.GetListAsync<ClienteDto>("api/clientes");
            await Task.WhenAll(ciudadesTask, clientesTask);

            var ciuRes = await ciudadesTask;
            if (ciuRes.Exito && ciuRes.Data != null)
            {
                _ciudades = ciuRes.Data;
                var opciones = new List<CiudadDto> { new() { CiudadId = 0, Nombre = "(Sin ciudad)" } };
                opciones.AddRange(_ciudades);
                cmbCiudad.DataSource = opciones;
                cmbCiudad.DisplayMember = nameof(CiudadDto.Nombre);
                cmbCiudad.ValueMember = nameof(CiudadDto.CiudadId);
            }

            var cliRes = await clientesTask;
            if (!cliRes.Exito || cliRes.Data == null)
            {
                MessageBox.Show(cliRes.MensajeError ?? "No se pudieron cargar los clientes.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            _clientes = cliRes.Data;
            AplicarFiltro(txtBuscar.Text);
        }

        private void AplicarFiltro(string filtro)
        {
            var term = filtro.Trim();
            var lista = _clientes
                .Where(c =>
                    string.IsNullOrWhiteSpace(term) ||
                    (!string.IsNullOrEmpty(c.NombreCompleto) && c.NombreCompleto.Contains(term, StringComparison.OrdinalIgnoreCase)) ||
                    (!string.IsNullOrEmpty(c.DocumentoIdentidad) && c.DocumentoIdentidad.Contains(term, StringComparison.OrdinalIgnoreCase)) ||
                    (!string.IsNullOrEmpty(c.Email) && c.Email.Contains(term, StringComparison.OrdinalIgnoreCase)) ||
                    (!string.IsNullOrEmpty(c.Telefono) && c.Telefono.Contains(term, StringComparison.OrdinalIgnoreCase)) ||
                    ObtenerNombreCiudad(c.CiudadId).Contains(term, StringComparison.OrdinalIgnoreCase))
                .Select(c => new ClienteGridItem
                {
                    ClienteId = c.ClienteId,
                    NombreCompleto = c.NombreCompleto ?? string.Empty,
                    DocumentoIdentidad = c.DocumentoIdentidad ?? "-",
                    Telefono = c.Telefono ?? "-",
                    Email = c.Email ?? "-",
                    Ciudad = ObtenerNombreCiudad(c.CiudadId),
                    FechaRegistro = c.FechaRegistro?.ToString("dd/MM/yyyy") ?? "-"
                })
                .ToList();

            dgvClientes.DataSource = null;
            dgvClientes.DataSource = lista;

            if (dgvClientes.Columns[nameof(ClienteGridItem.ClienteId)] is DataGridViewColumn idCol)
            {
                idCol.HeaderText = "ID";
                idCol.FillWeight = 30;
            }
            if (dgvClientes.Columns[nameof(ClienteGridItem.NombreCompleto)] is DataGridViewColumn nomCol)
                nomCol.HeaderText = "Nombre";
            if (dgvClientes.Columns[nameof(ClienteGridItem.DocumentoIdentidad)] is DataGridViewColumn docCol)
                docCol.HeaderText = "Documento";
            if (dgvClientes.Columns[nameof(ClienteGridItem.FechaRegistro)] is DataGridViewColumn fecCol)
                fecCol.HeaderText = "Registro";

            LimpiarCampos();
        }

        private string ObtenerNombreCiudad(int? ciudadId) =>
            ciudadId.HasValue
                ? _ciudades.FirstOrDefault(c => c.CiudadId == ciudadId.Value)?.Nombre ?? "-"
                : "-";

        private void DgvClientes_SelectionChanged(object? sender, EventArgs e)
        {
            if (FormHelper.ObtenerSeleccionado<ClienteGridItem>(dgvClientes) is not { } item)
                return;

            var cliente = _clientes.FirstOrDefault(c => c.ClienteId == item.ClienteId);
            if (cliente == null)
                return;

            _clienteSeleccionadoId = cliente.ClienteId;
            txtNombreCompleto.Text = cliente.NombreCompleto ?? string.Empty;
            txtDocumentoIdentidad.Text = cliente.DocumentoIdentidad ?? string.Empty;
            txtEmail.Text = cliente.Email ?? string.Empty;
            mtxtTelefono.Text = cliente.Telefono ?? string.Empty;
            txtDireccion.Text = cliente.Direccion ?? string.Empty;
            dtpFechaRegistro.Value = cliente.FechaRegistro.HasValue
                ? cliente.FechaRegistro.Value.ToDateTime(TimeOnly.MinValue)
                : DateTime.Today;

            if (cliente.CiudadId.HasValue && _ciudades.Any(c => c.CiudadId == cliente.CiudadId.Value))
                cmbCiudad.SelectedValue = cliente.CiudadId.Value;
            else if (cmbCiudad.Items.Count > 0)
                cmbCiudad.SelectedIndex = 0;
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
            if (_clienteSeleccionadoId != null)
            {
                await ActualizarAsync(_clienteSeleccionadoId.Value);
                return;
            }

            if (!TryConstruirDto(out var dto, idExistente: 0))
                return;

            SetBotones(false);
            var res = await ApiClient.PostAsync<ClienteDto, ClienteDto>("api/clientes", dto);
            SetBotones(true);

            if (!res.Exito)
            {
                MessageBox.Show(res.MensajeError ?? "No se pudo crear el cliente.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            MessageBox.Show("Cliente creado correctamente.", "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information);
            await CargarDatosAsync();
        }

        private async void BtnEditar_Click(object? sender, EventArgs e)
        {
            if (_clienteSeleccionadoId is null)
            {
                MessageBox.Show("Seleccione un cliente de la tabla para editar.", "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            await ActualizarAsync(_clienteSeleccionadoId.Value);
        }

        private async Task ActualizarAsync(int id)
        {
            if (!TryConstruirDto(out var dto, idExistente: id))
                return;

            SetBotones(false);
            var res = await ApiClient.PutAsync($"api/clientes/{id}", dto);
            SetBotones(true);

            if (!res.Exito)
            {
                MessageBox.Show(res.MensajeError ?? "No se pudo actualizar el cliente.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            MessageBox.Show("Cliente actualizado correctamente.", "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information);
            await CargarDatosAsync();
        }

        private async void BtnEliminar_Click(object? sender, EventArgs e)
        {
            if (_clienteSeleccionadoId is null)
            {
                MessageBox.Show("Seleccione un cliente de la tabla para eliminar.", "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (!FormHelper.ConfirmarEliminacion(this, "el cliente", txtNombreCompleto.Text))
                return;

            SetBotones(false);
            var res = await ApiClient.DeleteAsync($"api/clientes/{_clienteSeleccionadoId.Value}");
            SetBotones(true);

            if (!res.Exito)
            {
                MessageBox.Show(res.MensajeError ?? "No se pudo eliminar el cliente.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            MessageBox.Show("Cliente eliminado correctamente.", "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information);
            await CargarDatosAsync();
        }

        private bool TryConstruirDto(out ClienteDto dto, int idExistente)
        {
            dto = new ClienteDto();

            var nombre = txtNombreCompleto.Text.Trim();
            if (string.IsNullOrWhiteSpace(nombre))
            {
                MessageBox.Show("El nombre completo del cliente es obligatorio.", "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtNombreCompleto.Focus();
                return false;
            }

            var email = FormHelper.TextoONull(txtEmail.Text);
            if (!FormHelper.EsEmailValido(email))
            {
                MessageBox.Show("El correo electrónico no tiene un formato válido.", "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtEmail.Focus();
                return false;
            }

            int? ciudadId = cmbCiudad.SelectedValue is int cid && cid > 0 ? cid : null;

            dto = new ClienteDto
            {
                ClienteId = idExistente,
                NombreCompleto = nombre,
                DocumentoIdentidad = FormHelper.TextoONull(txtDocumentoIdentidad.Text),
                Email = email,
                Telefono = FormHelper.TextoONull(mtxtTelefono.Text),
                Direccion = FormHelper.TextoONull(txtDireccion.Text),
                FechaRegistro = DateOnly.FromDateTime(dtpFechaRegistro.Value),
                CiudadId = ciudadId
            };
            return true;
        }

        private void LimpiarCampos()
        {
            _clienteSeleccionadoId = null;
            txtNombreCompleto.Clear();
            txtDocumentoIdentidad.Clear();
            txtEmail.Clear();
            mtxtTelefono.Clear();
            txtDireccion.Clear();
            dtpFechaRegistro.Value = DateTime.Today;
            if (cmbCiudad.Items.Count > 0)
                cmbCiudad.SelectedIndex = 0;
            dgvClientes.ClearSelection();
            txtNombreCompleto.Focus();
        }

        private void SetBotones(bool enabled)
        {
            btnNuevo.Enabled = enabled;
            btnGuardar.Enabled = enabled;
            btnEditar.Enabled = enabled;
            btnEliminar.Enabled = enabled;
            btnCancelar.Enabled = enabled;
        }

        private sealed class ClienteGridItem
        {
            public int ClienteId { get; init; }
            public string NombreCompleto { get; init; } = string.Empty;
            public string DocumentoIdentidad { get; init; } = string.Empty;
            public string Telefono { get; init; } = string.Empty;
            public string Email { get; init; } = string.Empty;
            public string Ciudad { get; init; } = string.Empty;
            public string FechaRegistro { get; init; } = string.Empty;
        }
    }
}
