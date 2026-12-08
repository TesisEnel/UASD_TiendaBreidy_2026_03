using BonaoSells.WinForms.Models;
using BonaoSells.WinForms.Services;

namespace BonaoSells.WinForms
{
    public partial class MarcasForm : Form
    {
        private List<MarcaDto> _marcas = [];
        private int? _marcaSeleccionadaId;
        private readonly CrudFormHelper<MarcaDto> _crud;

        public MarcasForm()
        {
            InitializeComponent();
            StartPosition = FormStartPosition.CenterScreen;
            Text = "BonaoSells - Marcas";

            NavigationHelper.AgregarBotonVolverHome(this, new Point(80, 485), new Size(517, 34));

            _crud = new CrudFormHelper<MarcaDto>(
                owner: this,
                endpoint: "api/marcas",
                nombreEntidad: "Marca",
                esFemenino: true,
                obtenerIdSeleccionado: () => _marcaSeleccionadaId,
                tryConstruirDto: TryConstruirDto,
                obtenerNombreParaEliminar: () => txtNombre.Text,
                recargarAsync: CargarMarcasAsync,
                btnNuevo, btnGuardar, btnEditar, btnEliminar, btnCancelar);

            _crud.ConfigurarEventosBasicos(
                dgvMarcas,
                txtBuscar,
                btnBuscar,
                AplicarFiltro,
                DgvMarcas_SelectionChanged,
                LimpiarCampos);

            Load += MarcasForm_Load;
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

        private bool TryConstruirDto(int idExistente, out MarcaDto dto)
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
    }
}
