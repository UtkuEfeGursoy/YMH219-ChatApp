#nullable enable
using System.Drawing;
using System.Windows.Forms;
using ChatClient.UI;

namespace ChatClient;

partial class ClientForm
{
    private System.ComponentModel.IContainer? components = null;
    protected override void Dispose(bool disposing)
    {
        if (disposing && (components != null)) components.Dispose();
        base.Dispose(disposing);
    }

    // Left Deep-Indigo Sidebar (Zero horizontal top header bar!)
    private Panel pnlSidebar = null!;
    private Label lblBrand = null!;
    private Label lblConnBadge = null!;
    private Label lblIp = null!;
    private MessengerTextBox txtHost = null!;
    private Label lblPort = null!;
    private NumericUpDown numPort = null!;
    private Label lblKullanici = null!;
    private MessengerTextBox txtKullaniciAdi = null!;
    private MessengerButton btnBaglan = null!;
    private MessengerButton btnBaglantiyiKes = null!;
    private Label lblKisilerBaslik = null!;
    private ListBox lstKullanicilar = null!;
    private MessengerButton btnSohbetKaydet = null!;

    // Right Full-Height Conversation Stage
    private Panel pnlConversation = null!;
    private Panel pnlStageContext = null!;
    private Label lblSohbetBaslik = null!;
    private Label lblStageMeta = null!;
    private ChatBubblePanel bubblePanel = null!;
    private Panel pnlGonderBar = null!;
    private MessengerTextBox txtMesaj = null!;
    private MessengerButton btnGonder = null!;

    private void InitializeComponent()
    {
        pnlSidebar = new Panel();
        lblBrand = new Label();
        lblConnBadge = new Label();
        lblIp = new Label();
        txtHost = new MessengerTextBox(darkMode: true);
        lblPort = new Label();
        numPort = new NumericUpDown();
        lblKullanici = new Label();
        txtKullaniciAdi = new MessengerTextBox(darkMode: true);
        btnBaglan = new MessengerButton();
        btnBaglantiyiKes = new MessengerButton();
        lblKisilerBaslik = new Label();
        lstKullanicilar = new ListBox();
        btnSohbetKaydet = new MessengerButton();

        pnlConversation = new Panel();
        pnlStageContext = new Panel();
        lblSohbetBaslik = new Label();
        lblStageMeta = new Label();
        bubblePanel = new ChatBubblePanel();
        pnlGonderBar = new Panel();
        txtMesaj = new MessengerTextBox(darkMode: false);
        btnGonder = new MessengerButton();

        pnlSidebar.SuspendLayout();
        ((System.ComponentModel.ISupportInitialize)numPort).BeginInit();
        pnlConversation.SuspendLayout();
        pnlStageContext.SuspendLayout();
        pnlGonderBar.SuspendLayout();
        SuspendLayout();

        // Left Sidebar (295px Deep Indigo)
        pnlSidebar.Dock = DockStyle.Left;
        pnlSidebar.Width = 295;
        pnlSidebar.BackColor = MessengerTheme.SidebarBg;
        pnlSidebar.Padding = new Padding(16);
        pnlSidebar.Controls.AddRange(new Control[]
        {
            lblBrand, lblConnBadge, lblIp, txtHost, lblPort, numPort,
            lblKullanici, txtKullaniciAdi, btnBaglan, btnBaglantiyiKes,
            lblKisilerBaslik, lstKullanicilar, btnSohbetKaydet
        });
        pnlSidebar.Resize += (_, _) =>
        {
            btnSohbetKaydet.Top = pnlSidebar.ClientSize.Height - btnSohbetKaydet.Height - 16;
            lstKullanicilar.Height = Math.Max(100, btnSohbetKaydet.Top - lstKullanicilar.Top - 12);
        };

        lblBrand.Location = new Point(16, 16);
        lblBrand.Size = new Size(263, 24);
        lblBrand.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
        lblBrand.ForeColor = Color.White;
        lblBrand.Text = "PULSE MESSENGER";

        lblConnBadge.Location = new Point(16, 44);
        lblConnBadge.Size = new Size(263, 26);
        lblConnBadge.Font = new Font("Segoe UI", 8.5F, FontStyle.Bold);
        lblConnBadge.BackColor = MessengerTheme.RoseSoft;
        lblConnBadge.ForeColor = Color.FromArgb(254, 205, 211);
        lblConnBadge.TextAlign = ContentAlignment.MiddleCenter;
        lblConnBadge.Text = "Çevrimdışı — Bağlı Değil";

        lblIp.Location = new Point(16, 82);
        lblIp.Size = new Size(165, 16);
        lblIp.Font = new Font("Segoe UI", 8F, FontStyle.Bold);
        lblIp.ForeColor = MessengerTheme.TextDimSide;
        lblIp.Text = "SUNUCU IP";

        txtHost.Location = new Point(16, 100);
        txtHost.Size = new Size(168, 34);
        txtHost.Text = "127.0.0.1";

        lblPort.Location = new Point(194, 82);
        lblPort.Size = new Size(85, 16);
        lblPort.Font = new Font("Segoe UI", 8F, FontStyle.Bold);
        lblPort.ForeColor = MessengerTheme.TextDimSide;
        lblPort.Text = "PORT";

        numPort.Location = new Point(194, 103);
        numPort.Size = new Size(85, 28);
        numPort.BackColor = MessengerTheme.SidebarInput;
        numPort.ForeColor = MessengerTheme.TextLight;
        numPort.Font = new Font("Segoe UI", 9.5F);
        numPort.Minimum = 1024;
        numPort.Maximum = 65535;
        numPort.Value = 5000;

        lblKullanici.Location = new Point(16, 144);
        lblKullanici.Size = new Size(263, 16);
        lblKullanici.Font = new Font("Segoe UI", 8F, FontStyle.Bold);
        lblKullanici.ForeColor = MessengerTheme.TextDimSide;
        lblKullanici.Text = "KULLANICI ADI";

        txtKullaniciAdi.Location = new Point(16, 162);
        txtKullaniciAdi.Size = new Size(263, 34);
        txtKullaniciAdi.Text = "Utku";

        btnBaglan.Variant = MsgBtnVariant.Emerald;
        btnBaglan.Glyph = MsgBtnGlyph.Link;
        btnBaglan.Location = new Point(16, 206);
        btnBaglan.Size = new Size(134, 36);
        btnBaglan.Text = "Bağlan";
        btnBaglan.Click += BtnBaglan_Click;

        btnBaglantiyiKes.Variant = MsgBtnVariant.Rose;
        btnBaglantiyiKes.Glyph = MsgBtnGlyph.Unlink;
        btnBaglantiyiKes.Location = new Point(158, 206);
        btnBaglantiyiKes.Size = new Size(121, 36);
        btnBaglantiyiKes.Enabled = false;
        btnBaglantiyiKes.Text = "Kes";
        btnBaglantiyiKes.Click += BtnBaglantiyiKes_Click;

        lblKisilerBaslik.Location = new Point(16, 258);
        lblKisilerBaslik.Size = new Size(263, 20);
        lblKisilerBaslik.Font = new Font("Segoe UI", 8.5F, FontStyle.Bold);
        lblKisilerBaslik.ForeColor = Color.FromArgb(165, 180, 252);
        lblKisilerBaslik.Text = "KANALLAR VE ÇEVRİMİÇİ KİŞİLER";

        lstKullanicilar.Location = new Point(16, 282);
        lstKullanicilar.Size = new Size(263, 300);
        lstKullanicilar.BorderStyle = BorderStyle.None;
        lstKullanicilar.BackColor = MessengerTheme.SidebarBg;
        lstKullanicilar.DrawMode = DrawMode.OwnerDrawFixed;
        lstKullanicilar.ItemHeight = 42;
        lstKullanicilar.IntegralHeight = false;
        lstKullanicilar.DrawItem += LstKullanicilar_DrawItem;
        lstKullanicilar.SelectedIndexChanged += LstKullanicilar_SelectedIndexChanged;

        btnSohbetKaydet.Variant = MsgBtnVariant.DarkGhost;
        btnSohbetKaydet.Glyph = MsgBtnGlyph.Export;
        btnSohbetKaydet.Location = new Point(16, 608);
        btnSohbetKaydet.Size = new Size(263, 36);
        btnSohbetKaydet.Text = "Sohbeti Kaydet (.txt)";
        btnSohbetKaydet.Click += BtnSohbetKaydet_Click;

        // Right Full-Height Conversation Stage
        pnlConversation.Dock = DockStyle.Fill;
        pnlConversation.BackColor = MessengerTheme.StageBg;
        pnlConversation.Controls.Add(bubblePanel);
        pnlConversation.Controls.Add(pnlStageContext);
        pnlConversation.Controls.Add(pnlGonderBar);

        pnlStageContext.Dock = DockStyle.Top;
        pnlStageContext.Height = 46;
        pnlStageContext.BackColor = Color.White;
        pnlStageContext.Padding = new Padding(18, 0, 18, 0);
        pnlStageContext.Controls.Add(lblStageMeta);
        pnlStageContext.Controls.Add(lblSohbetBaslik);

        lblSohbetBaslik.Dock = DockStyle.Left;
        lblSohbetBaslik.Width = 360;
        lblSohbetBaslik.Font = new Font("Segoe UI", 10.5F, FontStyle.Bold);
        lblSohbetBaslik.ForeColor = MessengerTheme.TextDark;
        lblSohbetBaslik.TextAlign = ContentAlignment.MiddleLeft;
        lblSohbetBaslik.Text = "# Herkes (Genel Oda)";

        lblStageMeta.Dock = DockStyle.Right;
        lblStageMeta.Width = 260;
        lblStageMeta.Font = new Font("Segoe UI", 8.8F, FontStyle.Bold);
        lblStageMeta.ForeColor = MessengerTheme.TextMutedLight;
        lblStageMeta.TextAlign = ContentAlignment.MiddleRight;
        lblStageMeta.Text = "Çevrimiçi: 0 kişi";

        bubblePanel.Dock = DockStyle.Fill;

        pnlGonderBar.Dock = DockStyle.Bottom;
        pnlGonderBar.Height = 64;
        pnlGonderBar.BackColor = Color.White;
        pnlGonderBar.Padding = new Padding(16, 12, 16, 12);
        pnlGonderBar.Controls.Add(txtMesaj);
        pnlGonderBar.Controls.Add(btnGonder);
        pnlGonderBar.Resize += (_, _) =>
        {
            btnGonder.Left = pnlGonderBar.ClientSize.Width - btnGonder.Width - 16;
            txtMesaj.Width = Math.Max(140, btnGonder.Left - 26);
        };

        txtMesaj.Location = new Point(16, 13);
        txtMesaj.Size = new Size(560, 38);
        txtMesaj.PlaceholderText = "Mesajınızı yazın ve Enter ile gönderin...";
        txtMesaj.Enabled = false;
        txtMesaj.InputKeyDown += TxtMesaj_KeyDown;

        btnGonder.Variant = MsgBtnVariant.Indigo;
        btnGonder.Glyph = MsgBtnGlyph.Send;
        btnGonder.Location = new Point(586, 13);
        btnGonder.Size = new Size(122, 38);
        btnGonder.Enabled = false;
        btnGonder.Text = "Gönder";
        btnGonder.Click += BtnGonder_Click;

        // ClientForm
        AutoScaleDimensions = new SizeF(7F, 15F);
        AutoScaleMode = AutoScaleMode.Font;
        BackColor = MessengerTheme.StageBg;
        ClientSize = new Size(1020, 660);
        MinimumSize = new Size(840, 540);
        Controls.Add(pnlConversation);
        Controls.Add(pnlSidebar);
        Name = "ClientForm";
        StartPosition = FormStartPosition.CenterScreen;
        Text = "YMH 219 — Pulse Messenger İstemcisi";
        Load += ClientForm_Load;
        FormClosing += ClientForm_FormClosing;

        pnlSidebar.ResumeLayout(false);
        ((System.ComponentModel.ISupportInitialize)numPort).EndInit();
        pnlConversation.ResumeLayout(false);
        pnlStageContext.ResumeLayout(false);
        pnlGonderBar.ResumeLayout(false);
        ResumeLayout(false);
    }
}
