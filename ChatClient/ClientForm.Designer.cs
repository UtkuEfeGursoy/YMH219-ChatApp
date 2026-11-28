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

    private StudioHeaderBar headerBar = null!;
    private StudioFooterBar footerBar = null!;
    private Panel pnlWorkspace = null!;

    private StudioCard cardBaglanti = null!;
    private Label lblIp = null!;
    private StudioTextBox txtHost = null!;
    private Label lblPort = null!;
    private NumericUpDown numPort = null!;
    private Label lblKullanici = null!;
    private StudioTextBox txtKullaniciAdi = null!;
    private StudioButton btnBaglan = null!;
    private StudioButton btnBaglantiyiKes = null!;

    private SplitContainer splitAna = null!;
    private StudioCard cardKisiler = null!;
    private Label lblKisilerBaslik = null!;
    private ListBox lstKullanicilar = null!;
    private StudioButton btnSohbetKaydet = null!;

    private StudioCard cardSohbet = null!;
    private Label lblSohbetBaslik = null!;
    private ChatBubblePanel bubblePanel = null!;
    private Panel pnlGonderBar = null!;
    private StudioTextBox txtMesaj = null!;
    private StudioButton btnGonder = null!;

    private void InitializeComponent()
    {
        headerBar = new StudioHeaderBar();
        footerBar = new StudioFooterBar();
        pnlWorkspace = new Panel();

        cardBaglanti = new StudioCard();
        lblIp = new Label();
        txtHost = new StudioTextBox();
        lblPort = new Label();
        numPort = new NumericUpDown();
        lblKullanici = new Label();
        txtKullaniciAdi = new StudioTextBox();
        btnBaglan = new StudioButton();
        btnBaglantiyiKes = new StudioButton();

        splitAna = new SplitContainer();
        cardKisiler = new StudioCard();
        lblKisilerBaslik = new Label();
        lstKullanicilar = new ListBox();
        btnSohbetKaydet = new StudioButton();

        cardSohbet = new StudioCard();
        lblSohbetBaslik = new Label();
        bubblePanel = new ChatBubblePanel();
        pnlGonderBar = new Panel();
        txtMesaj = new StudioTextBox();
        btnGonder = new StudioButton();

        pnlWorkspace.SuspendLayout();
        cardBaglanti.SuspendLayout();
        ((System.ComponentModel.ISupportInitialize)numPort).BeginInit();
        ((System.ComponentModel.ISupportInitialize)splitAna).BeginInit();
        splitAna.Panel1.SuspendLayout();
        splitAna.Panel2.SuspendLayout();
        splitAna.SuspendLayout();
        cardKisiler.SuspendLayout();
        cardSohbet.SuspendLayout();
        pnlGonderBar.SuspendLayout();
        SuspendLayout();

        // Hero Header
        headerBar.IconKind = StudioIconKind.Chat;
        headerBar.IconAccent = StudioTheme.RoyalBlue;
        headerBar.Title = "Studio Messages";
        headerBar.Subtitle = "Asenkron TCP/IP Sohbet İstemcisi — Genel Oda ve Özel Mesajlaşma";
        headerBar.BadgeText = "Bağlı Değil";

        // Workspace
        pnlWorkspace.Dock = DockStyle.Fill;
        pnlWorkspace.BackColor = StudioTheme.AppCanvas;
        pnlWorkspace.Padding = new Padding(18, 14, 18, 14);
        pnlWorkspace.Controls.Add(splitAna);
        pnlWorkspace.Controls.Add(cardBaglanti);

        // Top Connection Card
        cardBaglanti.Dock = DockStyle.Top;
        cardBaglanti.Height = 64;
        cardBaglanti.Padding = new Padding(14, 12, 14, 12);
        cardBaglanti.Controls.AddRange(new Control[]
        {
            lblIp, txtHost, lblPort, numPort, lblKullanici, txtKullaniciAdi, btnBaglan, btnBaglantiyiKes
        });
        cardBaglanti.Resize += (_, _) =>
        {
            int right = cardBaglanti.ClientSize.Width - 14;
            btnBaglantiyiKes.Left = right - btnBaglantiyiKes.Width;
            btnBaglan.Left = btnBaglantiyiKes.Left - btnBaglan.Width - 10;
        };

        lblIp.Location = new Point(14, 21);
        lblIp.Size = new Size(28, 22);
        lblIp.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
        lblIp.ForeColor = StudioTheme.TextSecondary;
        lblIp.Text = "IP";

        txtHost.Location = new Point(44, 12);
        txtHost.Size = new Size(138, 38);
        txtHost.Text = "127.0.0.1";

        lblPort.Location = new Point(194, 21);
        lblPort.Size = new Size(38, 22);
        lblPort.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
        lblPort.ForeColor = StudioTheme.TextSecondary;
        lblPort.Text = "Port";

        numPort.Location = new Point(236, 18);
        numPort.Size = new Size(76, 26);
        numPort.Font = new Font("Segoe UI", 9.5F);
        numPort.Minimum = 1024;
        numPort.Maximum = 65535;
        numPort.Value = 5000;

        lblKullanici.Location = new Point(324, 21);
        lblKullanici.Size = new Size(76, 22);
        lblKullanici.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
        lblKullanici.ForeColor = StudioTheme.TextSecondary;
        lblKullanici.Text = "Kullanıcı";

        txtKullaniciAdi.Location = new Point(404, 12);
        txtKullaniciAdi.Size = new Size(168, 38);
        txtKullaniciAdi.Text = "Utku";

        btnBaglan.Variant = StudioButtonVariant.Primary;
        btnBaglan.Glyph = StudioGlyph.Link;
        btnBaglan.Location = new Point(710, 12);
        btnBaglan.Size = new Size(116, 38);
        btnBaglan.Text = "Bağlan";
        btnBaglan.Click += BtnBaglan_Click;

        btnBaglantiyiKes.Variant = StudioButtonVariant.Destructive;
        btnBaglantiyiKes.Glyph = StudioGlyph.Unlink;
        btnBaglantiyiKes.Location = new Point(836, 12);
        btnBaglantiyiKes.Size = new Size(136, 38);
        btnBaglantiyiKes.Enabled = false;
        btnBaglantiyiKes.Text = "Bağlantıyı Kes";
        btnBaglantiyiKes.Click += BtnBaglantiyiKes_Click;

        // SplitContainer
        splitAna.Dock = DockStyle.Fill;
        splitAna.BackColor = StudioTheme.AppCanvas;
        splitAna.SplitterDistance = 275;
        splitAna.SplitterWidth = 14;
        splitAna.Panel1.BackColor = StudioTheme.AppCanvas;
        splitAna.Panel1.Padding = new Padding(0, 14, 0, 0);
        splitAna.Panel2.BackColor = StudioTheme.AppCanvas;
        splitAna.Panel2.Padding = new Padding(0, 14, 0, 0);
        splitAna.Panel1.Controls.Add(cardKisiler);
        splitAna.Panel2.Controls.Add(cardSohbet);

        cardKisiler.Dock = DockStyle.Fill;
        cardKisiler.Padding = new Padding(14);
        cardKisiler.Controls.Add(lstKullanicilar);
        cardKisiler.Controls.Add(lblKisilerBaslik);
        cardKisiler.Controls.Add(btnSohbetKaydet);

        lblKisilerBaslik.Dock = DockStyle.Top;
        lblKisilerBaslik.Height = 28;
        lblKisilerBaslik.Font = new Font("Segoe UI", 10.5F, FontStyle.Bold);
        lblKisilerBaslik.ForeColor = StudioTheme.TextPrimary;
        lblKisilerBaslik.Text = "Odalar ve Kişiler";

        lstKullanicilar.Dock = DockStyle.Fill;
        lstKullanicilar.BorderStyle = BorderStyle.None;
        lstKullanicilar.BackColor = StudioTheme.CardSurface;
        lstKullanicilar.DrawMode = DrawMode.OwnerDrawFixed;
        lstKullanicilar.ItemHeight = 42;
        lstKullanicilar.IntegralHeight = false;
        lstKullanicilar.DrawItem += LstKullanicilar_DrawItem;
        lstKullanicilar.SelectedIndexChanged += LstKullanicilar_SelectedIndexChanged;

        btnSohbetKaydet.Variant = StudioButtonVariant.Secondary;
        btnSohbetKaydet.Glyph = StudioGlyph.Export;
        btnSohbetKaydet.Dock = DockStyle.Bottom;
        btnSohbetKaydet.Height = 38;
        btnSohbetKaydet.Text = "Sohbeti Kaydet (.txt)";
        btnSohbetKaydet.Click += BtnSohbetKaydet_Click;

        // Conversation Card
        cardSohbet.Dock = DockStyle.Fill;
        cardSohbet.Padding = new Padding(16);
        cardSohbet.Controls.Add(bubblePanel);
        cardSohbet.Controls.Add(lblSohbetBaslik);
        cardSohbet.Controls.Add(pnlGonderBar);

        lblSohbetBaslik.Dock = DockStyle.Top;
        lblSohbetBaslik.Height = 30;
        lblSohbetBaslik.Font = new Font("Segoe UI", 10.5F, FontStyle.Bold);
        lblSohbetBaslik.ForeColor = StudioTheme.TextPrimary;
        lblSohbetBaslik.Text = "Alıcı: Herkes (Genel Oda)";

        bubblePanel.Dock = DockStyle.Fill;

        pnlGonderBar.Dock = DockStyle.Bottom;
        pnlGonderBar.BackColor = StudioTheme.CardSurface;
        pnlGonderBar.Height = 52;
        pnlGonderBar.Padding = new Padding(0, 12, 0, 0);
        pnlGonderBar.Controls.Add(txtMesaj);
        pnlGonderBar.Controls.Add(btnGonder);
        pnlGonderBar.Resize += (_, _) =>
        {
            btnGonder.Left = pnlGonderBar.ClientSize.Width - btnGonder.Width;
            txtMesaj.Width = Math.Max(140, btnGonder.Left - 10);
        };

        txtMesaj.Location = new Point(0, 12);
        txtMesaj.Size = new Size(520, 38);
        txtMesaj.PlaceholderText = "Mesajınızı yazın ve Enter'a basın...";
        txtMesaj.Enabled = false;
        txtMesaj.InputKeyDown += TxtMesaj_KeyDown;

        btnGonder.Variant = StudioButtonVariant.Primary;
        btnGonder.Glyph = StudioGlyph.Send;
        btnGonder.Location = new Point(530, 12);
        btnGonder.Size = new Size(146, 38);
        btnGonder.Enabled = false;
        btnGonder.Text = "Mesaj Gönder";
        btnGonder.Click += BtnGonder_Click;

        // MainForm
        AutoScaleDimensions = new SizeF(7F, 15F);
        AutoScaleMode = AutoScaleMode.Font;
        BackColor = StudioTheme.AppCanvas;
        ClientSize = new Size(1020, 660);
        MinimumSize = new Size(860, 520);
        Controls.Add(pnlWorkspace);
        Controls.Add(footerBar);
        Controls.Add(headerBar);
        Name = "ClientForm";
        StartPosition = FormStartPosition.CenterScreen;
        Text = "YMH 219 — Studio Messages İstemcisi";
        Load += ClientForm_Load;
        FormClosing += ClientForm_FormClosing;

        pnlWorkspace.ResumeLayout(false);
        cardBaglanti.ResumeLayout(false);
        ((System.ComponentModel.ISupportInitialize)numPort).EndInit();
        splitAna.Panel1.ResumeLayout(false);
        splitAna.Panel2.ResumeLayout(false);
        ((System.ComponentModel.ISupportInitialize)splitAna).EndInit();
        splitAna.ResumeLayout(false);
        cardKisiler.ResumeLayout(false);
        cardSohbet.ResumeLayout(false);
        pnlGonderBar.ResumeLayout(false);
        ResumeLayout(false);
    }
}
