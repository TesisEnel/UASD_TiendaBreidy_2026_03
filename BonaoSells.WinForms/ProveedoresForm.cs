using BonaoSells.WinForms.Models;
using BonaoSells.WinForms.Services;

namespace BonaoSells.WinForms
{
    public partial class ProveedoresForm : Form
    {
        private List<ProveedorDto> _proveedores = [];
        private int? _proveedorSeleccionadoId;

        public ProveedoresForm()
        {
            InitializeComponent();
            StartPosition = FormStartPosition.CenterScreen;
            Text = "BonaoSells - Proveedores";

            FormHelper.ConfigurarGridSoloLectura(dgvProveedores);
            NavigationHelper.AgregarBotonVolverHome(this, new Point(80, 525), new Size(517, 34));

            Load += ProveedoresForm_Load;
            btnBuscar.Click += (_, _) => AplicarFiltro(txtBuscar.Text);
            txtBuscar.TextChanged += (_, _) => AplicarFiltro(txtBuscar.Text);
            txtBuscar.KeyDown += TxtBuscar_KeyDown;
            dgvProveedores.SelectionChanged += DgvProveedores_SelectionChanged;
            dgvProveedores.CellClick += DgvProveedores_SelectionChanged;
            btnNuevo.Click += (_, _) => LimpiarCampos();
            btnGuardar.Click += BtnGuardar_Click;
            btnEditar.Click += BtnEditar_Click;
            btnEliminar.Click += BtnEliminar_Click;
            btnCancelar.Click += (_, _) => LimpiarCampos();
        }

        private async void ProveedoresForm_Load(object? sender, EventArgs e)
        {
            await CargarProveedoresAsync();
        }

        private async Task CargarProveedoresAsync()
        {
            var res = await ApiClient.GetListAsync<ProveedorDto>("api/proveedores");
            if (!res.Exito || res.Data == null)
            {
                MessageBox.Show(res.MensajeError ?? "No se pudieron cargar los proveedores.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            _proveedores = res.Data;
            AplicarFiltro(txtBuscar.Text);
        }

        private void AplicarFiltro(string filtro)
        {
            var term = filtro.Trim();
            var lista = string.IsNullOrWhiteSpace(term)
                ? _proveedores.ToList()
                : _proveedores.Where(p =>
                    (!string.IsNullOrEmpty(p.NombreEmpresa) && p.NombreEmpresa.Contains(term, StringComparison.OrdinalIgnoreCase)) ||
                    (!string.IsNullOrEmpty(p.ContactoNombre) && p.ContactoNombre.Contains(term, StringComparison.OrdinalIgnoreCase)) ||
                    (!string.IsNullOrEmpty(p.Email) && p.Email.Contains(term, StringComparison.OrdinalIgnoreCase)) ||
                    (!string.IsNullOrEmpty(p.Telefono) && p.Telefono.Contains(term, StringComparison.OrdinalIgnoreCase)))
                    .ToList();

            dgvProveedores.DataSource = null;
            dgvProveedores.DataSource = lista;

            if (dgvProveedores.Columns[nameof(ProveedorDto.ProveedorId)] is DataGridViewColumn idCol)
            {
                idCol.HeaderText = "ID";
                idCol.FillWeight = 28;
            }
            if (dgvProveedores.Columns[nameof(ProveedorDto.NombreEmpresa)] is DataGridViewColumn empCol)
                empCol.HeaderText = "Empresa";
            if (dgvProveedores.Columns[nameof(ProveedorDto.ContactoNombre)] is DataGridViewColumn conCol)
                conCol.HeaderText = "Contacto";
            if (dgvProveedores.Columns[nameof(ProveedorDto.Telefono)] is DataGridViewColumn telCol)
                telCol.HeaderText = "Teléfono";
            if (dgvProveedores.Columns[nameof(ProveedorDto.Direccion)] is DataGridViewColumn dirCol)
                dirCol.HeaderText = "Dirección";

            LimpiarCampos();
        }

        private void DgvProveedores_SelectionChanged(object? sender, EventArgs e)
        {
            if (FormHelper.ObtenerSeleccionado<ProveedorDto>(dgvProveedores) is not { } prov)
                return;

            _proveedorSeleccionadoId = prov.ProveedorId;
            txtNombre.Text = prov.NombreEmpresa ?? string.Empty;
            txtContacto.Text = prov.ContactoNombre ?? string.Empty;
            txtEmail.Text = prov.Email ?? string.Empty;
            mtxtTelefono.Text = prov.Telefono ?? string.Empty;
            txtDireccion.Text = prov.Direccion ?? string.Empty;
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
            if (_proveedorSeleccionadoId != null)
            {
                await ActualizarAsync(_proveedorSeleccionadoId.Value);
                return;
            }

            if (!TryConstruirDto(out var dto, idExistente: 0))
                return;

            SetBotones(false);
            var res = await ApiClient.PostAsync<ProveedorDto, ProveedorDto>("api/proveedores", dto);
            SetBotones(true);

            if (!res.Exito)
            {
                MessageBox.Show(res.MensajeError ?? "No se pudo crear el proveedor.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            MessageBox.Show("Proveedor creado correctamente.", "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information);
            await CargarProveedoresAsync();
        }

        private async void BtnEditar_Click(object? sender, EventArgs e)
        {
            if (_proveedorSeleccionadoId is null)
            {
                MessageBox.Show("Seleccione un proveedor de la tabla para editar.", "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            await ActualizarAsync(_proveedorSeleccionadoId.Value);
        }

        private async Task ActualizarAsync(int id)
        {
            if (!TryConstruirDto(out var dto, idExistente: id))
                return;

            SetBotones(false);
            var res = await ApiClient.PutAsync($"api/proveedores/{id}", dto);
            SetBotones(true);

            if (!res.Exito)
            {
                MessageBox.Show(res.MensajeError ?? "No se pudo actualizar el proveedor.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            MessageBox.Show("Proveedor actualizado correctamente.", "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information);
            await CargarProveedoresAsync();
        }

        private async void BtnEliminar_Click(object? sender, EventArgs e)
        {
            if (_proveedorSeleccionadoId is null)
            {
                MessageBox.Show("Seleccione un proveedor de la tabla para eliminar.", "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (!FormHelper.ConfirmarEliminacion(this, "el proveedor", txtNombre.Text))
                return;

            SetBotones(false);
            var res = await ApiClient.DeleteAsync($"api/proveedores/{_proveedorSeleccionadoId.Value}");
            SetBotones(true);

            if (!res.Exito)
            {
                MessageBox.Show(res.MensajeError ?? "No se pudo eliminar el proveedor.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            MessageBox.Show("Proveedor eliminado correctamente.", "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information);
            await CargarProveedoresAsync();
        }

        private bool TryConstruirDto(out ProveedorDto dto, int idExistente)
        {
            dto = new ProveedorDto();

            var empresa = txtNombre.Text.Trim();
            if (string.IsNullOrWhiteSpace(empresa))
            {
                MessageBox.Show("El nombre de la empresa es obligatorio.", "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtNombre.Focus();
                return false;
            }

            var email = FormHelper.TextoONull(txtEmail.Text);
            if (!FormHelper.EsEmailValido(email))
            {
                MessageBox.Show("El correo electrónico no tiene un formato válido.", "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtEmail.Focus();
                return false;
            }

            dto = new ProveedorDto
            {
                ProveedorId = idExistente,
                NombreEmpresa = empresa,
                ContactoNombre = FormHelper.TextoONull(txtContacto.Text),
                Email = email,
                Telefono = FormHelper.TextoONull(mtxtTelefono.Text),
                Direccion = FormHelper.TextoONull(txtDireccion.Text)
            };
            return true;
        }

        private void LimpiarCampos()
        {
            _proveedorSeleccionadoId = null;
            txtNombre.Clear();
            txtContacto.Clear();
            txtEmail.Clear();
            mtxtTelefono.Clear();
            txtDireccion.Clear();
            dgvProveedores.ClearSelection();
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
