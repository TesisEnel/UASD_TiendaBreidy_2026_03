using BonaoSells.WinForms.Services;

namespace BonaoSells.WinForms
{
    public partial class loginForm : Form
    {
        public loginForm()
        {
            InitializeComponent();
            StartPosition = FormStartPosition.CenterScreen;
            AcceptButton = button1;
            button1.Click += button1_Click;
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            lblEstadoLogin.Text = string.Empty;
            txtUsuario.Focus();
        }

        private async void button1_Click(object? sender, EventArgs e)
        {
            var usuario = txtUsuario.Text.Trim();
            var contrasena = txtContrasena.Text;

            if (string.IsNullOrWhiteSpace(usuario) || string.IsNullOrWhiteSpace(contrasena))
            {
                MostrarEstado("Ingrese su usuario o correo y su contraseña.", esError: true);
                return;
            }

            SetCargando(true);
            MostrarEstado("Validando credenciales...", esError: false);

            var resultado = await ApiClient.LoginAsync(usuario, contrasena);

            SetCargando(false);

            if (!resultado.Exito || resultado.Usuario == null)
            {
                MostrarEstado(resultado.MensajeError ?? "Credenciales inválidas.", esError: true);
                txtContrasena.SelectAll();
                txtContrasena.Focus();
                return;
            }

            UserSession.Iniciar(resultado);
            lblEstadoLogin.Text = string.Empty;

            Hide();
            using var homeForm = new home();
            var dialogResult = await homeForm.ShowDialogAsync(this);

            if (dialogResult == DialogResult.Retry)
            {
                txtContrasena.Clear();
                lblEstadoLogin.Text = string.Empty;
                await ShowAsync();
                txtUsuario.Focus();
            }
            else
            {
                Close();
            }
        }

        private void SetCargando(bool cargando)
        {
            button1.Enabled = !cargando;
            label3.Enabled = !cargando;
            txtUsuario.Enabled = !cargando;
            txtContrasena.Enabled = !cargando;
        }

        private void MostrarEstado(string mensaje, bool esError)
        {
            lblEstadoLogin.ForeColor = esError ? Color.Crimson : Color.DimGray;
            lblEstadoLogin.Text = mensaje;
        }

        private void label2_Click(object sender, EventArgs e)
        {
            // Evento requerido por el diseñador de Windows Forms; no requiere lógica adicional.
        }

        private void label1_Click(object sender, EventArgs e)
        {
            // Evento requerido por el diseñador de Windows Forms; no requiere lógica adicional.
        }

        private void label3_Click(object sender, EventArgs e)
        {
            using var form = new crearUsuario();
            form.ShowDialog(this);
        }

        private void label2_Click_1(object sender, EventArgs e)
        {
            // Evento requerido por el diseñador de Windows Forms; no requiere lógica adicional.
        }

        private void lblEstadoLogin_Click(object sender, EventArgs e)
        {
            // Evento requerido por el diseñador de Windows Forms; no requiere lógica adicional.
        }
    }
}
