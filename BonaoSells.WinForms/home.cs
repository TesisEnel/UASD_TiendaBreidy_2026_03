using BonaoSells.WinForms.Services;

namespace BonaoSells.WinForms
{
    public partial class home : Form
    {
        public home()
        {
            InitializeComponent();
            StartPosition = FormStartPosition.CenterScreen;
            Text = "BonaoSells - Menú Principal";

            Load += Home_Load;
            btnInicio.Click += BtnInicio_Click;
            btnProductos.Click += BtnProductos_Click;
            btnConfiguracion.Click += BtnCategorias_Click;
            btnVentas.Click += (_, _) => AbrirFormulario(() => new VentasForm());
            button2.Click += (_, _) => AbrirFormulario(() => new ComprasForm());
            btnReportes.Click += (_, _) => AbrirFormulario(() => new ReportesForm());
            btnProveedores.Click += (_, _) => MostrarModuloPendiente("Proveedores");
            btnEmpleados.Click += (_, _) => MostrarModuloPendiente("Empleados");
        }

        private void Home_Load(object? sender, EventArgs e)
        {
            UserSession.AplicarEnMenu(lblUsuarioActual, lblRolUsuario);
        }

        private void BtnInicio_Click(object? sender, EventArgs e)
        {
            UserSession.AplicarEnMenu(lblUsuarioActual, lblRolUsuario);
        }

        private void BtnProductos_Click(object? sender, EventArgs e)
        {
            AbrirFormulario(() => new ProductosForm());
        }

        private void BtnCategorias_Click(object? sender, EventArgs e)
        {
            AbrirFormulario(() => new CategoriasForm());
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

        private static void MostrarModuloPendiente(string nombreModulo)
        {
            MessageBox.Show(
                $"El módulo '{nombreModulo}' aún no tiene un diseño creado.",
                "BonaoSells",
                MessageBoxButtons.OK,
                MessageBoxIcon.Information);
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
            MostrarModuloPendiente("Clientes");
        }
    }
}
