using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Text;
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
        lstKullanicilar.Items.Clear();
        lstKullanicilar.Items.Add(GenelOda);
        lstKullanicilar.SelectedIndex = 0;

        Shown += (_, _) =>
        {
            int avail = splitAna.ClientSize.Width;
            if (avail > 580)
            {
                splitAna.Panel1MinSize = 240;
                splitAna.Panel2MinSize = 320;
                splitAna.FixedPanel = FixedPanel.Panel1;
                splitAna.SplitterDistance = Math.Clamp(265, 240, avail - 320);
            }
        };

        string[] args = Environment.GetCommandLineArgs();
        for (int i = 0; i < args.Length - 1; i++)
        {
            if (args[i] == "--user" && !string.IsNullOrWhiteSpace(args[i + 1]))
            {
                txtKullaniciAdi.Text = args[i + 1];
            }
        }

        ApplyConnectionState(false, "Bağlantı bekleniyor...");
    }

    private async void BtnBaglan_Click(object? sender, EventArgs e)
    {
        btnBaglan.Enabled = false;
        footerBar.SetStatus("Sunucuya bağlanılıyor...", null, StudioTheme.Amber);
        try
        {
            await _client.ConnectAsync(txtHost.Text, (int)numPort.Value, txtKullaniciAdi.Text);
            bubblePanel.SetCurrentUser(_client.Username);
            txtMesaj.Inner.Focus();
        }
        catch (Exception ex)
        {
            btnBaglan.Enabled = true;
            footerBar.SetStatus("Bağlantı başarısız.", null, StudioTheme.Rose);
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
            ? "Alıcı: Herkes (Genel Oda)"
            : $"Özel Mesaj: {target}";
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

            footerBar.SetStatus(footerBar.StatusText, $"Çevrimiçi: {users.Count} kullanıcı");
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
            headerBar.SetBadge($"Bağlı ({_client.Username})", StudioTheme.EmeraldSoft, StudioTheme.EmeraldHover, StudioTheme.Emerald);
            footerBar.SetStatus(info, null, StudioTheme.Emerald);
        }
        else
        {
            headerBar.SetBadge("Bağlı Değil", StudioTheme.RoseSoft, StudioTheme.RoseHover, StudioTheme.Rose);
            footerBar.SetStatus(info, "Çevrimdışı", StudioTheme.Rose);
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

        using SolidBrush bg = new(StudioTheme.CardSurface);
        g.FillRectangle(bg, e.Bounds);

        bool selected = (e.State & DrawItemState.Selected) == DrawItemState.Selected;
        Rectangle row = new(e.Bounds.X + 2, e.Bounds.Y + 3, e.Bounds.Width - 6, e.Bounds.Height - 6);
        using GraphicsPath path = StudioTheme.CreateRoundedRect(row, 9f);
        using SolidBrush rowBg = new(selected ? StudioTheme.RoyalBlueSoft : StudioTheme.InputSurface);
        using Pen rowBorder = new(selected ? StudioTheme.RoyalBlue : StudioTheme.CardBorder, selected ? 1.5f : 1f);
        g.FillPath(rowBg, path);
        g.DrawPath(rowBorder, path);

        bool isRoom = name == GenelOda;
        RectangleF av = new(row.X + 10, row.Y + 6, 24, 24);
        using SolidBrush avBrush = new(isRoom ? StudioTheme.RoyalBlue : StudioTheme.Emerald);
        g.FillEllipse(avBrush, av);

        string avChar = isRoom ? "#" : (string.IsNullOrWhiteSpace(name) ? "?" : name[..1].ToUpperInvariant());
        TextRenderer.DrawText(g, avChar, new Font("Segoe UI", 9F, FontStyle.Bold), Rectangle.Round(av), Color.White,
            TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter);

        TextRenderer.DrawText(g, name, new Font("Segoe UI", 9.5F, selected ? FontStyle.Bold : FontStyle.Regular),
            new Rectangle(row.X + 42, row.Y, row.Width - 52, row.Height),
            selected ? StudioTheme.RoyalBlueHover : StudioTheme.TextPrimary,
            TextFormatFlags.Left | TextFormatFlags.VerticalCenter | TextFormatFlags.EndEllipsis);
    }

    private void ClientForm_FormClosing(object? sender, FormClosingEventArgs e)
    {
        _client.Dispose();
    }
}
