#nullable enable
using System.Drawing;
using System.Windows.Forms;
using ChatServer.UI;

namespace ChatServer;

partial class ServerForm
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

    private Panel pnlStats = null!;
    private StudioStatTile tilePort = null!;
    private StudioStatTile tileIstemci = null!;
    private StudioStatTile tileMesaj = null!;

    private StudioCard cardKontrol = null!;
    private Label lblPort = null!;
    private NumericUpDown numPort = null!;
    private StudioButton btnBaslat = null!;
    private StudioButton btnDurdur = null!;
    private StudioTextBox txtDuyuru = null!;
    private StudioButton btnDuyuru = null!;
    private StudioButton btnKaydetLog = null!;

    private SplitContainer splitAna = null!;
    private StudioCard cardIstemciler = null!;
    private Label lblIstemciler = null!;
    private ListBox lstIstemciler = null!;
    private StudioCard cardLog = null!;
    private Label lblLog = null!;
    private RichTextBox rtbLog = null!;

    private void InitializeComponent()
    {
        headerBar = new StudioHeaderBar();
        footerBar = new StudioFooterBar();
        pnlWorkspace = new Panel();
        pnlStats = new Panel();
        tilePort = new StudioStatTile();
        tileIstemci = new StudioStatTile();
        tileMesaj = new StudioStatTile();

        cardKontrol = new StudioCard();
        lblPort = new Label();
        numPort = new NumericUpDown();
        btnBaslat = new StudioButton();
        btnDurdur = new StudioButton();
        txtDuyuru = new StudioTextBox();
        btnDuyuru = new StudioButton();
        btnKaydetLog = new StudioButton();

        splitAna = new SplitContainer();
        cardIstemciler = new StudioCard();
        lblIstemciler = new Label();
        lstIstemciler = new ListBox();
        cardLog = new StudioCard();
        lblLog = new Label();
        rtbLog = new RichTextBox();

        pnlWorkspace.SuspendLayout();
        pnlStats.SuspendLayout();
        cardKontrol.SuspendLayout();
        ((System.ComponentModel.ISupportInitialize)numPort).BeginInit();
        ((System.ComponentModel.ISupportInitialize)splitAna).BeginInit();
        splitAna.Panel1.SuspendLayout();
        splitAna.Panel2.SuspendLayout();
        splitAna.SuspendLayout();
        cardIstemciler.SuspendLayout();
        cardLog.SuspendLayout();
        SuspendLayout();

        // Hero Header
        headerBar.IconKind = StudioIconKind.Chat;
        headerBar.IconAccent = StudioTheme.Emerald;
        headerBar.Title = "TCP Chat Server";
        headerBar.Subtitle = "Çoklu İstemci TCP/IP Sunucusu, Yayın ve Duyuru Konsolu";
        headerBar.BadgeText = "Sunucu Kapalı";

        // Workspace
        pnlWorkspace.Dock = DockStyle.Fill;
        pnlWorkspace.BackColor = StudioTheme.AppCanvas;
        pnlWorkspace.Padding = new Padding(18, 14, 18, 14);
        pnlWorkspace.Controls.Add(splitAna);
        pnlWorkspace.Controls.Add(cardKontrol);
        pnlWorkspace.Controls.Add(pnlStats);

        // KPI Tiles
        pnlStats.Dock = DockStyle.Top;
        pnlStats.BackColor = StudioTheme.AppCanvas;
        pnlStats.Height = 78;
        pnlStats.Padding = new Padding(0, 0, 0, 10);
        pnlStats.Controls.AddRange(new Control[] { tilePort, tileIstemci, tileMesaj });
        pnlStats.Resize += (_, _) =>
        {
            int w = pnlStats.ClientSize.Width;
            int tileW = (w - 24) / 3;
            tilePort.Width = tileW;
            tileIstemci.Left = tileW + 12;
            tileIstemci.Width = tileW;
            tileMesaj.Left = (tileW + 12) * 2;
            tileMesaj.Width = w - tileMesaj.Left;
        };

        tilePort.Location = new Point(0, 0);
        tilePort.Size = new Size(300, 68);
        tilePort.AccentColor = StudioTheme.RoyalBlue;
        tilePort.Caption = "Dinlenen Port";
        tilePort.ValueText = "5000";

        tileIstemci.Location = new Point(312, 0);
        tileIstemci.Size = new Size(300, 68);
        tileIstemci.AccentColor = StudioTheme.Emerald;
        tileIstemci.Caption = "Bağlı İstemci";
        tileIstemci.ValueText = "0";

        tileMesaj.Location = new Point(624, 0);
        tileMesaj.Size = new Size(300, 68);
        tileMesaj.AccentColor = StudioTheme.Violet;
        tileMesaj.Caption = "Kayıtlı Olay";
        tileMesaj.ValueText = "0";

        // Control & Announcement Card
        cardKontrol.Dock = DockStyle.Top;
        cardKontrol.Height = 110;
        cardKontrol.Padding = new Padding(14, 12, 14, 12);
        cardKontrol.Controls.AddRange(new Control[]
        {
            lblPort, numPort, btnBaslat, btnDurdur, btnKaydetLog, txtDuyuru, btnDuyuru
        });
        cardKontrol.Resize += (_, _) =>
        {
            int w = Math.Max(400, cardKontrol.ClientSize.Width - 28);
            btnKaydetLog.Left = 14 + w - btnKaydetLog.Width;
            btnDuyuru.Left = 14 + w - btnDuyuru.Width;
            txtDuyuru.Width = Math.Max(180, btnDuyuru.Left - 24);
        };

        lblPort.Location = new Point(14, 20);
        lblPort.Size = new Size(42, 22);
        lblPort.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
        lblPort.ForeColor = StudioTheme.TextSecondary;
        lblPort.Text = "Port";

        numPort.Location = new Point(60, 17);
        numPort.Size = new Size(84, 26);
        numPort.Font = new Font("Segoe UI", 9.5F);
        numPort.Minimum = 1024;
        numPort.Maximum = 65535;
        numPort.Value = 5000;

        btnBaslat.Variant = StudioButtonVariant.Success;
        btnBaslat.Glyph = StudioGlyph.Play;
        btnBaslat.Location = new Point(150, 12);
        btnBaslat.Size = new Size(164, 38);
        btnBaslat.Text = "Sunucuyu Başlat";
        btnBaslat.Click += BtnBaslat_Click;

        btnDurdur.Variant = StudioButtonVariant.Destructive;
        btnDurdur.Glyph = StudioGlyph.Stop;
        btnDurdur.Location = new Point(324, 12);
        btnDurdur.Size = new Size(168, 38);
        btnDurdur.Enabled = false;
        btnDurdur.Text = "Sunucuyu Durdur";
        btnDurdur.Click += BtnDurdur_Click;

        btnKaydetLog.Variant = StudioButtonVariant.Secondary;
        btnKaydetLog.Glyph = StudioGlyph.Export;
        btnKaydetLog.Location = new Point(774, 12);
        btnKaydetLog.Size = new Size(176, 38);
        btnKaydetLog.Text = "Geçmişi Kaydet";
        btnKaydetLog.Click += BtnKaydetLog_Click;

        txtDuyuru.Location = new Point(14, 58);
        txtDuyuru.Size = new Size(760, 38);
        txtDuyuru.PlaceholderText = "Tüm bağlı istemcilere sistem duyurusu gönder...";
        txtDuyuru.Enabled = false;
        txtDuyuru.InputKeyDown += TxtDuyuru_KeyDown;

        btnDuyuru.Variant = StudioButtonVariant.Primary;
        btnDuyuru.Glyph = StudioGlyph.Send;
        btnDuyuru.Location = new Point(784, 58);
        btnDuyuru.Size = new Size(162, 38);
        btnDuyuru.Enabled = false;
        btnDuyuru.Text = "Duyuru Gönder";
        btnDuyuru.Click += BtnDuyuru_Click;

        // SplitContainer
        splitAna.Dock = DockStyle.Fill;
        splitAna.BackColor = StudioTheme.AppCanvas;
        splitAna.SplitterDistance = 320;
        splitAna.SplitterWidth = 14;
        splitAna.Panel1.BackColor = StudioTheme.AppCanvas;
        splitAna.Panel1.Padding = new Padding(0, 12, 0, 0);
        splitAna.Panel2.BackColor = StudioTheme.AppCanvas;
        splitAna.Panel2.Padding = new Padding(0, 12, 0, 0);
        splitAna.Panel1.Controls.Add(cardIstemciler);
        splitAna.Panel2.Controls.Add(cardLog);

        cardIstemciler.Dock = DockStyle.Fill;
        cardIstemciler.Padding = new Padding(14);
        cardIstemciler.Controls.Add(lstIstemciler);
        cardIstemciler.Controls.Add(lblIstemciler);

        lblIstemciler.Dock = DockStyle.Top;
        lblIstemciler.Height = 28;
        lblIstemciler.Font = new Font("Segoe UI", 10.5F, FontStyle.Bold);
        lblIstemciler.ForeColor = StudioTheme.TextPrimary;
        lblIstemciler.Text = "Bağlı İstemciler (0)";

        lstIstemciler.Dock = DockStyle.Fill;
        lstIstemciler.BorderStyle = BorderStyle.None;
        lstIstemciler.BackColor = StudioTheme.CardSurface;
        lstIstemciler.DrawMode = DrawMode.OwnerDrawFixed;
        lstIstemciler.ItemHeight = 46;
        lstIstemciler.IntegralHeight = false;
        lstIstemciler.DrawItem += LstIstemciler_DrawItem;

        cardLog.Dock = DockStyle.Fill;
        cardLog.Padding = new Padding(14);
        cardLog.Controls.Add(rtbLog);
        cardLog.Controls.Add(lblLog);

        lblLog.Dock = DockStyle.Top;
        lblLog.Height = 28;
        lblLog.Font = new Font("Segoe UI", 10.5F, FontStyle.Bold);
        lblLog.ForeColor = StudioTheme.TextPrimary;
        lblLog.Text = "Sunucu Olay ve Mesaj Kayıtları";

        rtbLog.Dock = DockStyle.Fill;
        rtbLog.BorderStyle = BorderStyle.None;
        rtbLog.BackColor = StudioTheme.InputSurface;
        rtbLog.ForeColor = StudioTheme.TextPrimary;
        rtbLog.Font = new Font("Consolas", 9.5F);
        rtbLog.ReadOnly = true;

        // MainForm
        AutoScaleDimensions = new SizeF(7F, 15F);
        AutoScaleMode = AutoScaleMode.Font;
        BackColor = StudioTheme.AppCanvas;
        ClientSize = new Size(1000, 640);
        MinimumSize = new Size(840, 520);
        Controls.Add(pnlWorkspace);
        Controls.Add(footerBar);
        Controls.Add(headerBar);
        Name = "ServerForm";
        StartPosition = FormStartPosition.CenterScreen;
        Text = "YMH 219 — TCP Chat Sunucusu";
        Load += ServerForm_Load;
        FormClosing += ServerForm_FormClosing;

        pnlWorkspace.ResumeLayout(false);
        pnlStats.ResumeLayout(false);
        cardKontrol.ResumeLayout(false);
        ((System.ComponentModel.ISupportInitialize)numPort).EndInit();
        splitAna.Panel1.ResumeLayout(false);
        splitAna.Panel2.ResumeLayout(false);
        ((System.ComponentModel.ISupportInitialize)splitAna).EndInit();
        splitAna.ResumeLayout(false);
        cardIstemciler.ResumeLayout(false);
        cardLog.ResumeLayout(false);
        ResumeLayout(false);
    }
}
