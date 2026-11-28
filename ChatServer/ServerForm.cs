using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Text;
using System.IO;
using System.Text;
using System.Windows.Forms;
using ChatServer.Models;
using ChatServer.Services;
using ChatServer.UI;

namespace ChatServer;

public partial class ServerForm : Form
{
    private readonly TcpChatServer _server;
    private int _logCount;

    public ServerForm()
    {
        InitializeComponent();
        _server = new TcpChatServer();
        _server.LogReceived += Server_LogReceived;
        _server.ClientsChanged += Server_ClientsChanged;
        _server.ServerStateChanged += Server_ServerStateChanged;
    }

    private void ServerForm_Load(object? sender, EventArgs e)
    {
        UpdateServerState(false);
        Shown += (_, _) =>
        {
            int avail = splitAna.ClientSize.Width;
            if (avail > 600)
            {
                splitAna.Panel1MinSize = 260;
                splitAna.Panel2MinSize = 300;
                splitAna.FixedPanel = FixedPanel.Panel1;
                splitAna.SplitterDistance = Math.Clamp(310, 260, avail - 300);
            }
        };
    }

    private void BtnBaslat_Click(object? sender, EventArgs e)
    {
        try
        {
            int port = (int)numPort.Value;
            _server.Start(port);
            tilePort.UpdateMetric("Dinlenen Port", port.ToString());
            footerBar.SetStatus($"Sunucu {port} portunda dinleniyor.", "TCP/IP Aktif", StudioTheme.Emerald);
        }
        catch (Exception ex)
        {
            MessageBox.Show($"Sunucu başlatılamadı:\n{ex.Message}", "Sunucu Hatası", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }

    private void BtnDurdur_Click(object? sender, EventArgs e)
    {
        _server.Stop();
        footerBar.SetStatus("Sunucu durduruldu.", "Kapalı", StudioTheme.Rose);
    }

    private async void BtnDuyuru_Click(object? sender, EventArgs e)
    {
        await SendAnnouncementAsync();
    }

    private async void TxtDuyuru_KeyDown(object? sender, KeyEventArgs e)
    {
        if (e.KeyCode == Keys.Enter)
        {
            e.SuppressKeyPress = true;
            await SendAnnouncementAsync();
        }
    }

    private async System.Threading.Tasks.Task SendAnnouncementAsync()
    {
        string text = txtDuyuru.Text.Trim();
        if (string.IsNullOrWhiteSpace(text)) return;

        await _server.BroadcastSystemAnnouncementAsync(text);
        txtDuyuru.Text = string.Empty;
        txtDuyuru.Inner.Focus();
    }

    private void BtnKaydetLog_Click(object? sender, EventArgs e)
    {
        if (string.IsNullOrWhiteSpace(rtbLog.Text))
        {
            MessageBox.Show("Kaydedilecek sunucu kaydı bulunmuyor.", "Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Information);
            return;
        }

        using SaveFileDialog dialog = new()
        {
            Title = "Sunucu Geçmişini Kaydet",
            Filter = "Metin Dosyası (*.txt)|*.txt|Tüm Dosyalar (*.*)|*.*",
            FileName = $"chat_server_log_{DateTime.Now:yyyyMMdd_HHmmss}.txt"
        };

        if (dialog.ShowDialog() != DialogResult.OK) return;

        try
        {
            File.WriteAllText(dialog.FileName, rtbLog.Text, Encoding.UTF8);
            MessageBox.Show("Sunucu geçmişi kaydedildi.", "Başarılı", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }
        catch (Exception ex)
        {
            MessageBox.Show($"Kayıt hatası:\n{ex.Message}", "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }

    private void Server_LogReceived(string text)
    {
        if (IsDisposed) return;
        if (InvokeRequired) BeginInvoke(() => AppendLog(text));
        else AppendLog(text);
    }

    private void AppendLog(string text)
    {
        rtbLog.AppendText($"{text}{Environment.NewLine}");
        rtbLog.ScrollToCaret();
        _logCount++;
        tileMesaj.UpdateMetric("Kayıtlı Olay", _logCount.ToString());
    }

    private void Server_ClientsChanged(IReadOnlyList<ConnectedClientInfo> clients)
    {
        if (IsDisposed) return;
        if (InvokeRequired) BeginInvoke(() => UpdateClientsList(clients));
        else UpdateClientsList(clients);
    }

    private void UpdateClientsList(IReadOnlyList<ConnectedClientInfo> clients)
    {
        lstIstemciler.BeginUpdate();
        try
        {
            lstIstemciler.Items.Clear();
            foreach (ConnectedClientInfo client in clients)
            {
                lstIstemciler.Items.Add(client);
            }
            lblIstemciler.Text = $"Bağlı İstemciler ({clients.Count})";
            tileIstemci.UpdateMetric("Bağlı İstemci", clients.Count.ToString());
        }
        finally
        {
            lstIstemciler.EndUpdate();
        }
    }

    private void Server_ServerStateChanged(bool running)
    {
        if (IsDisposed) return;
        if (InvokeRequired) BeginInvoke(() => UpdateServerState(running));
        else UpdateServerState(running);
    }

    private void UpdateServerState(bool running)
    {
        btnBaslat.Enabled = !running;
        numPort.Enabled = !running;
        btnDurdur.Enabled = running;
        txtDuyuru.Enabled = running;
        btnDuyuru.Enabled = running;

        if (running)
        {
            headerBar.SetBadge($"Sunucu Aktif (:{_server.Port})", StudioTheme.EmeraldSoft, StudioTheme.EmeraldHover, StudioTheme.Emerald);
        }
        else
        {
            headerBar.SetBadge("Sunucu Kapalı", StudioTheme.RoseSoft, StudioTheme.RoseHover, StudioTheme.Rose);
        }
    }

    private void LstIstemciler_DrawItem(object? sender, DrawItemEventArgs e)
    {
        if (e.Index < 0 || e.Index >= lstIstemciler.Items.Count) return;
        if (lstIstemciler.Items[e.Index] is not ConnectedClientInfo client) return;

        Graphics g = e.Graphics;
        g.SmoothingMode = SmoothingMode.AntiAlias;
        g.TextRenderingHint = TextRenderingHint.ClearTypeGridFit;

        using SolidBrush bg = new(StudioTheme.CardSurface);
        g.FillRectangle(bg, e.Bounds);

        Rectangle card = new(e.Bounds.X + 2, e.Bounds.Y + 3, e.Bounds.Width - 6, e.Bounds.Height - 6);
        using GraphicsPath path = StudioTheme.CreateRoundedRect(card, 10f);
        using SolidBrush cardBg = new(StudioTheme.InputSurface);
        using Pen cardBorder = new(StudioTheme.CardBorder, 1f);
        g.FillPath(cardBg, path);
        g.DrawPath(cardBorder, path);

        RectangleF av = new(card.X + 10, card.Y + 8, 24, 24);
        using SolidBrush avBrush = new(StudioTheme.Emerald);
        g.FillEllipse(avBrush, av);
        string initial = string.IsNullOrWhiteSpace(client.Username) ? "?" : client.Username[..1].ToUpperInvariant();
        TextRenderer.DrawText(g, initial, new Font("Segoe UI", 8.5F, FontStyle.Bold), Rectangle.Round(av), Color.White,
            TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter);

        TextRenderer.DrawText(g, client.Username, new Font("Segoe UI", 9.5F, FontStyle.Bold),
            new Rectangle(card.X + 42, card.Y + 4, card.Width - 52, 18), StudioTheme.TextPrimary,
            TextFormatFlags.Left | TextFormatFlags.VerticalCenter | TextFormatFlags.EndEllipsis);

        TextRenderer.DrawText(g, $"{client.EndPoint} • {client.ConnectedAt:HH:mm:ss}", new Font("Segoe UI", 8F),
            new Rectangle(card.X + 42, card.Y + 21, card.Width - 52, 15), StudioTheme.TextMuted,
            TextFormatFlags.Left | TextFormatFlags.VerticalCenter | TextFormatFlags.EndEllipsis);
    }

    private void ServerForm_FormClosing(object? sender, FormClosingEventArgs e)
    {
        _server.Dispose();
    }
}
