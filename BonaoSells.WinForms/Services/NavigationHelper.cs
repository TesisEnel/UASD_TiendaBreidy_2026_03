namespace BonaoSells.WinForms.Services;

public static class NavigationHelper
{
    public static Button AgregarBotonVolverHome(Form form, Point location, Size size)
    {
        var btn = new Button
        {
            Name = "btnVolverHome",
            Text = "Volver a Home",
            Location = location,
            Size = size,
            UseVisualStyleBackColor = true
        };

        btn.Click += (_, _) => VolverAHome(form);
        form.Controls.Add(btn);
        return btn;
    }

    public static void VolverAHome(Form form)
    {
        if (form.Modal || form.Owner is home)
        {
            form.DialogResult = DialogResult.OK;
            form.Close();
            return;
        }

        form.Hide();
        using var homeForm = new home();
        homeForm.ShowDialog(form);
        form.Close();
    }
}
