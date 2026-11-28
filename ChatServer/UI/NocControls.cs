#nullable enable
using System;
using System.Diagnostics.CodeAnalysis;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Text;
using System.Windows.Forms;

namespace ChatServer.UI;

/// <summary>
/// Dark NOC TCP Server yönetim paneli tema renkleri ve GDI+ kontrolleri.
/// </summary>
public static class NocTheme
{
    public static readonly Color ConsoleBg = Color.FromArgb(9, 13, 22);       // #090D16
    public static readonly Color RailBg = Color.FromArgb(15, 23, 42);         // #0F172A
    public static readonly Color CardBg = Color.FromArgb(24, 34, 58);         // #18223A
    public static readonly Color CardBorder = Color.FromArgb(44, 58, 92);     // #2C3A5C
    public static readonly Color InputBg = Color.FromArgb(13, 19, 34);        // #0D1322

    public static readonly Color Cyan = Color.FromArgb(56, 189, 248);         // #38BDF8
    public static readonly Color Emerald = Color.FromArgb(16, 185, 129);      // #10B981
    public static readonly Color EmeraldSoft = Color.FromArgb(16, 68, 52);
    public static readonly Color Rose = Color.FromArgb(244, 63, 94);          // #F43F5E
    public static readonly Color RoseSoft = Color.FromArgb(84, 24, 42);
    public static readonly Color Violet = Color.FromArgb(139, 92, 246);

    public static readonly Color TextBright = Color.FromArgb(241, 245, 249);
    public static readonly Color TextDim = Color.FromArgb(148, 163, 184);

    public static GraphicsPath CreateRoundedRect(RectangleF rect, float radius)
    {
        float d = Math.Min(radius * 2f, Math.Min(rect.Width, rect.Height));
        GraphicsPath path = new();
        if (d <= 0.5f)
        {
            path.AddRectangle(rect);
            return path;
        }
        path.AddArc(rect.X, rect.Y, d, d, 180, 90);
        path.AddArc(rect.Right - d, rect.Y, d, d, 270, 90);
        path.AddArc(rect.Right - d, rect.Bottom - d, d, d, 0, 90);
        path.AddArc(rect.X, rect.Bottom - d, d, d, 90, 90);
        path.CloseFigure();
        return path;
    }
}

public enum NocVariant
{
    Emerald,
    Rose,
    Cyan,
    Ghost
}

public enum NocGlyph
{
    None,
    Play,
    Stop,
    Export,
    Send
}

public class NocButton : Control
{
    private bool _hovered;
    private bool _pressed;

    public NocVariant Variant { get; set; } = NocVariant.Cyan;
    public NocGlyph Glyph { get; set; } = NocGlyph.None;

    public NocButton()
    {
        SetStyle(ControlStyles.UserPaint | ControlStyles.AllPaintingInWmPaint | ControlStyles.OptimizedDoubleBuffer | ControlStyles.ResizeRedraw, true);
        Size = new Size(124, 36);
        Font = new Font("Segoe UI", 9F, FontStyle.Bold);
        Cursor = Cursors.Hand;
    }

    protected override void OnMouseEnter(EventArgs e) { _hovered = true; Invalidate(); base.OnMouseEnter(e); }
    protected override void OnMouseLeave(EventArgs e) { _hovered = false; _pressed = false; Invalidate(); base.OnMouseLeave(e); }
    protected override void OnMouseDown(MouseEventArgs e) { if (e.Button == MouseButtons.Left) { _pressed = true; Invalidate(); } base.OnMouseDown(e); }
    protected override void OnMouseUp(MouseEventArgs e) { _pressed = false; Invalidate(); base.OnMouseUp(e); }
    protected override void OnEnabledChanged(EventArgs e) { Invalidate(); base.OnEnabledChanged(e); }
    protected override void OnTextChanged(EventArgs e) { Invalidate(); base.OnTextChanged(e); }

    protected override void OnPaint(PaintEventArgs e)
    {
        Graphics g = e.Graphics;
        g.SmoothingMode = SmoothingMode.AntiAlias;
        g.TextRenderingHint = TextRenderingHint.ClearTypeGridFit;
        g.Clear(Parent?.BackColor ?? NocTheme.RailBg);

        var (bg, hoverBg, border, fg) = Variant switch
        {
            NocVariant.Emerald => (NocTheme.Emerald, Color.FromArgb(52, 211, 153), NocTheme.Emerald, Color.FromArgb(9, 14, 24)),
            NocVariant.Rose => (NocTheme.RoseSoft, Color.FromArgb(118, 30, 52), NocTheme.Rose, Color.FromArgb(254, 205, 211)),
            NocVariant.Ghost => (NocTheme.CardBg, Color.FromArgb(35, 48, 80), NocTheme.CardBorder, NocTheme.TextBright),
            _ => (NocTheme.Cyan, Color.FromArgb(103, 210, 255), NocTheme.Cyan, Color.FromArgb(9, 14, 24))
        };

        Color actualBg = !Enabled ? Color.FromArgb(20, 28, 44) : _pressed ? bg : _hovered ? hoverBg : bg;
        Color actualBorder = !Enabled ? NocTheme.CardBorder : border;
        Color actualFg = !Enabled ? Color.FromArgb(90, 102, 128) : fg;

        RectangleF rect = new(1f, 1f, Width - 3f, Height - 3f);
        using GraphicsPath path = NocTheme.CreateRoundedRect(rect, 8f);
        using SolidBrush fill = new(actualBg);
        using Pen pen = new(actualBorder, 1.1f);
        g.FillPath(fill, path);
        g.DrawPath(pen, path);

        if (Glyph != NocGlyph.None)
        {
            DrawGlyph(g, Glyph, new Rectangle(11, (Height - 14) / 2, 14, 14), actualFg);
            TextRenderer.DrawText(g, Text, Font, new Rectangle(29, 0, Width - 35, Height), actualFg,
                TextFormatFlags.Left | TextFormatFlags.VerticalCenter | TextFormatFlags.EndEllipsis | TextFormatFlags.NoPrefix);
        }
        else
        {
            TextRenderer.DrawText(g, Text, Font, ClientRectangle, actualFg,
                TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter | TextFormatFlags.EndEllipsis | TextFormatFlags.NoPrefix);
        }
    }

    private static void DrawGlyph(Graphics g, NocGlyph glyph, Rectangle r, Color col)
    {
        using Pen p = new(col, 1.7f) { StartCap = LineCap.Round, EndCap = LineCap.Round, LineJoin = LineJoin.Round };
        using SolidBrush b = new(col);
        int x = r.X, y = r.Y, w = r.Width, h = r.Height;
        switch (glyph)
        {
            case NocGlyph.Play:
                g.FillPolygon(b, new[] { new PointF(x + 3, y + 2), new PointF(x + w - 2, y + h / 2f), new PointF(x + 3, y + h - 2) });
                break;
            case NocGlyph.Stop:
                g.FillRectangle(b, x + 2.5f, y + 2.5f, w - 5, h - 5);
                break;
            case NocGlyph.Export:
                g.DrawLine(p, x + w / 2f, y + 9, x + w / 2f, y + 2);
                g.DrawLines(p, new[] { new PointF(x + 3.5f, y + 5.5f), new PointF(x + w / 2f, y + 2), new PointF(x + w - 3.5f, y + 5.5f) });
                g.DrawLines(p, new[] { new PointF(x + 2, y + 8), new PointF(x + 2, y + h - 2), new PointF(x + w - 2, y + h - 2), new PointF(x + w - 2, y + 8) });
                break;
            case NocGlyph.Send:
                g.FillPolygon(b, new[] { new PointF(x + 1, y + 2), new PointF(x + w - 1, y + h / 2f), new PointF(x + 1, y + h - 2), new PointF(x + 4, y + h / 2f) });
                break;
        }
    }
}

public class NocKpiTile : Control
{
    public string Caption { get; set; } = "Metrik";
    public string ValueText { get; set; } = "0";
    public Color AccentColor { get; set; } = NocTheme.Cyan;

    public NocKpiTile()
    {
        SetStyle(ControlStyles.UserPaint | ControlStyles.AllPaintingInWmPaint | ControlStyles.OptimizedDoubleBuffer | ControlStyles.ResizeRedraw, true);
        Size = new Size(268, 52);
    }

    public void UpdateMetric(string caption, string value)
    {
        Caption = caption;
        ValueText = value;
        Invalidate();
    }

    protected override void OnPaint(PaintEventArgs e)
    {
        Graphics g = e.Graphics;
        g.SmoothingMode = SmoothingMode.AntiAlias;
        g.TextRenderingHint = TextRenderingHint.ClearTypeGridFit;
        g.Clear(Parent?.BackColor ?? NocTheme.RailBg);

        RectangleF rect = new(1f, 1f, Width - 3f, Height - 3f);
        using GraphicsPath path = NocTheme.CreateRoundedRect(rect, 9f);
        using SolidBrush bg = new(NocTheme.CardBg);
        using Pen border = new(NocTheme.CardBorder, 1f);
        g.FillPath(bg, path);
        g.DrawPath(border, path);

        using GraphicsPath bar = NocTheme.CreateRoundedRect(new RectangleF(8f, 10f, 3.5f, Height - 20f), 2f);
        using SolidBrush accent = new(AccentColor);
        g.FillPath(accent, bar);

        using Font capFont = new("Segoe UI", 8F, FontStyle.Bold);
        using Font valFont = new("Consolas", 13.5F, FontStyle.Bold);

        TextRenderer.DrawText(g, Caption.ToUpper(System.Globalization.CultureInfo.GetCultureInfo("tr-TR")), capFont, new Rectangle(18, 6, Width - 26, 16), NocTheme.TextDim,
            TextFormatFlags.Left | TextFormatFlags.VerticalCenter | TextFormatFlags.EndEllipsis | TextFormatFlags.NoPrefix);
        TextRenderer.DrawText(g, ValueText, valFont, new Rectangle(18, 24, Width - 26, 22), NocTheme.TextBright,
            TextFormatFlags.Left | TextFormatFlags.VerticalCenter | TextFormatFlags.EndEllipsis | TextFormatFlags.NoPrefix);
    }
}

public class NocTextInput : Panel
{
    private readonly TextBox _inner = new();
    private bool _focused;

    public TextBox Inner => _inner;
    public string PlaceholderText
    {
        get => _inner.PlaceholderText;
        set => _inner.PlaceholderText = value;
    }

    [AllowNull]
    public override string Text
    {
        get => _inner.Text;
        set => _inner.Text = value ?? string.Empty;
    }

    public event KeyEventHandler? InputKeyDown;

    public NocTextInput()
    {
        Size = new Size(340, 36);
        Padding = new Padding(10, 8, 10, 6);
        BackColor = NocTheme.RailBg;
        SetStyle(ControlStyles.UserPaint | ControlStyles.AllPaintingInWmPaint | ControlStyles.OptimizedDoubleBuffer | ControlStyles.ResizeRedraw, true);

        _inner.BorderStyle = BorderStyle.None;
        _inner.Dock = DockStyle.Fill;
        _inner.BackColor = NocTheme.InputBg;
        _inner.ForeColor = NocTheme.TextBright;
        _inner.Font = new Font("Consolas", 9.5F);
        _inner.GotFocus += (_, _) => { _focused = true; Invalidate(); };
        _inner.LostFocus += (_, _) => { _focused = false; Invalidate(); };
        _inner.TextChanged += (_, e) => OnTextChanged(e);
        _inner.KeyDown += (_, e) => InputKeyDown?.Invoke(this, e);
        Controls.Add(_inner);
    }

    protected override void OnPaint(PaintEventArgs e)
    {
        Graphics g = e.Graphics;
        g.SmoothingMode = SmoothingMode.AntiAlias;
        g.Clear(Parent?.BackColor ?? NocTheme.RailBg);

        RectangleF rect = new(0.5f, 0.5f, Width - 2f, Height - 2f);
        using GraphicsPath path = NocTheme.CreateRoundedRect(rect, 8f);
        using SolidBrush bg = new(NocTheme.InputBg);
        using Pen pen = new(_focused ? NocTheme.Cyan : NocTheme.CardBorder, _focused ? 1.5f : 1f);
        g.FillPath(bg, path);
        g.DrawPath(pen, path);
    }
}
