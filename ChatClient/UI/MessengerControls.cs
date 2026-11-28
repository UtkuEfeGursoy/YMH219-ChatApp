#nullable enable
using System;
using System.Diagnostics.CodeAnalysis;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Text;
using System.Windows.Forms;

namespace ChatClient.UI;

/// <summary>
/// Sidebar-First Pulse Messenger renk paleti ve özel GDI+ kontrolleri.
/// </summary>
public static class MessengerTheme
{
    public static readonly Color SidebarBg = Color.FromArgb(22, 27, 46);       // #161B2E Deep Indigo
    public static readonly Color SidebarCard = Color.FromArgb(30, 38, 66);     // #1E2642
    public static readonly Color SidebarBorder = Color.FromArgb(49, 60, 100);  // #313C64
    public static readonly Color SidebarInput = Color.FromArgb(16, 20, 36);    // #101424

    public static readonly Color StageBg = Color.FromArgb(241, 245, 249);      // #F1F5F9
    public static readonly Color CardSurface = Color.FromArgb(255, 255, 255);  // #FFFFFF
    public static readonly Color StageBorder = Color.FromArgb(226, 232, 240);  // #E2E8F0

    public static readonly Color Indigo = Color.FromArgb(79, 70, 229);         // #4F46E5
    public static readonly Color IndigoHover = Color.FromArgb(67, 56, 202);
    public static readonly Color Violet = Color.FromArgb(124, 58, 237);        // #7C3AED
    public static readonly Color VioletSoft = Color.FromArgb(243, 232, 255);

    public static readonly Color Emerald = Color.FromArgb(16, 185, 129);
    public static readonly Color EmeraldSoft = Color.FromArgb(16, 68, 52);
    public static readonly Color Rose = Color.FromArgb(225, 29, 72);
    public static readonly Color RoseSoft = Color.FromArgb(78, 22, 42);

    public static readonly Color TextDark = Color.FromArgb(15, 23, 42);
    public static readonly Color TextMutedLight = Color.FromArgb(100, 116, 139);
    public static readonly Color TextLight = Color.FromArgb(248, 250, 252);
    public static readonly Color TextDimSide = Color.FromArgb(148, 163, 184);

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

public enum MsgBtnVariant
{
    Indigo,
    Emerald,
    Rose,
    DarkGhost
}

public enum MsgBtnGlyph
{
    None,
    Link,
    Unlink,
    Export,
    Send
}

public class MessengerButton : Control
{
    private bool _hovered;
    private bool _pressed;

    public MsgBtnVariant Variant { get; set; } = MsgBtnVariant.Indigo;
    public MsgBtnGlyph Glyph { get; set; } = MsgBtnGlyph.None;

    public MessengerButton()
    {
        SetStyle(ControlStyles.UserPaint | ControlStyles.AllPaintingInWmPaint | ControlStyles.OptimizedDoubleBuffer | ControlStyles.ResizeRedraw, true);
        Size = new Size(120, 36);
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
        g.Clear(Parent?.BackColor ?? MessengerTheme.SidebarBg);

        var (bg, hoverBg, border, fg) = Variant switch
        {
            MsgBtnVariant.Emerald => (MessengerTheme.Emerald, Color.FromArgb(5, 150, 105), MessengerTheme.Emerald, Color.White),
            MsgBtnVariant.Rose => (MessengerTheme.RoseSoft, Color.FromArgb(115, 28, 52), MessengerTheme.Rose, Color.FromArgb(254, 205, 211)),
            MsgBtnVariant.DarkGhost => (MessengerTheme.SidebarCard, Color.FromArgb(42, 52, 88), MessengerTheme.SidebarBorder, MessengerTheme.TextLight),
            _ => (MessengerTheme.Indigo, MessengerTheme.IndigoHover, MessengerTheme.Indigo, Color.White)
        };

        bool parentLight = (Parent?.BackColor.R ?? 0) > 200;
        Color disBg = parentLight ? Color.FromArgb(226, 232, 240) : Color.FromArgb(25, 31, 52);
        Color disFg = parentLight ? Color.FromArgb(148, 163, 184) : Color.FromArgb(90, 102, 138);

        Color actualBg = !Enabled ? disBg : _pressed ? bg : _hovered ? hoverBg : bg;
        Color actualBorder = !Enabled ? disBg : border;
        Color actualFg = !Enabled ? disFg : fg;

        RectangleF rect = new(1f, 1f, Width - 3f, Height - 3f);
        using GraphicsPath path = MessengerTheme.CreateRoundedRect(rect, 9f);
        using SolidBrush fill = new(actualBg);
        using Pen pen = new(actualBorder, 1f);
        g.FillPath(fill, path);
        g.DrawPath(pen, path);

        if (Glyph != MsgBtnGlyph.None)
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

    private static void DrawGlyph(Graphics g, MsgBtnGlyph glyph, Rectangle r, Color col)
    {
        using Pen p = new(col, 1.7f) { StartCap = LineCap.Round, EndCap = LineCap.Round, LineJoin = LineJoin.Round };
        using SolidBrush b = new(col);
        int x = r.X, y = r.Y, w = r.Width, h = r.Height;
        switch (glyph)
        {
            case MsgBtnGlyph.Link:
                g.DrawArc(p, x + 1, y + 4, 7, 6, 90, 180);
                g.DrawArc(p, x + w - 8, y + 4, 7, 6, 270, 180);
                g.DrawLine(p, x + 5, y + h / 2f, x + w - 5, y + h / 2f);
                break;
            case MsgBtnGlyph.Unlink:
                g.DrawLine(p, x + 2, y + 2, x + w - 2, y + h - 2);
                g.DrawLine(p, x + w - 2, y + 2, x + 2, y + h - 2);
                break;
            case MsgBtnGlyph.Export:
                g.DrawLine(p, x + w / 2f, y + 9, x + w / 2f, y + 2);
                g.DrawLines(p, new[] { new PointF(x + 3.5f, y + 5.5f), new PointF(x + w / 2f, y + 2), new PointF(x + w - 3.5f, y + 5.5f) });
                g.DrawLines(p, new[] { new PointF(x + 2, y + 8), new PointF(x + 2, y + h - 2), new PointF(x + w - 2, y + h - 2), new PointF(x + w - 2, y + 8) });
                break;
            case MsgBtnGlyph.Send:
                g.FillPolygon(b, new[] { new PointF(x + 1, y + 2), new PointF(x + w - 1, y + h / 2f), new PointF(x + 1, y + h - 2), new PointF(x + 4, y + h / 2f) });
                break;
        }
    }
}

public class MessengerTextBox : Panel
{
    private readonly TextBox _inner = new();
    private bool _focused;

    public bool DarkMode { get; set; }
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

    public MessengerTextBox(bool darkMode = false)
    {
        DarkMode = darkMode;
        Size = new Size(220, 34);
        Padding = new Padding(10, 7, 10, 5);
        SetStyle(ControlStyles.UserPaint | ControlStyles.AllPaintingInWmPaint | ControlStyles.OptimizedDoubleBuffer | ControlStyles.ResizeRedraw, true);

        _inner.BorderStyle = BorderStyle.None;
        _inner.Dock = DockStyle.Fill;
        _inner.Font = new Font("Segoe UI", 9.5F);
        ApplyTheme();

        _inner.GotFocus += (_, _) => { _focused = true; Invalidate(); };
        _inner.LostFocus += (_, _) => { _focused = false; Invalidate(); };
        _inner.TextChanged += (_, e) => OnTextChanged(e);
        _inner.KeyDown += (_, e) => InputKeyDown?.Invoke(this, e);
        Controls.Add(_inner);
    }

    public void ApplyTheme()
    {
        BackColor = DarkMode ? MessengerTheme.SidebarCard : MessengerTheme.CardSurface;
        _inner.BackColor = DarkMode ? MessengerTheme.SidebarInput : Color.White;
        _inner.ForeColor = DarkMode ? MessengerTheme.TextLight : MessengerTheme.TextDark;
        Invalidate();
    }

    protected override void OnPaint(PaintEventArgs e)
    {
        Graphics g = e.Graphics;
        g.SmoothingMode = SmoothingMode.AntiAlias;
        g.Clear(Parent?.BackColor ?? (DarkMode ? MessengerTheme.SidebarBg : MessengerTheme.CardSurface));

        RectangleF rect = new(0.5f, 0.5f, Width - 2f, Height - 2f);
        using GraphicsPath path = MessengerTheme.CreateRoundedRect(rect, 9f);
        Color fill = DarkMode ? MessengerTheme.SidebarInput : Color.White;
        Color border = _focused
            ? MessengerTheme.Indigo
            : DarkMode ? MessengerTheme.SidebarBorder : MessengerTheme.StageBorder;

        using SolidBrush bg = new(fill);
        using Pen pen = new(border, _focused ? 1.5f : 1f);
        g.FillPath(bg, path);
        g.DrawPath(pen, path);
    }
}
