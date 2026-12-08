using BonaoSells.WinForms.Models;
using BonaoSells.WinForms.Services;

namespace BonaoSells.WinForms
{
    public partial class crearUsuario : Form
    {
        private readonly Label lblEmpleado = new();
        private readonly ComboBox cmbEmpleado = new();

        public crearUsuario()
        {
            InitializeComponent();
            StartPosition = FormStartPosition.CenterParent;
            Text = "BonaoSells - Crear usuario";
            AcceptButton = button1;

            textBox2.UseSystemPasswordChar = true;
            label4.MaximumSize = new Size(276, 0);
            label4.Location = new Point(20, 295);
            label4.Text = string.Empty;

            ConfigurarSelectorEmpleado();

            Load += CrearUsuario_Load;
            button1.Click += button1_Click;
        }

        private void ConfigurarSelectorEmpleado()
        {
            textBox1.Location = new Point(58, 74);
            textBox1.Size = new Size(200, 25);
            textBox2.Location = new Point(58, 140);
            textBox2.Size = new Size(200, 25);

            lblEmpleado.AutoSize = true;
            lblEmpleado.Location = new Point(126, 184);
            lblEmpleado.Name = "lblEmpleado";
            lblEmpleado.Text = "Empleado";

            cmbEmpleado.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbEmpleado.FormattingEnabled = true;
            cmbEmpleado.Location = new Point(58, 204);
            cmbEmpleado.Name = "cmbEmpleado";
            cmbEmpleado.Size = new Size(200, 25);
            cmbEmpleado.TabIndex = 13;

            button1.Location = new Point(98, 245);
            button1.Size = new Size(123, 28);

            panel1.Controls.Add(lblEmpleado);
            panel1.Controls.Add(cmbEmpleado);
        }

        private async void CrearUsuario_Load(object? sender, EventArgs e)
        {
            await CargarEmpleadosAsync();
        }

        private async Task CargarEmpleadosAsync()
        {
            MostrarEstado("Cargando empleados...", esError: false);
            button1.Enabled = false;

            var res = await ApiClient.GetListAsync<EmpleadoDto>("api/empleados");
            if (!res.Exito || res.Data == null)
            {
                MostrarEstado(res.MensajeError ?? "No se pudieron cargar los empleados.", esError: true);
                return;
            }

            if (res.Data.Count == 0)
            {
                MostrarEstado("No hay empleados registrados para asociar al usuario.", esError: true);
                return;
            }

            cmbEmpleado.DataSource = res.Data;
            cmbEmpleado.DisplayMember = nameof(EmpleadoDto.NombreCompleto);
            cmbEmpleado.ValueMember = nameof(EmpleadoDto.EmpleadoId);
            label4.Text = string.Empty;
            button1.Enabled = true;
        }

        private async void button1_Click(object? sender, EventArgs e)
        {
            var nombreUsuario = textBox1.Text.Trim();
            var contrasena = textBox2.Text;

            if (string.IsNullOrWhiteSpace(nombreUsuario) || string.IsNullOrWhiteSpace(contrasena))
            {
                MostrarEstado("Debe ingresar el nombre de usuario y la contraseña.", esError: true);
                return;
            }

            if (cmbEmpleado.SelectedValue is not int empleadoId || empleadoId <= 0)
            {
                MostrarEstado("Debe seleccionar un empleado.", esError: true);
                return;
            }

            button1.Enabled = false;
            MostrarEstado("Creando usuario...", esError: false);

            var payload = new CrearUsuarioRequest
            {
                Usuario = new UsuarioDto
                {
                    EmpleadoId = empleadoId,
                    NombreUsuario = nombreUsuario,
                    Activo = true
                },
                Contrasena = contrasena
            };

            var res = await ApiClient.PostAsync<CrearUsuarioRequest, UsuarioDto>("api/usuarios", payload);
            button1.Enabled = true;

            if (!res.Exito)
            {
                MostrarEstado(res.MensajeError ?? "No se pudo crear el usuario.", esError: true);
                return;
            }

            label4.ForeColor = Color.SeaGreen;
            label4.Text = $"Usuario '{nombreUsuario}' creado correctamente.";
            textBox1.Clear();
            textBox2.Clear();
            textBox1.Focus();
        }

        private void MostrarEstado(string mensaje, bool esError)
        {
            label4.ForeColor = esError ? Color.Crimson : Color.DimGray;
            label4.Text = mensaje;
        }

        private void label2_Click(object sender, EventArgs e)
        {
            // Evento requerido por el diseñador de Windows Forms; no requiere lógica adicional.
        }
    }
}
