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
        BackColor = MessengerTheme.StageBg;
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
        int totalH = 16;
        int usableW = Math.Max(260, ClientSize.Width - SystemInformation.VerticalScrollBarWidth - 24);
        foreach (ChatMessage msg in _messages)
        {
            totalH += MeasureMessageHeight(g, msg, usableW) + 10;
        }

        AutoScrollMinSize = new Size(0, totalH + 12);
    }

    protected override void OnPaint(PaintEventArgs e)
    {
        Graphics g = e.Graphics;
        g.SmoothingMode = SmoothingMode.AntiAlias;
        g.TextRenderingHint = TextRenderingHint.ClearTypeGridFit;
        g.Clear(MessengerTheme.StageBg);

        if (_messages.Count == 0)
        {
            using Font emptyTitle = new("Segoe UI", 11.5F, FontStyle.Bold);
            using Font emptySub = new("Segoe UI", 9.2F);
            using StringFormat fmt = new() { Alignment = StringAlignment.Center, LineAlignment = StringAlignment.Center };
            int mid = Height / 2;
            using SolidBrush tBrush = new(MessengerTheme.TextDark);
            using SolidBrush sBrush = new(MessengerTheme.TextMutedLight);
            g.DrawString("Konuşma Alanı Hazır", emptyTitle, tBrush, new RectangleF(20, mid - 26, Width - 40, 26), fmt);
            g.DrawString("Sol panelden sunucuya bağlanıp ilk mesajınızı gönderin", emptySub, sBrush, new RectangleF(20, mid, Width - 40, 22), fmt);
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
            using GraphicsPath pillPath = MessengerTheme.CreateRoundedRect(pillRect, 12f);
            using SolidBrush pillBg = new(Color.White);
            using Pen pillBorder = new(MessengerTheme.StageBorder, 1f);
            g.FillPath(pillBg, pillPath);
            g.DrawPath(pillBorder, pillPath);
            TextRenderer.DrawText(g, sysText, sysFont, Rectangle.Round(pillRect), MessengerTheme.TextMutedLight,
                TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter | TextFormatFlags.EndEllipsis | TextFormatFlags.NoPrefix);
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
        int bubbleW = Math.Clamp(Math.Max(bodySz.Width, headSz.Width) + 28, 156, maxBubbleW);
        int bubbleH = Math.Max(52, bodySz.Height + 34);

        Color fill = isPrivate
            ? MessengerTheme.VioletSoft
            : isSelf ? MessengerTheme.Indigo : MessengerTheme.CardSurface;
        Color headColor = isPrivate
            ? MessengerTheme.Violet
            : isSelf ? Color.FromArgb(224, 231, 255) : MessengerTheme.TextMutedLight;
        Color bodyColor = isPrivate
            ? MessengerTheme.TextDark
            : isSelf ? Color.White : MessengerTheme.TextDark;

        int bubbleX;
        if (isSelf)
        {
            bubbleX = usableW - bubbleW + 8;
        }
        else
        {
            RectangleF avRect = new(14, y + 4, 30, 30);
            using SolidBrush avBrush = new(isPrivate ? MessengerTheme.Violet : MessengerTheme.Indigo);
            g.FillEllipse(avBrush, avRect);
            string initial = string.IsNullOrWhiteSpace(msg.Sender) ? "?" : msg.Sender[..1].ToUpperInvariant();
            using Font avFont = new("Segoe UI", 9.5F, FontStyle.Bold);
            TextRenderer.DrawText(g, initial, avFont, Rectangle.Round(avRect), Color.White,
                TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter | TextFormatFlags.NoPrefix);
            bubbleX = 52;
        }

        RectangleF bRect = new(bubbleX, y, bubbleW, bubbleH);
        using GraphicsPath bPath = MessengerTheme.CreateRoundedRect(bRect, 12f);
        using SolidBrush bBrush = new(fill);
        g.FillPath(bBrush, bPath);

        if (isPrivate || !isSelf)
        {
            using Pen pPen = new(isPrivate ? Color.FromArgb(196, 181, 253) : MessengerTheme.StageBorder, 1f);
            g.DrawPath(pPen, bPath);
        }

        TextRenderer.DrawText(g, headerText, headerFont, new Rectangle(bubbleX + 12, y + 7, bubbleW - 24, 16), headColor,
            TextFormatFlags.Left | TextFormatFlags.VerticalCenter | TextFormatFlags.EndEllipsis | TextFormatFlags.NoPrefix);
        TextRenderer.DrawText(g, msg.Content, bodyFont, new Rectangle(bubbleX + 12, y + 25, bubbleW - 24, bubbleH - 30), bodyColor,
            TextFormatFlags.Left | TextFormatFlags.WordBreak | TextFormatFlags.NoPrefix);
    }
}
