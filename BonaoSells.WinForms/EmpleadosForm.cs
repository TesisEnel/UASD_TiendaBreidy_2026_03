using BonaoSells.WinForms.Models;
using BonaoSells.WinForms.Services;

namespace BonaoSells.WinForms
{
    public partial class EmpleadosForm : Form
    {
        private List<EmpleadoDto> _empleados = [];
        private int? _empleadoSeleccionadoId;
        private readonly CrudFormHelper<EmpleadoDto> _crud;

        public EmpleadosForm()
        {
            InitializeComponent();
            StartPosition = FormStartPosition.CenterScreen;
            Text = "BonaoSells - Empleados";

            NavigationHelper.AgregarBotonVolverHome(this, new Point(80, 525), new Size(517, 34));

            _crud = new CrudFormHelper<EmpleadoDto>(
                owner: this,
                endpoint: "api/empleados",
                nombreEntidad: "Empleado",
                esFemenino: false,
                obtenerIdSeleccionado: () => _empleadoSeleccionadoId,
                tryConstruirDto: TryConstruirDto,
                obtenerNombreParaEliminar: () => $"{txtNombre.Text.Trim()} {txtApellido.Text.Trim()}".Trim(),
                recargarAsync: CargarEmpleadosAsync,
                btnNuevo, btnGuardar, btnEditar, btnEliminar, btnCancelar);

            _crud.ConfigurarEventosBasicos(
                dgvEmpleados,
                txtBuscar,
                btnBuscar,
                AplicarFiltro,
                DgvEmpleados_SelectionChanged,
                LimpiarCampos);

            Load += EmpleadosForm_Load;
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

        private bool TryConstruirDto(int idExistente, out EmpleadoDto dto)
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
