using BonaoSells.WinForms.Models;
using BonaoSells.WinForms.Services;

namespace BonaoSells.WinForms
{
    public partial class EmpleadosForm : Form
    {
        private List<EmpleadoDto> _empleados = [];
        private int? _empleadoSeleccionadoId;

        public EmpleadosForm()
        {
            InitializeComponent();
            StartPosition = FormStartPosition.CenterScreen;
            Text = "BonaoSells - Empleados";

            FormHelper.ConfigurarGridSoloLectura(dgvEmpleados);
            NavigationHelper.AgregarBotonVolverHome(this, new Point(80, 525), new Size(517, 34));

            Load += EmpleadosForm_Load;
            btnBuscar.Click += (_, _) => AplicarFiltro(txtBuscar.Text);
            txtBuscar.TextChanged += (_, _) => AplicarFiltro(txtBuscar.Text);
            txtBuscar.KeyDown += TxtBuscar_KeyDown;
            dgvEmpleados.SelectionChanged += DgvEmpleados_SelectionChanged;
            dgvEmpleados.CellClick += DgvEmpleados_SelectionChanged;
            btnNuevo.Click += (_, _) => LimpiarCampos();
            btnGuardar.Click += BtnGuardar_Click;
            btnEditar.Click += BtnEditar_Click;
            btnEliminar.Click += BtnEliminar_Click;
            btnCancelar.Click += (_, _) => LimpiarCampos();
        }

        private async void EmpleadosForm_Load(object? sender, EventArgs e)
        {
            await CargarEmpleadosAsync();
        }

        private async Task CargarEmpleadosAsync()
        {
            var res = await ApiClient.GetListAsync<EmpleadoDto>("api/empleados");
            if (!res.Exito || res.Data == null)
            {
                MessageBox.Show(res.MensajeError ?? "No se pudieron cargar los empleados.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            _empleados = res.Data;
            AplicarFiltro(txtBuscar.Text);
        }

        private void AplicarFiltro(string filtro)
        {
            var term = filtro.Trim();
            var lista = _empleados
                .Where(e =>
                    string.IsNullOrWhiteSpace(term) ||
                    (!string.IsNullOrEmpty(e.Nombre) && e.Nombre.Contains(term, StringComparison.OrdinalIgnoreCase)) ||
                    (!string.IsNullOrEmpty(e.Apellido) && e.Apellido.Contains(term, StringComparison.OrdinalIgnoreCase)) ||
                    (!string.IsNullOrEmpty(e.Cargo) && e.Cargo.Contains(term, StringComparison.OrdinalIgnoreCase)) ||
                    (!string.IsNullOrEmpty(e.Email) && e.Email.Contains(term, StringComparison.OrdinalIgnoreCase)))
                .Select(e => new EmpleadoGridItem
                {
                    EmpleadoId = e.EmpleadoId,
                    NombreCompleto = e.NombreCompleto,
                    Cargo = e.Cargo ?? "-",
                    Email = e.Email ?? "-",
                    Telefono = e.Telefono ?? "-",
                    FechaContratacion = e.FechaContratacion?.ToString("dd/MM/yyyy") ?? "-"
                })
                .ToList();

            dgvEmpleados.DataSource = null;
            dgvEmpleados.DataSource = lista;

            if (dgvEmpleados.Columns[nameof(EmpleadoGridItem.EmpleadoId)] is DataGridViewColumn idCol)
            {
                idCol.HeaderText = "ID";
                idCol.FillWeight = 28;
            }
            if (dgvEmpleados.Columns[nameof(EmpleadoGridItem.NombreCompleto)] is DataGridViewColumn nomCol)
                nomCol.HeaderText = "Nombre";
            if (dgvEmpleados.Columns[nameof(EmpleadoGridItem.FechaContratacion)] is DataGridViewColumn fecCol)
                fecCol.HeaderText = "Contratación";

            LimpiarCampos();
        }

        private void DgvEmpleados_SelectionChanged(object? sender, EventArgs e)
        {
            if (FormHelper.ObtenerSeleccionado<EmpleadoGridItem>(dgvEmpleados) is not { } item)
                return;

            var emp = _empleados.FirstOrDefault(x => x.EmpleadoId == item.EmpleadoId);
            if (emp == null)
                return;

            _empleadoSeleccionadoId = emp.EmpleadoId;
            txtNombre.Text = emp.Nombre ?? string.Empty;
            txtApellido.Text = emp.Apellido ?? string.Empty;
            txtCargo.Text = emp.Cargo ?? string.Empty;
            txtEmail.Text = emp.Email ?? string.Empty;
            mtxtTelefono.Text = emp.Telefono ?? string.Empty;
            dtpFechaContratacion.Value = emp.FechaContratacion.HasValue
                ? emp.FechaContratacion.Value.ToDateTime(TimeOnly.MinValue)
                : DateTime.Today;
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
            if (_empleadoSeleccionadoId != null)
            {
                await ActualizarAsync(_empleadoSeleccionadoId.Value);
                return;
            }

            if (!TryConstruirDto(out var dto, idExistente: 0))
                return;

            SetBotones(false);
            var res = await ApiClient.PostAsync<EmpleadoDto, EmpleadoDto>("api/empleados", dto);
            SetBotones(true);

            if (!res.Exito)
            {
                MessageBox.Show(res.MensajeError ?? "No se pudo crear el empleado.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            MessageBox.Show("Empleado creado correctamente.", "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information);
            await CargarEmpleadosAsync();
        }

        private async void BtnEditar_Click(object? sender, EventArgs e)
        {
            if (_empleadoSeleccionadoId is null)
            {
                MessageBox.Show("Seleccione un empleado de la tabla para editar.", "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            await ActualizarAsync(_empleadoSeleccionadoId.Value);
        }

        private async Task ActualizarAsync(int id)
        {
            if (!TryConstruirDto(out var dto, idExistente: id))
                return;

            SetBotones(false);
            var res = await ApiClient.PutAsync($"api/empleados/{id}", dto);
            SetBotones(true);

            if (!res.Exito)
            {
                MessageBox.Show(res.MensajeError ?? "No se pudo actualizar el empleado.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            MessageBox.Show("Empleado actualizado correctamente.", "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information);
            await CargarEmpleadosAsync();
        }

        private async void BtnEliminar_Click(object? sender, EventArgs e)
        {
            if (_empleadoSeleccionadoId is null)
            {
                MessageBox.Show("Seleccione un empleado de la tabla para eliminar.", "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            var nombreCompleto = $"{txtNombre.Text.Trim()} {txtApellido.Text.Trim()}".Trim();
            if (!FormHelper.ConfirmarEliminacion(this, "el empleado", nombreCompleto))
                return;

            SetBotones(false);
            var res = await ApiClient.DeleteAsync($"api/empleados/{_empleadoSeleccionadoId.Value}");
            SetBotones(true);

            if (!res.Exito)
            {
                MessageBox.Show(res.MensajeError ?? "No se pudo eliminar el empleado.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            MessageBox.Show("Empleado eliminado correctamente.", "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information);
            await CargarEmpleadosAsync();
        }

        private bool TryConstruirDto(out EmpleadoDto dto, int idExistente)
        {
            dto = new EmpleadoDto();

            var nombre = txtNombre.Text.Trim();
            if (string.IsNullOrWhiteSpace(nombre))
            {
                MessageBox.Show("El nombre del empleado es obligatorio.", "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtNombre.Focus();
                return false;
            }

            var apellido = txtApellido.Text.Trim();
            if (string.IsNullOrWhiteSpace(apellido))
            {
                MessageBox.Show("El apellido del empleado es obligatorio.", "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtApellido.Focus();
                return false;
            }

            var email = FormHelper.TextoONull(txtEmail.Text);
            if (!FormHelper.EsEmailValido(email))
            {
                MessageBox.Show("El correo electrónico no tiene un formato válido.", "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtEmail.Focus();
                return false;
            }

            dto = new EmpleadoDto
            {
                EmpleadoId = idExistente,
                Nombre = nombre,
                Apellido = apellido,
                Cargo = FormHelper.TextoONull(txtCargo.Text),
                Email = email,
                Telefono = FormHelper.TextoONull(mtxtTelefono.Text),
                FechaContratacion = DateOnly.FromDateTime(dtpFechaContratacion.Value)
            };
            return true;
        }

        private void LimpiarCampos()
        {
            _empleadoSeleccionadoId = null;
            txtNombre.Clear();
            txtApellido.Clear();
            txtCargo.Clear();
            txtEmail.Clear();
            mtxtTelefono.Clear();
            dtpFechaContratacion.Value = DateTime.Today;
            dgvEmpleados.ClearSelection();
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

        private sealed class EmpleadoGridItem
        {
            public int EmpleadoId { get; init; }
            public string NombreCompleto { get; init; } = string.Empty;
            public string Cargo { get; init; } = string.Empty;
            public string Email { get; init; } = string.Empty;
            public string Telefono { get; init; } = string.Empty;
            public string FechaContratacion { get; init; } = string.Empty;
        }
    }
}
