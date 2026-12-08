using BonaoSells.WinForms.Models;
using BonaoSells.WinForms.Services;

namespace BonaoSells.WinForms
{
    public partial class ProveedoresForm : Form
    {
        private List<ProveedorDto> _proveedores = [];
        private int? _proveedorSeleccionadoId;
        private readonly CrudFormHelper<ProveedorDto> _crud;

        public ProveedoresForm()
        {
            InitializeComponent();
            StartPosition = FormStartPosition.CenterScreen;
            Text = "BonaoSells - Proveedores";

            NavigationHelper.AgregarBotonVolverHome(this, new Point(80, 525), new Size(517, 34));

            _crud = new CrudFormHelper<ProveedorDto>(
                owner: this,
                endpoint: "api/proveedores",
                nombreEntidad: "Proveedor",
                esFemenino: false,
                obtenerIdSeleccionado: () => _proveedorSeleccionadoId,
                tryConstruirDto: TryConstruirDto,
                obtenerNombreParaEliminar: () => txtNombre.Text,
                recargarAsync: CargarProveedoresAsync,
                btnNuevo, btnGuardar, btnEditar, btnEliminar, btnCancelar);

            _crud.ConfigurarEventosBasicos(
                dgvProveedores,
                txtBuscar,
                btnBuscar,
                AplicarFiltro,
                DgvProveedores_SelectionChanged,
                LimpiarCampos);

            Load += ProveedoresForm_Load;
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

        private bool TryConstruirDto(int idExistente, out ProveedorDto dto)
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
    }
}
