using BonaoSells.WinForms.Models;

namespace BonaoSells.WinForms.Services;

public static class PromptHelper
{
    public static string? PedirContrasena(IWin32Window owner, string titulo = "Contraseña del usuario")
    {
        using var form = new Form
        {
            Text = titulo,
            Size = new Size(340, 165),
            StartPosition = FormStartPosition.CenterParent,
            FormBorderStyle = FormBorderStyle.FixedDialog,
            MaximizeBox = false,
            MinimizeBox = false
        };

        var lbl = new Label { Text = "Ingrese la contraseña:", Left = 16, Top = 16, AutoSize = true };
        var txt = new TextBox { Left = 16, Top = 40, Width = 290, UseSystemPasswordChar = true };
        var btnOk = new Button { Text = "Aceptar", DialogResult = DialogResult.OK, Left = 144, Top = 82, Width = 78 };
        var btnCancel = new Button { Text = "Cancelar", DialogResult = DialogResult.Cancel, Left = 228, Top = 82, Width = 78 };

        form.Controls.AddRange([lbl, txt, btnOk, btnCancel]);
        form.AcceptButton = btnOk;
        form.CancelButton = btnCancel;

        return form.ShowDialog(owner) == DialogResult.OK && !string.IsNullOrWhiteSpace(txt.Text)
            ? txt.Text
            : null;
    }

    public static (ProductoDto Producto, int Cantidad, decimal PrecioOCosto)? SeleccionarProducto(
        IWin32Window owner,
        List<ProductoDto> productos,
        string filtroInicial,
        bool usarCosto)
    {
        using var form = new Form
        {
            Text = "Seleccionar producto",
            Size = new Size(520, 360),
            StartPosition = FormStartPosition.CenterParent,
            FormBorderStyle = FormBorderStyle.FixedDialog,
            MaximizeBox = false,
            MinimizeBox = false
        };

        var txtFiltro = new TextBox { Left = 14, Top = 14, Width = 474, Text = filtroInicial };
        var lst = new ListBox { Left = 14, Top = 46, Width = 474, Height = 175 };
        var lblCant = new Label { Text = "Cantidad:", Left = 14, Top = 236, AutoSize = true };
        var numCant = new NumericUpDown { Left = 85, Top = 233, Width = 100, Minimum = 1, Maximum = 99999, Value = 1 };
        var lblMonto = new Label { Text = usarCosto ? "Costo:" : "Precio:", Left = 210, Top = 236, AutoSize = true };
        var numMonto = new NumericUpDown { Left = 265, Top = 233, Width = 120, DecimalPlaces = 2, Maximum = 9_999_999m };
        var btnOk = new Button { Text = "Agregar", DialogResult = DialogResult.OK, Left = 316, Top = 276, Width = 82 };
        var btnCancel = new Button { Text = "Cancelar", DialogResult = DialogResult.Cancel, Left = 406, Top = 276, Width = 82 };

        void CargarLista()
        {
            var term = txtFiltro.Text.Trim();
            var filtrados = string.IsNullOrWhiteSpace(term)
                ? productos
                : productos.Where(p =>
                    (!string.IsNullOrEmpty(p.Nombre) && p.Nombre.Contains(term, StringComparison.OrdinalIgnoreCase)) ||
                    (!string.IsNullOrEmpty(p.Sku) && p.Sku.Contains(term, StringComparison.OrdinalIgnoreCase)))
                    .ToList();

            lst.DataSource = null;
            lst.DataSource = filtrados.Select(p => new ProductoItem(p, usarCosto)).ToList();
            if (lst.Items.Count > 0)
                lst.SelectedIndex = 0;
        }

        lst.SelectedIndexChanged += (_, _) =>
        {
            if (lst.SelectedItem is ProductoItem item)
                numMonto.Value = Math.Min(numMonto.Maximum, Math.Max(0, usarCosto ? item.Producto.Costo : item.Producto.Precio));
        };

        txtFiltro.TextChanged += (_, _) => CargarLista();
        lst.DoubleClick += (_, _) => { if (lst.SelectedItem != null) { form.DialogResult = DialogResult.OK; form.Close(); } };

        form.Controls.AddRange([txtFiltro, lst, lblCant, numCant, lblMonto, numMonto, btnOk, btnCancel]);
        form.AcceptButton = btnOk;
        form.CancelButton = btnCancel;
        CargarLista();

        if (form.ShowDialog(owner) == DialogResult.OK && lst.SelectedItem is ProductoItem seleccionado)
            return (seleccionado.Producto, (int)numCant.Value, numMonto.Value);

        return null;
    }

    private sealed class ProductoItem(ProductoDto producto, bool usarCosto)
    {
        public ProductoDto Producto { get; } = producto;

        public override string ToString()
        {
            var monto = usarCosto ? Producto.Costo : Producto.Precio;
            return $"{Producto.Sku} - {Producto.Nombre} | Stock: {Producto.Stock ?? 0} | {monto:C2}";
        }
    }
}
