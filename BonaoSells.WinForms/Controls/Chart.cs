using System.Drawing.Drawing2D;

namespace BonaoSells.WinForms.Controls;

public record ChartPoint(string Label, decimal Value);

public class Chart : Control
{
    private List<ChartPoint> _points = [];
    private string _title = string.Empty;

    public Chart()
    {
        DoubleBuffered = true;
        BackColor = Color.White;
        ResizeRedraw = true;
    }

    public void SetData(string title, IEnumerable<ChartPoint> points)
    {
        _title = title;
        _points = points.Take(10).ToList();
        Invalidate();
    }

    protected override void OnPaint(PaintEventArgs e)
    {
        base.OnPaint(e);
        var g = e.Graphics;
        g.SmoothingMode = SmoothingMode.AntiAlias;

        using var borderPen = new Pen(Color.LightGray);
        g.DrawRectangle(borderPen, 0, 0, Width - 1, Height - 1);

        using var titleFont = new Font(Font.FontFamily, 10f, FontStyle.Bold);
        using var labelFont = new Font(Font.FontFamily, 8f);
        using var textBrush = new SolidBrush(Color.FromArgb(40, 40, 40));

        if (!string.IsNullOrWhiteSpace(_title))
            g.DrawString(_title, titleFont, textBrush, 12, 8);

        if (_points.Count == 0)
        {
            using var emptyBrush = new SolidBrush(Color.Gray);
            g.DrawString("Sin datos para graficar.", labelFont, emptyBrush, 12, 36);
            return;
        }

        const int marginLeft = 50;
        const int marginRight = 20;
        const int marginTop = 36;
        const int marginBottom = 42;

        var plotWidth = Math.Max(40, Width - marginLeft - marginRight);
        var plotHeight = Math.Max(40, Height - marginTop - marginBottom);

        var maxVal = _points.Max(p => p.Value);
        if (maxVal <= 0) maxVal = 1;

        using var axisPen = new Pen(Color.Gray);
        g.DrawLine(axisPen, marginLeft, marginTop, marginLeft, marginTop + plotHeight);
        g.DrawLine(axisPen, marginLeft, marginTop + plotHeight, marginLeft + plotWidth, marginTop + plotHeight);

        var slotWidth = (float)plotWidth / _points.Count;
        var barWidth = Math.Max(14f, Math.Min(56f, slotWidth * 0.6f));
        using var barBrush = new SolidBrush(Color.SteelBlue);

        for (var i = 0; i < _points.Count; i++)
        {
            var pt = _points[i];
            var ratio = (float)(pt.Value / maxVal);
            var barHeight = Math.Max(2f, ratio * (plotHeight - 12));
            var x = marginLeft + i * slotWidth + (slotWidth - barWidth) / 2f;
            var y = marginTop + plotHeight - barHeight;

            g.FillRectangle(barBrush, x, y, barWidth, barHeight);

            var valText = pt.Value.ToString("N0");
            var valSize = g.MeasureString(valText, labelFont);
            g.DrawString(valText, labelFont, textBrush, x + (barWidth - valSize.Width) / 2f, y - valSize.Height - 2);

            var lbl = pt.Label.Length > 12 ? pt.Label[..12] + "…" : pt.Label;
            var lblRect = new RectangleF(marginLeft + i * slotWidth, marginTop + plotHeight + 4, slotWidth, 32);
            var sf = new StringFormat { Alignment = StringAlignment.Center };
            g.DrawString(lbl, labelFont, textBrush, lblRect, sf);
        }
    }
}
