#nullable enable
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Text;
using System.Windows.Forms;
using ChatCommon.Models;

namespace ChatClient.UI;

/// <summary>
/// Mesajları sağ/sol balonlar, gönderici baş harf avatarları, özel mesaj vurgusu
/// ve merkezi sistem rozetleri şeklinde çizen kaydırılabilir özel kontrol.
/// </summary>
public class ChatBubblePanel : Panel
{
    private readonly List<ChatMessage> _messages = new();
    private string _currentUser = string.Empty;

    public IReadOnlyList<ChatMessage> Messages => _messages.AsReadOnly();

    public ChatBubblePanel()
    {
        AutoScroll = true;
        BackColor = StudioTheme.CardSurface;
        SetStyle(ControlStyles.AllPaintingInWmPaint | ControlStyles.UserPaint | ControlStyles.OptimizedDoubleBuffer | ControlStyles.ResizeRedraw, true);
    }

    public void SetCurrentUser(string username)
    {
        _currentUser = username;
        Invalidate();
    }

    public void AddMessage(ChatMessage msg)
    {
        _messages.Add(msg);
        RecalculateScroll();
        Invalidate();
        if (VerticalScroll.Visible)
        {
            AutoScrollPosition = new Point(0, Math.Max(0, AutoScrollMinSize.Height - ClientSize.Height));
        }
    }

    public void ClearMessages()
    {
        _messages.Clear();
        AutoScrollMinSize = Size.Empty;
        Invalidate();
    }

    protected override void OnResize(EventArgs eventargs)
    {
        base.OnResize(eventargs);
        RecalculateScroll();
    }

    private void RecalculateScroll()
    {
        using Graphics g = CreateGraphics();
        int totalH = 14;
        int usableW = Math.Max(260, ClientSize.Width - SystemInformation.VerticalScrollBarWidth - 20);
        foreach (ChatMessage msg in _messages)
        {
            totalH += MeasureMessageHeight(g, msg, usableW) + 10;
        }

        AutoScrollMinSize = new Size(0, totalH + 10);
    }

    protected override void OnPaint(PaintEventArgs e)
    {
        Graphics g = e.Graphics;
        g.SmoothingMode = SmoothingMode.AntiAlias;
        g.TextRenderingHint = TextRenderingHint.ClearTypeGridFit;
        g.Clear(StudioTheme.CardSurface);

        if (_messages.Count == 0)
        {
            using Font emptyTitle = new("Segoe UI", 11F, FontStyle.Bold);
            using Font emptySub = new("Segoe UI", 9F);
            using StringFormat fmt = new() { Alignment = StringAlignment.Center, LineAlignment = StringAlignment.Center };
            int mid = Height / 2;
            g.DrawString("Henüz mesaj yok", emptyTitle, new SolidBrush(StudioTheme.TextSecondary), new RectangleF(20, mid - 26, Width - 40, 26), fmt);
            g.DrawString("Sunucuya bağlanıp ilk mesajınızı gönderin", emptySub, new SolidBrush(StudioTheme.TextMuted), new RectangleF(20, mid, Width - 40, 22), fmt);
            return;
        }

        int scrollY = AutoScrollPosition.Y;
        int y = 14 + scrollY;
        int usableW = Math.Max(260, ClientSize.Width - (VerticalScroll.Visible ? SystemInformation.VerticalScrollBarWidth : 0) - 24);

        foreach (ChatMessage msg in _messages)
        {
            int h = MeasureMessageHeight(g, msg, usableW);
            if (y + h >= -20 && y <= Height + 20)
            {
                DrawBubble(g, msg, y, usableW);
            }
            y += h + 10;
        }
    }

    private int MeasureMessageHeight(Graphics g, ChatMessage msg, int usableW)
    {
        if (msg.Type is MessageType.System or MessageType.Join or MessageType.Leave)
        {
            return 30;
        }

        int maxBubbleW = (int)(usableW * 0.66f);
        using Font bodyFont = new("Segoe UI", 9.5F);
        Size textSize = TextRenderer.MeasureText(g, msg.Content, bodyFont, new Size(maxBubbleW - 28, int.MaxValue), TextFormatFlags.WordBreak);
        return Math.Max(54, textSize.Height + 36);
    }

    private void DrawBubble(Graphics g, ChatMessage msg, int y, int usableW)
    {
        if (msg.Type is MessageType.System or MessageType.Join or MessageType.Leave)
        {
            string sysText = $"[{msg.Timestamp:HH:mm}]  {msg.Content}";
            using Font sysFont = new("Segoe UI", 8.5F, FontStyle.Bold);
            Size sz = TextRenderer.MeasureText(g, sysText, sysFont);
            int pillW = Math.Min(usableW - 20, sz.Width + 24);
            RectangleF pillRect = new((usableW - pillW) / 2f + 12, y + 2, pillW, 24);
            using GraphicsPath pillPath = StudioTheme.CreateRoundedRect(pillRect, 12f);
            using SolidBrush pillBg = new(StudioTheme.InputSurface);
            using Pen pillBorder = new(StudioTheme.CardBorder, 1f);
            g.FillPath(pillBg, pillPath);
            g.DrawPath(pillBorder, pillPath);
            TextRenderer.DrawText(g, sysText, sysFont, Rectangle.Round(pillRect), StudioTheme.TextSecondary,
                TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter | TextFormatFlags.EndEllipsis);
            return;
        }

        bool isSelf = string.Equals(msg.Sender, _currentUser, StringComparison.OrdinalIgnoreCase);
        bool isPrivate = msg.Type == MessageType.Private;

        int maxBubbleW = (int)(usableW * 0.66f);
        using Font headerFont = new("Segoe UI", 8F, FontStyle.Bold);
        using Font bodyFont = new("Segoe UI", 9.5F);

        string headerText = isPrivate
            ? $"Özel • {msg.Sender} -> {msg.Recipient}  ({msg.Timestamp:HH:mm:ss})"
            : $"{msg.Sender}  •  {msg.Timestamp:HH:mm:ss}";

        Size bodySz = TextRenderer.MeasureText(g, msg.Content, bodyFont, new Size(maxBubbleW - 28, int.MaxValue), TextFormatFlags.WordBreak);
        Size headSz = TextRenderer.MeasureText(g, headerText, headerFont);
        int bubbleW = Math.Clamp(Math.Max(bodySz.Width, headSz.Width) + 28, 150, maxBubbleW);
        int bubbleH = Math.Max(50, bodySz.Height + 34);

        Color fill = isPrivate
            ? StudioTheme.VioletSoft
            : isSelf ? StudioTheme.RoyalBlue : StudioTheme.AppCanvas;
        Color headColor = isPrivate
            ? StudioTheme.Violet
            : isSelf ? Color.FromArgb(219, 234, 254) : StudioTheme.TextSecondary;
        Color bodyColor = isPrivate
            ? StudioTheme.TextPrimary
            : isSelf ? Color.White : StudioTheme.TextPrimary;

        int bubbleX;
        if (isSelf)
        {
            bubbleX = usableW - bubbleW + 8;
        }
        else
        {
            // Left avatar circle
            RectangleF avRect = new(12, y + 4, 30, 30);
            using SolidBrush avBrush = new(isPrivate ? StudioTheme.Violet : StudioTheme.RoyalBlue);
            g.FillEllipse(avBrush, avRect);
            string initial = string.IsNullOrWhiteSpace(msg.Sender) ? "?" : msg.Sender[..1].ToUpperInvariant();
            TextRenderer.DrawText(g, initial, new Font("Segoe UI", 9.5F, FontStyle.Bold), Rectangle.Round(avRect), Color.White,
                TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter);
            bubbleX = 50;
        }

        RectangleF bRect = new(bubbleX, y, bubbleW, bubbleH);
        using GraphicsPath bPath = StudioTheme.CreateRoundedRect(bRect, 12f);
        using SolidBrush bBrush = new(fill);
        g.FillPath(bBrush, bPath);

        if (isPrivate)
        {
            using Pen pPen = new(Color.FromArgb(196, 181, 253), 1f);
            g.DrawPath(pPen, bPath);
        }

        TextRenderer.DrawText(g, headerText, headerFont, new Rectangle(bubbleX + 12, y + 7, bubbleW - 24, 16), headColor,
            TextFormatFlags.Left | TextFormatFlags.VerticalCenter | TextFormatFlags.EndEllipsis);
        TextRenderer.DrawText(g, msg.Content, bodyFont, new Rectangle(bubbleX + 12, y + 25, bubbleW - 24, bubbleH - 30), bodyColor,
            TextFormatFlags.Left | TextFormatFlags.WordBreak);
    }
}
