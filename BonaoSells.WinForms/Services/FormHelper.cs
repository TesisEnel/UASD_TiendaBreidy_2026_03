using System.Net.Mail;

namespace BonaoSells.WinForms.Services;

public static class FormHelper
{
    public static void ConfigurarGridSoloLectura(DataGridView grid)
    {
        grid.ReadOnly = true;
        grid.AllowUserToAddRows = false;
        grid.AllowUserToDeleteRows = false;
        grid.MultiSelect = false;
        grid.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
        grid.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
    }

    public static string? TextoONull(string? texto) =>
        string.IsNullOrWhiteSpace(texto) ? null : texto.Trim();

    public static bool EsEmailValido(string? email)
    {
        if (string.IsNullOrWhiteSpace(email))
            return true;

        try
        {
            var addr = new MailAddress(email.Trim());
            return string.Equals(addr.Address, email.Trim(), StringComparison.OrdinalIgnoreCase);
        }
        catch (FormatException)
        {
            return false;
        }
    }

    public static bool ConfirmarEliminacion(IWin32Window owner, string entidad, string? nombre)
    {
        var etiqueta = string.IsNullOrWhiteSpace(nombre) ? entidad : $"{entidad} '{nombre}'";
        return MessageBox.Show(
            owner,
            $"¿Está seguro de eliminar {etiqueta}?",
            "Confirmar eliminación",
            MessageBoxButtons.YesNo,
            MessageBoxIcon.Warning) == DialogResult.Yes;
    }

    public static void OcultarColumna(DataGridView grid, string nombreColumna)
    {
        if (grid.Columns[nombreColumna] is DataGridViewColumn col)
            col.Visible = false;
    }

    public static T? ObtenerSeleccionado<T>(DataGridView grid) where T : class
    {
        if (grid.SelectedRows.Count > 0 && grid.SelectedRows[0].DataBoundItem is T selected)
            return selected;

        return null;
    }
}
