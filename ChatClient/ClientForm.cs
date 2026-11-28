using System;
using System.Collections.Generic;
using System.Drawing;
using System.IO;
using System.Text;
using System.Windows.Forms;
using ChatClient.Services;
using ChatClient.UI;
using ChatCommon.Models;

namespace ChatClient;

public partial class ClientForm : Form
{
    private readonly TcpChatClient _client;
    private const string GenelOda = "Herkes (Genel Oda)";

    public ClientForm()
    {
        InitializeComponent();
        _client = new TcpChatClient();
        _client.MessageReceived += Client_MessageReceived;
        _client.UserListUpdated += Client_UserListUpdated;
        _client.ConnectionStateChanged += Client_ConnectionStateChanged;
        _client.ErrorOccurred += Client_ErrorOccurred;
    }

    private void ClientForm_Load(object? sender, EventArgs e)
    {
        splitAna.FixedPanel = FixedPanel.Panel1;
        splitAna.Panel1MinSize = 210;
        splitAna.SplitterDistance = 260;

        lstKullanicilar.Items.Clear();
        lstKullanicilar.Items.Add(GenelOda);
        lstKullanicilar.SelectedIndex = 0;
    }

    private async void BtnBaglan_Click(object? sender, EventArgs e)
    {
        btnBaglan.Enabled = false;
        lblDurum.Text = "Sunucuya bağlanılıyor...";
        try
        {
            await _client.ConnectAsync(txtHost.Text, (int)numPort.Value, txtKullaniciAdi.Text);
            txtMesaj.Focus();
        }
        catch (Exception ex)
        {
            btnBaglan.Enabled = true;
            lblDurum.Text = "Bağlantı başarısız.";
            MessageBox.Show(ex.Message, "Bağlantı Hatası", MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }
    }

    private void BtnBaglantiyiKes_Click(object? sender, EventArgs e)
    {
        _client.Disconnect();
    }

    private async void BtnGonder_Click(object? sender, EventArgs e)
    {
        await SendCurrentMessageAsync();
    }

    private async void TxtMesaj_KeyDown(object? sender, KeyEventArgs e)
    {
        if (e.KeyCode == Keys.Enter && !e.Shift)
        {
            e.SuppressKeyPress = true;
            await SendCurrentMessageAsync();
        }
    }

    private async System.Threading.Tasks.Task SendCurrentMessageAsync()
    {
        string text = txtMesaj.Text.Trim();
        if (string.IsNullOrWhiteSpace(text)) return;

        string? recipient = lstKullanicilar.SelectedItem?.ToString();
        try
        {
            await _client.SendMessageAsync(text, recipient);
            txtMesaj.Clear();
            txtMesaj.Focus();
        }
        catch (Exception ex)
        {
            MessageBox.Show($"Mesaj gönderilemedi:\n{ex.Message}", "Gönderim Hatası", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }

    private void LstKullanicilar_SelectedIndexChanged(object? sender, EventArgs e)
    {
        string target = lstKullanicilar.SelectedItem?.ToString() ?? GenelOda;
        lblSohbetBaslik.Text = target == GenelOda
            ? "Alıcı: Herkes (Genel Oda)"
            : $"Özel Mesaj: {target}";
    }

    private void BtnSohbetKaydet_Click(object? sender, EventArgs e)
    {
        if (string.IsNullOrWhiteSpace(rtbMesajlar.Text))
        {
            MessageBox.Show("Kaydedilecek sohbet mesajı yok.", "Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Information);
            return;
        }

        using SaveFileDialog dialog = new()
        {
            Title = "Sohbet Geçmişini Kaydet",
            Filter = "Metin Dosyası (*.txt)|*.txt|Tüm Dosyalar (*.*)|*.*",
            FileName = $"sohbet_{DateTime.Now:yyyyMMdd_HHmmss}.txt"
        };

        if (dialog.ShowDialog() != DialogResult.OK) return;

        try
        {
            File.WriteAllText(dialog.FileName, rtbMesajlar.Text, Encoding.UTF8);
            MessageBox.Show("Sohbet geçmişi kaydedildi.", "Başarılı", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }
        catch (Exception ex)
        {
            MessageBox.Show($"Dosya kaydedilemedi:\n{ex.Message}", "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }

    private void Client_MessageReceived(ChatMessage msg)
    {
        if (IsDisposed) return;
        if (InvokeRequired) { BeginInvoke(() => AppendChatMessage(msg)); }
        else { AppendChatMessage(msg); }
    }

    private void AppendChatMessage(ChatMessage msg)
    {
        Color color = msg.Type switch
        {
            MessageType.Private => AppleTheme.SystemBlueHover,
            MessageType.System or MessageType.Join or MessageType.Leave => AppleTheme.TextSecondary,
            _ => AppleTheme.TextPrimary
        };

        rtbMesajlar.SelectionStart = rtbMesajlar.TextLength;
        rtbMesajlar.SelectionLength = 0;
        rtbMesajlar.SelectionColor = color;
        rtbMesajlar.AppendText($"{msg.ToFormattedLine()}{Environment.NewLine}");
        rtbMesajlar.ScrollToCaret();
    }

    private void Client_UserListUpdated(IReadOnlyList<string> users)
    {
        if (IsDisposed) return;
        if (InvokeRequired) { BeginInvoke(() => RefreshUsers(users)); }
        else { RefreshUsers(users); }
    }

    private void RefreshUsers(IReadOnlyList<string> users)
    {
        string? prev = lstKullanicilar.SelectedItem?.ToString();
        lstKullanicilar.BeginUpdate();
        try
        {
            lstKullanicilar.Items.Clear();
            lstKullanicilar.Items.Add(GenelOda);
            foreach (string user in users)
            {
                if (!string.Equals(user, _client.Username, StringComparison.OrdinalIgnoreCase))
                {
                    lstKullanicilar.Items.Add(user);
                }
            }

            if (prev is not null && lstKullanicilar.Items.Contains(prev))
                lstKullanicilar.SelectedItem = prev;
            else
                lstKullanicilar.SelectedIndex = 0;
        }
        finally
        {
            lstKullanicilar.EndUpdate();
        }
    }

    private void Client_ConnectionStateChanged(bool connected, string info)
    {
        if (IsDisposed) return;
        if (InvokeRequired) { BeginInvoke(() => ApplyConnectionState(connected, info)); }
        else { ApplyConnectionState(connected, info); }
    }

    private void ApplyConnectionState(bool connected, string info)
    {
        txtHost.Enabled = !connected;
        numPort.Enabled = !connected;
        txtKullaniciAdi.Enabled = !connected;
        btnBaglan.Enabled = !connected;
        btnBaglantiyiKes.Enabled = connected;
        txtMesaj.Enabled = connected;
        btnGonder.Enabled = connected;
        lblDurum.Text = info;

        if (connected)
        {
            badgeBaglanti.BadgeBackColor = AppleTheme.SystemGreenBg;
            badgeBaglanti.DotColor = AppleTheme.SystemGreenDot;
            badgeBaglanti.BadgeTextColor = AppleTheme.SystemGreen;
            badgeBaglanti.Text = $"Bağlı ({_client.Username})";
        }
        else
        {
            badgeBaglanti.BadgeBackColor = AppleTheme.SystemRedBg;
            badgeBaglanti.DotColor = AppleTheme.SystemRed;
            badgeBaglanti.BadgeTextColor = AppleTheme.SystemRedHover;
            badgeBaglanti.Text = "Bağlı Değil";
        }
    }

    private void Client_ErrorOccurred(string error)
    {
        if (IsDisposed) return;
        if (InvokeRequired) { BeginInvoke(() => ShowNonFatalError(error)); }
        else { ShowNonFatalError(error); }
    }

    private void ShowNonFatalError(string error)
    {
        AppendChatMessage(new ChatMessage
        {
            Type = MessageType.System,
            Sender = "Sistem",
            Content = error,
            Timestamp = DateTime.Now
        });
    }

    private void ClientForm_FormClosing(object? sender, FormClosingEventArgs e)
    {
        _client.Dispose();
    }
}
