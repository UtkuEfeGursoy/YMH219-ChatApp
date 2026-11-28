using System;
using System.Collections.Generic;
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
        splitAna.FixedPanel = FixedPanel.Panel1;
        splitAna.Panel1MinSize = 240;
        splitAna.SplitterDistance = 300;
    }

    private void BtnBaslat_Click(object? sender, EventArgs e)
    {
        try
        {
            _server.Start((int)numPort.Value);
            lblAltBilgi.Text = $"Sunucu {(int)numPort.Value} portunda aktif.";
        }
        catch (Exception ex)
        {
            MessageBox.Show($"Sunucu başlatılamadı:\n{ex.Message}", "Sunucu Hatası", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }

    private void BtnDurdur_Click(object? sender, EventArgs e)
    {
        _server.Stop();
        lblAltBilgi.Text = "Sunucu durduruldu.";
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
        if (InvokeRequired) { BeginInvoke(() => AppendLog(text)); }
        else { AppendLog(text); }
    }

    private void AppendLog(string text)
    {
        rtbLog.AppendText($"{text}{Environment.NewLine}");
        rtbLog.ScrollToCaret();
    }

    private void Server_ClientsChanged(IReadOnlyList<ConnectedClientInfo> clients)
    {
        if (IsDisposed) return;
        if (InvokeRequired) { BeginInvoke(() => UpdateClientsList(clients)); }
        else { UpdateClientsList(clients); }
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
        }
        finally
        {
            lstIstemciler.EndUpdate();
        }
    }

    private void Server_ServerStateChanged(bool running)
    {
        if (IsDisposed) return;
        if (InvokeRequired) { BeginInvoke(() => UpdateServerState(running)); }
        else { UpdateServerState(running); }
    }

    private void UpdateServerState(bool running)
    {
        btnBaslat.Enabled = !running;
        numPort.Enabled = !running;
        btnDurdur.Enabled = running;

        if (running)
        {
            badgeDurum.BadgeBackColor = AppleTheme.SystemGreenBg;
            badgeDurum.DotColor = AppleTheme.SystemGreenDot;
            badgeDurum.BadgeTextColor = AppleTheme.SystemGreen;
            badgeDurum.Text = $"Sunucu Aktif (Port {_server.Port})";
        }
        else
        {
            badgeDurum.BadgeBackColor = AppleTheme.SystemRedBg;
            badgeDurum.DotColor = AppleTheme.SystemRed;
            badgeDurum.BadgeTextColor = AppleTheme.SystemRedHover;
            badgeDurum.Text = "Sunucu Kapalı";
        }
    }

    private void ServerForm_FormClosing(object? sender, FormClosingEventArgs e)
    {
        _server.Dispose();
    }
}
