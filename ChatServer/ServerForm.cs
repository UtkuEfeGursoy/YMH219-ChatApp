#nullable enable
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

        bool autoStart = false;
        string[] args = Environment.GetCommandLineArgs();
        for (int i = 0; i < args.Length; i++)
        {
            if (args[i] == "--port" && i + 1 < args.Length && int.TryParse(args[i + 1], out int p))
            {
                numPort.Value = Math.Clamp(p, (int)numPort.Minimum, (int)numPort.Maximum);
            }
            else if (args[i] == "--start")
            {
                autoStart = true;
            }
        }

        if (autoStart)
        {
            StartServer();
        }
    }

    private void BtnBaslat_Click(object? sender, EventArgs e) => StartServer();

    private void StartServer()
    {
        try
        {
            int port = (int)numPort.Value;
            _server.Start(port);
            tilePort.UpdateMetric("Dinlenen Port", port.ToString());
        }
        catch (Exception ex)
        {
            MessageBox.Show($"Sunucu başlatılamadı:\n{ex.Message}", "Sunucu Hatası", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }

    private void BtnDurdur_Click(object? sender, EventArgs e)
    {
        _server.Stop();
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
            lblIstemciler.Text = $"BAĞLI İSTEMCİLER ({clients.Count})";
            tileIstemci.UpdateMetric("Aktif İstemci", clients.Count.ToString());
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
            lblStateBadge.BackColor = NocTheme.EmeraldSoft;
            lblStateBadge.ForeColor = Color.FromArgb(167, 243, 208);
            lblStateBadge.Text = $"SUNUCU AKTİF (PORT :{_server.Port})";
        }
        else
        {
            lblStateBadge.BackColor = NocTheme.RoseSoft;
            lblStateBadge.ForeColor = Color.FromArgb(254, 205, 211);
            lblStateBadge.Text = "SUNUCU KAPALI";
        }
    }

    private void LstIstemciler_DrawItem(object? sender, DrawItemEventArgs e)
    {
        if (e.Index < 0 || e.Index >= lstIstemciler.Items.Count) return;
        if (lstIstemciler.Items[e.Index] is not ConnectedClientInfo client) return;

        Graphics g = e.Graphics;
        g.SmoothingMode = SmoothingMode.AntiAlias;
        g.TextRenderingHint = TextRenderingHint.ClearTypeGridFit;

        using SolidBrush bg = new(NocTheme.RailBg);
        g.FillRectangle(bg, e.Bounds);

        Rectangle card = new(e.Bounds.X + 2, e.Bounds.Y + 3, e.Bounds.Width - 6, e.Bounds.Height - 6);
        using GraphicsPath path = NocTheme.CreateRoundedRect(card, 8f);
        using SolidBrush cardBg = new(NocTheme.CardBg);
        using Pen cardBorder = new(NocTheme.CardBorder, 1f);
        g.FillPath(cardBg, path);
        g.DrawPath(cardBorder, path);

        RectangleF av = new(card.X + 10, card.Y + 8, 24, 24);
        using SolidBrush avBrush = new(NocTheme.Emerald);
        g.FillEllipse(avBrush, av);
        string initial = string.IsNullOrWhiteSpace(client.Username) ? "?" : client.Username[..1].ToUpperInvariant();
        using Font avFont = new("Segoe UI", 8.5F, FontStyle.Bold);
        using Font nameFont = new("Segoe UI", 9.5F, FontStyle.Bold);
        using Font subFont = new("Consolas", 8F);
        TextRenderer.DrawText(g, initial, avFont, Rectangle.Round(av), Color.White,
            TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter | TextFormatFlags.NoPrefix);

        TextRenderer.DrawText(g, client.Username, nameFont,
            new Rectangle(card.X + 42, card.Y + 4, card.Width - 52, 18), NocTheme.TextBright,
            TextFormatFlags.Left | TextFormatFlags.VerticalCenter | TextFormatFlags.EndEllipsis | TextFormatFlags.NoPrefix);

        TextRenderer.DrawText(g, $"{client.EndPoint} • {client.ConnectedAt:HH:mm:ss}", subFont,
            new Rectangle(card.X + 42, card.Y + 21, card.Width - 52, 15), NocTheme.TextDim,
            TextFormatFlags.Left | TextFormatFlags.VerticalCenter | TextFormatFlags.EndEllipsis | TextFormatFlags.NoPrefix);
    }

    private void ServerForm_FormClosing(object? sender, FormClosingEventArgs e)
    {
        _server.Dispose();
    }
}
