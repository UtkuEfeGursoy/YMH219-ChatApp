#nullable enable
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Text;
using System.IO;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using ChatClient.Services;
using ChatClient.UI;
using ChatCommon.Models;

namespace ChatClient;

public partial class ClientForm : Form
{
    private readonly TcpChatClient _client;
    private const string GenelOda = "Herkes (Genel Oda)";
    private bool _autoConnectOnLoad;

    public ClientForm()
    {
        InitializeComponent();
        _client = new TcpChatClient();
        _client.MessageReceived += Client_MessageReceived;
        _client.UserListUpdated += Client_UserListUpdated;
        _client.ConnectionStateChanged += Client_ConnectionStateChanged;
        _client.ErrorOccurred += Client_ErrorOccurred;
    }

    private async void ClientForm_Load(object? sender, EventArgs e)
    {
        lstKullanicilar.Items.Clear();
        lstKullanicilar.Items.Add(GenelOda);
        lstKullanicilar.SelectedIndex = 0;

        string[] args = Environment.GetCommandLineArgs();
        for (int i = 0; i < args.Length; i++)
        {
            if (args[i] == "--user" && i + 1 < args.Length && !string.IsNullOrWhiteSpace(args[i + 1]))
            {
                txtKullaniciAdi.Text = args[i + 1];
            }
            else if (args[i] == "--port" && i + 1 < args.Length && int.TryParse(args[i + 1], out int p))
            {
                numPort.Value = Math.Clamp(p, (int)numPort.Minimum, (int)numPort.Maximum);
            }
            else if (args[i] == "--connect")
            {
                _autoConnectOnLoad = true;
            }
        }

        ApplyConnectionState(false, "Bağlantı bekleniyor...");

        if (_autoConnectOnLoad)
        {
            await Task.Delay(250);
            await ConnectNowAsync();
        }
    }

    private async void BtnBaglan_Click(object? sender, EventArgs e)
    {
        await ConnectNowAsync();
    }

    private async Task ConnectNowAsync()
    {
        btnBaglan.Enabled = false;
        lblConnBadge.BackColor = Color.FromArgb(84, 52, 18);
        lblConnBadge.ForeColor = Color.FromArgb(252, 211, 77);
        lblConnBadge.Text = "Sunucuya bağlanılıyor...";
        try
        {
            await _client.ConnectAsync(txtHost.Text, (int)numPort.Value, txtKullaniciAdi.Text);
            bubblePanel.SetCurrentUser(_client.Username);
            txtMesaj.Inner.Focus();
        }
        catch (Exception ex)
        {
            btnBaglan.Enabled = true;
            lblConnBadge.BackColor = MessengerTheme.RoseSoft;
            lblConnBadge.ForeColor = Color.FromArgb(254, 205, 211);
            lblConnBadge.Text = "Bağlantı başarısız";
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

    private async Task SendCurrentMessageAsync()
    {
        string text = txtMesaj.Text.Trim();
        if (string.IsNullOrWhiteSpace(text)) return;

        string? recipient = lstKullanicilar.SelectedItem?.ToString();
        try
        {
            await _client.SendMessageAsync(text, recipient);
            txtMesaj.Text = string.Empty;
            txtMesaj.Inner.Focus();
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
            ? "# Herkes (Genel Oda)"
            : $"Özel Mesaj: {target}";
        lblSohbetBaslik.ForeColor = target == GenelOda ? MessengerTheme.TextDark : MessengerTheme.Violet;
    }

    private void BtnSohbetKaydet_Click(object? sender, EventArgs e)
    {
        if (bubblePanel.Messages.Count == 0)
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
            StringBuilder sb = new();
            foreach (ChatMessage m in bubblePanel.Messages)
            {
                sb.AppendLine(m.ToFormattedLine());
            }
            File.WriteAllText(dialog.FileName, sb.ToString(), Encoding.UTF8);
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
        if (InvokeRequired) BeginInvoke(() => bubblePanel.AddMessage(msg));
        else bubblePanel.AddMessage(msg);
    }

    private void Client_UserListUpdated(IReadOnlyList<string> users)
    {
        if (IsDisposed) return;
        if (InvokeRequired) BeginInvoke(() => RefreshUsers(users));
        else RefreshUsers(users);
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

            lblStageMeta.Text = $"Çevrimiçi: {users.Count} kullanıcı";
        }
        finally
        {
            lstKullanicilar.EndUpdate();
        }
    }

    private void Client_ConnectionStateChanged(bool connected, string info)
    {
        if (IsDisposed) return;
        if (InvokeRequired) BeginInvoke(() => ApplyConnectionState(connected, info));
        else ApplyConnectionState(connected, info);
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

        if (connected)
        {
            lblConnBadge.BackColor = MessengerTheme.EmeraldSoft;
            lblConnBadge.ForeColor = Color.FromArgb(167, 243, 208);
            lblConnBadge.Text = $"Çevrimiçi ({_client.Username})";
            lblStageMeta.ForeColor = MessengerTheme.Emerald;
        }
        else
        {
            lblConnBadge.BackColor = MessengerTheme.RoseSoft;
            lblConnBadge.ForeColor = Color.FromArgb(254, 205, 211);
            lblConnBadge.Text = string.IsNullOrWhiteSpace(info) ? "Çevrimdışı" : info;
            lblStageMeta.ForeColor = MessengerTheme.TextMutedLight;
            lblStageMeta.Text = "Çevrimdışı";
        }
    }

    private void Client_ErrorOccurred(string error)
    {
        if (IsDisposed) return;
        if (InvokeRequired) BeginInvoke(() => ShowNonFatalError(error));
        else ShowNonFatalError(error);
    }

    private void ShowNonFatalError(string error)
    {
        bubblePanel.AddMessage(new ChatMessage
        {
            Type = MessageType.System,
            Sender = "Sistem",
            Content = error,
            Timestamp = DateTime.Now
        });
    }

    private void LstKullanicilar_DrawItem(object? sender, DrawItemEventArgs e)
    {
        if (e.Index < 0 || e.Index >= lstKullanicilar.Items.Count) return;
        string name = lstKullanicilar.Items[e.Index]?.ToString() ?? string.Empty;

        Graphics g = e.Graphics;
        g.SmoothingMode = SmoothingMode.AntiAlias;
        g.TextRenderingHint = TextRenderingHint.ClearTypeGridFit;

        using SolidBrush bg = new(MessengerTheme.SidebarBg);
        g.FillRectangle(bg, e.Bounds);

        bool selected = (e.State & DrawItemState.Selected) == DrawItemState.Selected;
        Rectangle row = new(e.Bounds.X + 2, e.Bounds.Y + 3, e.Bounds.Width - 6, e.Bounds.Height - 6);
        using GraphicsPath path = MessengerTheme.CreateRoundedRect(row, 9f);
        using SolidBrush rowBg = new(selected ? MessengerTheme.Indigo : MessengerTheme.SidebarCard);
        using Pen rowBorder = new(selected ? Color.FromArgb(129, 140, 248) : MessengerTheme.SidebarBorder, 1f);
        g.FillPath(rowBg, path);
        g.DrawPath(rowBorder, path);

        bool isRoom = name == GenelOda;
        RectangleF av = new(row.X + 10, row.Y + 6, 24, 24);
        using SolidBrush avBrush = new(isRoom ? Color.FromArgb(99, 102, 241) : MessengerTheme.Emerald);
        g.FillEllipse(avBrush, av);

        string avChar = isRoom ? "#" : (string.IsNullOrWhiteSpace(name) ? "?" : name[..1].ToUpperInvariant());
        using Font avFont = new("Segoe UI", 9F, FontStyle.Bold);
        using Font nameFont = new("Segoe UI", 9.2F, selected ? FontStyle.Bold : FontStyle.Regular);
        TextRenderer.DrawText(g, avChar, avFont, Rectangle.Round(av), Color.White,
            TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter | TextFormatFlags.NoPrefix);

        TextRenderer.DrawText(g, name, nameFont,
            new Rectangle(row.X + 42, row.Y, row.Width - 52, row.Height),
            Color.White,
            TextFormatFlags.Left | TextFormatFlags.VerticalCenter | TextFormatFlags.EndEllipsis | TextFormatFlags.NoPrefix);
    }

    private void ClientForm_FormClosing(object? sender, FormClosingEventArgs e)
    {
        _client.Dispose();
    }
}
