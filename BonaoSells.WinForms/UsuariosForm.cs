using BonaoSells.WinForms.Models;
using BonaoSells.WinForms.Services;

namespace BonaoSells.WinForms
{
    public partial class UsuariosForm : Form
    {
        private readonly Button btnCambiarContrasena = new();
        private List<UsuarioDto> _usuarios = [];
        private List<EmpleadoDto> _empleados = [];
        private int? _usuarioSeleccionadoId;

        public UsuariosForm()
        {
            InitializeComponent();
            StartPosition = FormStartPosition.CenterScreen;
            ClientSize = new Size(896, 496);
            dgvUsuarios.Height = 406;

            cmbEstado.Items.AddRange(["Activo", "Inactivo"]);
            cmbEstado.SelectedIndex = 0;

            FormHelper.ConfigurarGridSoloLectura(dgvUsuarios);

            btnCambiarContrasena.Name = "btnCambiarContrasena";
            btnCambiarContrasena.Text = "Cambiar contraseña";
            btnCambiarContrasena.Location = new Point(20, 394);
            btnCambiarContrasena.Size = new Size(260, 34);
            btnCambiarContrasena.UseVisualStyleBackColor = true;
            btnCambiarContrasena.Click += BtnCambiarContrasena_Click;
            Controls.Add(btnCambiarContrasena);

            NavigationHelper.AgregarBotonVolverHome(this, new Point(20, 436), new Size(260, 34));

            Load += UsuariosForm_Load;
            btnBuscar.Click += (_, _) => AplicarFiltro(txtBuscar.Text);
            txtBuscar.TextChanged += (_, _) => AplicarFiltro(txtBuscar.Text);
            txtBuscar.KeyDown += TxtBuscar_KeyDown;
            dgvUsuarios.SelectionChanged += DgvUsuarios_SelectionChanged;
            dgvUsuarios.CellClick += DgvUsuarios_SelectionChanged;
            btnNuevo.Click += (_, _) => LimpiarCampos();
            btnGuardar.Click += BtnGuardar_Click;
            btnEditar.Click += BtnEditar_Click;
            btnActivar.Click += async (_, _) => await CambiarEstadoAsync(true);
            btnDesactivar.Click += async (_, _) => await CambiarEstadoAsync(false);
            btnEliminar.Click += BtnEliminar_Click;
        }

        private async void UsuariosForm_Load(object? sender, EventArgs e)
        {
            await CargarDatosAsync();
        }

        private async Task CargarDatosAsync()
        {
            var empleadosTask = ApiClient.GetListAsync<EmpleadoDto>("api/empleados");
            var usuariosTask = ApiClient.GetListAsync<UsuarioDto>("api/usuarios");
            await Task.WhenAll(empleadosTask, usuariosTask);

            var empRes = await empleadosTask;
            if (empRes.Exito && empRes.Data != null)
            {
                _empleados = empRes.Data;
                cmbEmpleado.DataSource = _empleados;
                cmbEmpleado.DisplayMember = nameof(EmpleadoDto.NombreCompleto);
                cmbEmpleado.ValueMember = nameof(EmpleadoDto.EmpleadoId);
            }

            var usrRes = await usuariosTask;
            if (!usrRes.Exito || usrRes.Data == null)
            {
                MessageBox.Show(usrRes.MensajeError ?? "No se pudieron cargar los usuarios.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            _usuarios = usrRes.Data;
            AplicarFiltro(txtBuscar.Text);
        }

        private void AplicarFiltro(string filtro)
        {
            var term = filtro.Trim();
            var lista = _usuarios
                .Where(u =>
                    string.IsNullOrWhiteSpace(term) ||
                    u.NombreUsuario.Contains(term, StringComparison.OrdinalIgnoreCase) ||
                    ObtenerNombreEmpleado(u.EmpleadoId).Contains(term, StringComparison.OrdinalIgnoreCase))
                .Select(u => new UsuarioGridItem
                {
                    UsuarioId = u.UsuarioId,
                    EmpleadoId = u.EmpleadoId,
                    NombreUsuario = u.NombreUsuario,
                    Empleado = ObtenerNombreEmpleado(u.EmpleadoId),
                    Estado = u.Activo ? "Activo" : "Inactivo",
                    Activo = u.Activo
                })
                .ToList();

            dgvUsuarios.DataSource = null;
            dgvUsuarios.DataSource = lista;

            if (dgvUsuarios.Columns[nameof(UsuarioGridItem.EmpleadoId)] is DataGridViewColumn empIdCol)
                empIdCol.Visible = false;
            if (dgvUsuarios.Columns[nameof(UsuarioGridItem.Activo)] is DataGridViewColumn actCol)
                actCol.Visible = false;
            if (dgvUsuarios.Columns[nameof(UsuarioGridItem.UsuarioId)] is DataGridViewColumn idCol)
            {
                idCol.HeaderText = "ID";
                idCol.FillWeight = 30;
            }
            if (dgvUsuarios.Columns[nameof(UsuarioGridItem.NombreUsuario)] is DataGridViewColumn usrCol)
                usrCol.HeaderText = "Usuario";

            LimpiarCampos();
        }

        private string ObtenerNombreEmpleado(int empleadoId) =>
            _empleados.FirstOrDefault(e => e.EmpleadoId == empleadoId)?.NombreCompleto ?? $"Empleado #{empleadoId}";

        private void DgvUsuarios_SelectionChanged(object? sender, EventArgs e)
        {
            if (FormHelper.ObtenerSeleccionado<UsuarioGridItem>(dgvUsuarios) is not { } item)
                return;

            _usuarioSeleccionadoId = item.UsuarioId;
            txtNombreUsuario.Text = item.NombreUsuario;
            if (_empleados.Any(emp => emp.EmpleadoId == item.EmpleadoId))
                cmbEmpleado.SelectedValue = item.EmpleadoId;
            cmbEstado.SelectedIndex = item.Activo ? 0 : 1;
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
            if (_usuarioSeleccionadoId != null)
            {
                await ActualizarUsuarioAsync(_usuarioSeleccionadoId.Value);
                return;
            }

            if (!ValidarCampos(out var nombreUsuario, out var empleadoId, out var activo))
                return;

            var contrasena = PromptHelper.PedirContrasena(this, "Contraseña del nuevo usuario");
            if (string.IsNullOrWhiteSpace(contrasena))
                return;

            var payload = new CrearUsuarioRequest
            {
                Usuario = new UsuarioDto
                {
                    NombreUsuario = nombreUsuario,
                    EmpleadoId = empleadoId,
                    Activo = activo
                },
                Contrasena = contrasena
            };

            SetBotones(false);
            var res = await ApiClient.PostAsync<CrearUsuarioRequest, UsuarioDto>("api/usuarios", payload);
            SetBotones(true);

            if (!res.Exito)
            {
                MessageBox.Show(res.MensajeError ?? "No se pudo crear el usuario.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            MessageBox.Show("Usuario creado correctamente.", "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information);
            await CargarDatosAsync();
        }

        private async void BtnEditar_Click(object? sender, EventArgs e)
        {
            if (_usuarioSeleccionadoId is null)
            {
                MessageBox.Show("Seleccione un usuario de la tabla para editar.", "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            await ActualizarUsuarioAsync(_usuarioSeleccionadoId.Value);
        }

        private async Task ActualizarUsuarioAsync(int usuarioId)
        {
            if (!ValidarCampos(out var nombreUsuario, out var empleadoId, out var activo))
                return;

            var dto = new UsuarioDto
            {
                UsuarioId = usuarioId,
                NombreUsuario = nombreUsuario,
                EmpleadoId = empleadoId,
                Activo = activo
            };

            SetBotones(false);
            var res = await ApiClient.PutAsync($"api/usuarios/{usuarioId}", dto);
            SetBotones(true);

            if (!res.Exito)
            {
                MessageBox.Show(res.MensajeError ?? "No se pudo actualizar el usuario.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            MessageBox.Show("Usuario actualizado correctamente.", "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information);
            await CargarDatosAsync();
        }

        private async Task CambiarEstadoAsync(bool activo)
        {
            if (_usuarioSeleccionadoId is null)
            {
                MessageBox.Show("Seleccione un usuario de la tabla.", "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            var actual = _usuarios.FirstOrDefault(u => u.UsuarioId == _usuarioSeleccionadoId.Value);
            if (actual == null)
                return;

            var dto = new UsuarioDto
            {
                UsuarioId = actual.UsuarioId,
                EmpleadoId = actual.EmpleadoId,
                NombreUsuario = actual.NombreUsuario,
                Activo = activo
            };

            SetBotones(false);
            var res = await ApiClient.PutAsync($"api/usuarios/{actual.UsuarioId}", dto);
            SetBotones(true);

            if (!res.Exito)
            {
                MessageBox.Show(res.MensajeError ?? "No se pudo cambiar el estado del usuario.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            await CargarDatosAsync();
        }

        private async void BtnCambiarContrasena_Click(object? sender, EventArgs e)
        {
            if (_usuarioSeleccionadoId is null)
            {
                MessageBox.Show("Seleccione un usuario de la tabla para cambiar su contraseña.", "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            var nueva = PromptHelper.PedirContrasena(this, $"Nueva contraseña para '{txtNombreUsuario.Text}'");
            if (string.IsNullOrWhiteSpace(nueva))
                return;

            SetBotones(false);
            var res = await ApiClient.PatchAsync(
                $"api/usuarios/{_usuarioSeleccionadoId.Value}/contrasena",
                new CambiarContrasenaRequest { NuevaContrasena = nueva });
            SetBotones(true);

            if (!res.Exito)
            {
                MessageBox.Show(res.MensajeError ?? "No se pudo cambiar la contraseña.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            MessageBox.Show("Contraseña actualizada correctamente.", "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private async void BtnEliminar_Click(object? sender, EventArgs e)
        {
            if (_usuarioSeleccionadoId is null)
            {
                MessageBox.Show("Seleccione un usuario de la tabla para eliminar.", "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (MessageBox.Show($"¿Desea eliminar el usuario '{txtNombreUsuario.Text}'?", "Confirmar", MessageBoxButtons.YesNo, MessageBoxIcon.Warning) != DialogResult.Yes)
                return;

            SetBotones(false);
            var res = await ApiClient.DeleteAsync($"api/usuarios/{_usuarioSeleccionadoId.Value}");
            SetBotones(true);

            if (!res.Exito)
            {
                MessageBox.Show(res.MensajeError ?? "No se pudo eliminar el usuario.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            MessageBox.Show("Usuario eliminado correctamente.", "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information);
            await CargarDatosAsync();
        }

        private bool ValidarCampos(out string nombreUsuario, out int empleadoId, out bool activo)
        {
            nombreUsuario = txtNombreUsuario.Text.Trim();
            empleadoId = 0;
            activo = cmbEstado.SelectedIndex == 0;

            if (string.IsNullOrWhiteSpace(nombreUsuario))
            {
                MessageBox.Show("El nombre de usuario es obligatorio.", "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtNombreUsuario.Focus();
                return false;
            }

            if (cmbEmpleado.SelectedValue is not int empId || empId <= 0)
            {
                MessageBox.Show("Debe seleccionar un empleado.", "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                cmbEmpleado.Focus();
                return false;
            }

            empleadoId = empId;
            return true;
        }

        private void LimpiarCampos()
        {
            _usuarioSeleccionadoId = null;
            txtNombreUsuario.Clear();
            if (cmbEmpleado.Items.Count > 0)
                cmbEmpleado.SelectedIndex = 0;
            cmbEstado.SelectedIndex = 0;
            dgvUsuarios.ClearSelection();
            txtNombreUsuario.Focus();
        }

        private void SetBotones(bool enabled)
        {
            btnNuevo.Enabled = enabled;
            btnGuardar.Enabled = enabled;
            btnEditar.Enabled = enabled;
            btnActivar.Enabled = enabled;
            btnDesactivar.Enabled = enabled;
            btnEliminar.Enabled = enabled;
            btnCambiarContrasena.Enabled = enabled;
        }

        private sealed class UsuarioGridItem
        {
            public int UsuarioId { get; init; }
            public int EmpleadoId { get; init; }
            public string NombreUsuario { get; init; } = string.Empty;
            public string Empleado { get; init; } = string.Empty;
            public string Estado { get; init; } = string.Empty;
            public bool Activo { get; init; }
        }
    }
}
