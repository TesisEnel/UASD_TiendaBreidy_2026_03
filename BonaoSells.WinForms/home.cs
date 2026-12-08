using BonaoSells.WinForms.Services;

namespace BonaoSells.WinForms
{
    public partial class home : Form
    {
        private readonly ContextMenuStrip _menuConfiguracion = new();

        public home()
        {
            InitializeComponent();
            StartPosition = FormStartPosition.CenterScreen;
            Text = "BonaoSells - Menú Principal";

            ConfigurarMenuConfiguracion();

            Load += Home_Load;
            btnInicio.Click += BtnInicio_Click;
            btnProductos.Click += (_, _) => AbrirFormulario(() => new ProductosForm());
            btnVentas.Click += (_, _) => AbrirFormulario(() => new VentasForm());
            button2.Click += (_, _) => AbrirFormulario(() => new ComprasForm());
            btnReportes.Click += (_, _) => AbrirFormulario(() => new ReportesForm());
            btnProveedores.Click += (_, _) => AbrirFormulario(() => new ProveedoresForm());
            btnEmpleados.Click += (_, _) => AbrirFormulario(() => new EmpleadosForm());
            btnCategorias.Click += (_, _) => AbrirFormulario(() => new CategoriasForm());
            btnMarcas.Click += (_, _) => AbrirFormulario(() => new MarcasForm());
            btnCiudades.Click += (_, _) => AbrirFormulario(() => new CiudadesForm());
            btnMetodosPago.Click += (_, _) => AbrirFormulario(() => new MetodosPagoForm());
            btnUsuarios.Click += (_, _) => AbrirFormulario(() => new UsuariosForm());
            btnConfiguracion.Click += BtnConfiguracion_Click;
        }

        private void ConfigurarMenuConfiguracion()
        {
            _menuConfiguracion.Items.Add("Categorías", null, (_, _) => AbrirFormulario(() => new CategoriasForm()));
            _menuConfiguracion.Items.Add("Marcas", null, (_, _) => AbrirFormulario(() => new MarcasForm()));
            _menuConfiguracion.Items.Add("Ciudades", null, (_, _) => AbrirFormulario(() => new CiudadesForm()));
            _menuConfiguracion.Items.Add("Métodos de Pago", null, (_, _) => AbrirFormulario(() => new MetodosPagoForm()));
            _menuConfiguracion.Items.Add("Usuarios", null, (_, _) => AbrirFormulario(() => new UsuariosForm()));
        }

        private void Home_Load(object? sender, EventArgs e)
        {
            UserSession.AplicarEnMenu(lblUsuarioActual, lblRolUsuario);
        }

        private void BtnInicio_Click(object? sender, EventArgs e)
        {
            UserSession.AplicarEnMenu(lblUsuarioActual, lblRolUsuario);
        }

        private void BtnConfiguracion_Click(object? sender, EventArgs e)
        {
            _menuConfiguracion.Show(btnConfiguracion, new Point(0, btnConfiguracion.Height));
        }

        private void AbrirFormulario(Func<Form> crearFormulario)
        {
            Hide();
            using var form = crearFormulario();
            var result = form.ShowDialog(this);

            if (result == DialogResult.Retry)
            {
                DialogResult = DialogResult.Retry;
                Close();
                return;
            }

            UserSession.AplicarEnMenu(lblUsuarioActual, lblRolUsuario);
            Show();
        }

        private void label2_Click(object sender, EventArgs e)
        {
        }

        private void label1_Click(object sender, EventArgs e)
        {
        }

        private void label3_Click(object sender, EventArgs e)
        {
        }

        private void button1_Click(object sender, EventArgs e)
        {
            var confirmar = MessageBox.Show(
                "¿Desea cerrar la sesión actual?",
                "Cerrar sesión",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (confirmar != DialogResult.Yes)
                return;

            UserSession.Cerrar();
            DialogResult = DialogResult.Retry;
            Close();
        }

        private void panel2_Paint(object sender, PaintEventArgs e)
        {
        }

        private void panel1_Paint(object sender, PaintEventArgs e)
        {
        }

        private void btnClientes_Click(object sender, EventArgs e)
        {
            AbrirFormulario(() => new ClientesForm());
        }

        private void home_Load_1(object sender, EventArgs e)
        {

        }
    }
}
