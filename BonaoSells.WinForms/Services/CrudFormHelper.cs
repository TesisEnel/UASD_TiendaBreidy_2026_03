namespace BonaoSells.WinForms.Services;

public delegate bool TryConstruirDtoHandler<TDto>(int idExistente, out TDto dto);

/// <summary>
/// Centraliza el cableado de búsqueda, selección y operaciones CRUD estándar
/// para los formularios de mantenimiento de entidades.
/// </summary>
public sealed class CrudFormHelper<TDto> where TDto : class
{
    private readonly Form _owner;
    private readonly string _endpoint;
    private readonly string _nombreEntidad;
    private readonly string _entidadLower;
    private readonly string _articuloDefinido;
    private readonly string _articuloIndefinido;
    private readonly string _terminacionGenero;
    private readonly Func<int?> _obtenerIdSeleccionado;
    private readonly TryConstruirDtoHandler<TDto> _tryConstruirDto;
    private readonly Func<string?> _obtenerNombreParaEliminar;
    private readonly Func<Task> _recargarAsync;
    private readonly Button _btnNuevo;
    private readonly Button _btnGuardar;
    private readonly Button _btnEditar;
    private readonly Button _btnEliminar;
    private readonly Button _btnCancelar;
    private readonly Control[] _botones;

    public CrudFormHelper(
        Form owner,
        string endpoint,
        string nombreEntidad,
        bool esFemenino,
        Func<int?> obtenerIdSeleccionado,
        TryConstruirDtoHandler<TDto> tryConstruirDto,
        Func<string?> obtenerNombreParaEliminar,
        Func<Task> recargarAsync,
        Button btnNuevo,
        Button btnGuardar,
        Button btnEditar,
        Button btnEliminar,
        Button btnCancelar)
    {
        _owner = owner;
        _endpoint = endpoint;
        _nombreEntidad = nombreEntidad;
        _entidadLower = nombreEntidad.ToLowerInvariant();
        _articuloDefinido = esFemenino ? "la" : "el";
        _articuloIndefinido = esFemenino ? "una" : "un";
        _terminacionGenero = esFemenino ? "a" : "o";
        _obtenerIdSeleccionado = obtenerIdSeleccionado;
        _tryConstruirDto = tryConstruirDto;
        _obtenerNombreParaEliminar = obtenerNombreParaEliminar;
        _recargarAsync = recargarAsync;
        _btnNuevo = btnNuevo;
        _btnGuardar = btnGuardar;
        _btnEditar = btnEditar;
        _btnEliminar = btnEliminar;
        _btnCancelar = btnCancelar;
        _botones = [btnNuevo, btnGuardar, btnEditar, btnEliminar, btnCancelar];
    }

    public void ConfigurarEventosBasicos(
        DataGridView grid,
        TextBox txtBuscar,
        Button btnBuscar,
        Action<string> aplicarFiltro,
        EventHandler onSelectionChanged,
        Action limpiarCampos)
    {
        FormHelper.ConfigurarGridSoloLectura(grid);

        btnBuscar.Click += (_, _) => aplicarFiltro(txtBuscar.Text);
        txtBuscar.TextChanged += (_, _) => aplicarFiltro(txtBuscar.Text);
        txtBuscar.KeyDown += (_, e) =>
        {
            if (e.KeyCode == Keys.Enter)
            {
                e.SuppressKeyPress = true;
                aplicarFiltro(txtBuscar.Text);
            }
        };

        grid.SelectionChanged += onSelectionChanged;
        grid.CellClick += (s, e) => onSelectionChanged(s, e);

        _btnNuevo.Click += (_, _) => limpiarCampos();
        _btnGuardar.Click += async (_, _) => await GuardarAsync();
        _btnEditar.Click += async (_, _) => await EditarAsync();
        _btnEliminar.Click += async (_, _) => await EliminarAsync();
        _btnCancelar.Click += (_, _) => limpiarCampos();
    }

    public async Task GuardarAsync()
    {
        var idSeleccionado = _obtenerIdSeleccionado();
        if (idSeleccionado != null)
        {
            await ActualizarAsync(idSeleccionado.Value);
            return;
        }

        if (!_tryConstruirDto(0, out var dto))
            return;

        SetBotones(false);
        var res = await ApiClient.PostAsync<TDto, TDto>(_endpoint, dto);
        SetBotones(true);

        if (!res.Exito)
        {
            MessageBox.Show(
                res.MensajeError ?? $"No se pudo crear {_articuloDefinido} {_entidadLower}.",
                "Error",
                MessageBoxButtons.OK,
                MessageBoxIcon.Error);
            return;
        }

        MessageBox.Show(
            $"{_nombreEntidad} cread{_terminacionGenero} correctamente.",
            "Éxito",
            MessageBoxButtons.OK,
            MessageBoxIcon.Information);
        await _recargarAsync();
    }

    public async Task EditarAsync()
    {
        var idSeleccionado = _obtenerIdSeleccionado();
        if (idSeleccionado is null)
        {
            MessageBox.Show(
                $"Seleccione {_articuloIndefinido} {_entidadLower} de la tabla para editar.",
                "Validación",
                MessageBoxButtons.OK,
                MessageBoxIcon.Warning);
            return;
        }

        await ActualizarAsync(idSeleccionado.Value);
    }

    public async Task ActualizarAsync(int id)
    {
        if (!_tryConstruirDto(id, out var dto))
            return;

        SetBotones(false);
        var res = await ApiClient.PutAsync($"{_endpoint}/{id}", dto);
        SetBotones(true);

        if (!res.Exito)
        {
            MessageBox.Show(
                res.MensajeError ?? $"No se pudo actualizar {_articuloDefinido} {_entidadLower}.",
                "Error",
                MessageBoxButtons.OK,
                MessageBoxIcon.Error);
            return;
        }

        MessageBox.Show(
            $"{_nombreEntidad} actualizad{_terminacionGenero} correctamente.",
            "Éxito",
            MessageBoxButtons.OK,
            MessageBoxIcon.Information);
        await _recargarAsync();
    }

    public async Task EliminarAsync()
    {
        var idSeleccionado = _obtenerIdSeleccionado();
        if (idSeleccionado is null)
        {
            MessageBox.Show(
                $"Seleccione {_articuloIndefinido} {_entidadLower} de la tabla para eliminar.",
                "Validación",
                MessageBoxButtons.OK,
                MessageBoxIcon.Warning);
            return;
        }

        if (!FormHelper.ConfirmarEliminacion(_owner, $"{_articuloDefinido} {_entidadLower}", _obtenerNombreParaEliminar()))
            return;

        SetBotones(false);
        var res = await ApiClient.DeleteAsync($"{_endpoint}/{idSeleccionado.Value}");
        SetBotones(true);

        if (!res.Exito)
        {
            MessageBox.Show(
                res.MensajeError ?? $"No se pudo eliminar {_articuloDefinido} {_entidadLower}.",
                "Error",
                MessageBoxButtons.OK,
                MessageBoxIcon.Error);
            return;
        }

        MessageBox.Show(
            $"{_nombreEntidad} eliminad{_terminacionGenero} correctamente.",
            "Éxito",
            MessageBoxButtons.OK,
            MessageBoxIcon.Information);
        await _recargarAsync();
    }

    private void SetBotones(bool enabled)
    {
        foreach (var boton in _botones)
            boton.Enabled = enabled;
    }
}
