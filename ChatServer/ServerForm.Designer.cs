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

    private Panel pnlHeader = null!;
    private Label lblTitle = null!;
    private AppleStatusBadge badgeDurum = null!;
    private Panel pnlHeaderBorder = null!;
    private Panel pnlMain = null!;
    private AppleCardPanel cardKontrol = null!;
    private Label lblPort = null!;
    private NumericUpDown numPort = null!;
    private AppleButton btnBaslat = null!;
    private AppleButton btnDurdur = null!;
    private AppleButton btnKaydetLog = null!;
    private SplitContainer splitAna = null!;
    private AppleCardPanel cardIstemciler = null!;
    private Label lblIstemciler = null!;
    private ListBox lstIstemciler = null!;
    private AppleCardPanel cardLog = null!;
    private Label lblLog = null!;
    private RichTextBox rtbLog = null!;
    private StatusStrip statusStrip1 = null!;
    private ToolStripStatusLabel lblAltBilgi = null!;

    private void InitializeComponent()
    {
        pnlHeader = new Panel();
        lblTitle = new Label();
        badgeDurum = new AppleStatusBadge();
        pnlHeaderBorder = new Panel();
        pnlMain = new Panel();
        cardKontrol = new AppleCardPanel();
        lblPort = new Label();
        numPort = new NumericUpDown();
        btnBaslat = new AppleButton();
        btnDurdur = new AppleButton();
        btnKaydetLog = new AppleButton();
        splitAna = new SplitContainer();
        cardIstemciler = new AppleCardPanel();
        lblIstemciler = new Label();
        lstIstemciler = new ListBox();
        cardLog = new AppleCardPanel();
        lblLog = new Label();
        rtbLog = new RichTextBox();
        statusStrip1 = new StatusStrip();
        lblAltBilgi = new ToolStripStatusLabel();

        pnlHeader.SuspendLayout();
        pnlMain.SuspendLayout();
        cardKontrol.SuspendLayout();
        ((System.ComponentModel.ISupportInitialize)numPort).BeginInit();
        ((System.ComponentModel.ISupportInitialize)splitAna).BeginInit();
        splitAna.Panel1.SuspendLayout();
        splitAna.Panel2.SuspendLayout();
        splitAna.SuspendLayout();
        cardIstemciler.SuspendLayout();
        cardLog.SuspendLayout();
        statusStrip1.SuspendLayout();
        SuspendLayout();

        pnlHeader.Dock = DockStyle.Top;
        pnlHeader.BackColor = AppleTheme.WindowBackground;
        pnlHeader.Size = new Size(920, 58);
        pnlHeader.Padding = new Padding(16, 12, 16, 10);
        pnlHeader.Controls.Add(badgeDurum);
        pnlHeader.Controls.Add(lblTitle);

        lblTitle.Location = new Point(16, 15);
        lblTitle.Size = new Size(340, 28);
        lblTitle.Font = AppleTheme.FontTitle;
        lblTitle.ForeColor = AppleTheme.TextPrimary;
        lblTitle.Text = "TCP Sohbet Sunucusu";

        badgeDurum.Anchor = AnchorStyles.Top | AnchorStyles.Right;
        badgeDurum.Location = new Point(688, 15);
        badgeDurum.Size = new Size(216, 28);
        badgeDurum.Text = "Sunucu Kapalı";

        pnlHeaderBorder.Dock = DockStyle.Top;
        pnlHeaderBorder.Height = 1;
        pnlHeaderBorder.BackColor = AppleTheme.HairlineBorder;

        pnlMain.Dock = DockStyle.Fill;
        pnlMain.BackColor = AppleTheme.WindowBackground;
        pnlMain.Padding = new Padding(16, 12, 16, 12);
        pnlMain.Controls.Add(splitAna);
        pnlMain.Controls.Add(cardKontrol);

        cardKontrol.Dock = DockStyle.Top;
        cardKontrol.Size = new Size(888, 62);
        cardKontrol.Padding = new Padding(14, 12, 14, 12);
        cardKontrol.Controls.AddRange(new Control[] { lblPort, numPort, btnBaslat, btnDurdur, btnKaydetLog });

        lblPort.Location = new Point(14, 19);
        lblPort.Size = new Size(46, 24);
        lblPort.Font = AppleTheme.FontBody;
        lblPort.ForeColor = AppleTheme.TextSecondary;
        lblPort.Text = "Port:";

        numPort.Location = new Point(62, 16);
        numPort.Size = new Size(86, 26);
        numPort.Font = AppleTheme.FontBody;
        numPort.Minimum = 1024;
        numPort.Maximum = 65535;
        numPort.Value = 5000;

        btnBaslat.Variant = AppleButtonVariant.Success;
        btnBaslat.Location = new Point(164, 13);
        btnBaslat.Size = new Size(148, 36);
        btnBaslat.Text = "Sunucuyu Başlat";
        btnBaslat.Click += BtnBaslat_Click;

        btnDurdur.Variant = AppleButtonVariant.Destructive;
        btnDurdur.Location = new Point(322, 13);
        btnDurdur.Size = new Size(140, 36);
        btnDurdur.Enabled = false;
        btnDurdur.Text = "Sunucuyu Durdur";
        btnDurdur.Click += BtnDurdur_Click;

        btnKaydetLog.Variant = AppleButtonVariant.Secondary;
        btnKaydetLog.Anchor = AnchorStyles.Top | AnchorStyles.Right;
        btnKaydetLog.Location = new Point(714, 13);
        btnKaydetLog.Size = new Size(160, 36);
        btnKaydetLog.Text = "Geçmişi Kaydet (.txt)";
        btnKaydetLog.Click += BtnKaydetLog_Click;

        splitAna.Dock = DockStyle.Fill;
        splitAna.Location = new Point(16, 86);
        splitAna.Size = new Size(888, 430);
        splitAna.SplitterDistance = 300;
        splitAna.SplitterWidth = 12;
        splitAna.BackColor = AppleTheme.WindowBackground;
        splitAna.Panel1.BackColor = AppleTheme.WindowBackground;
        splitAna.Panel1.Padding = new Padding(0, 12, 0, 0);
        splitAna.Panel2.BackColor = AppleTheme.WindowBackground;
        splitAna.Panel2.Padding = new Padding(0, 12, 0, 0);
        splitAna.Panel1.Controls.Add(cardIstemciler);
        splitAna.Panel2.Controls.Add(cardLog);

        cardIstemciler.Dock = DockStyle.Fill;
        cardIstemciler.Padding = new Padding(14, 12, 14, 12);
        cardIstemciler.Controls.Add(lstIstemciler);
        cardIstemciler.Controls.Add(lblIstemciler);

        lblIstemciler.Dock = DockStyle.Top;
        lblIstemciler.Height = 28;
        lblIstemciler.Font = AppleTheme.FontSection;
        lblIstemciler.ForeColor = AppleTheme.TextPrimary;
        lblIstemciler.Text = "Bağlı İstemciler (0)";

        lstIstemciler.Dock = DockStyle.Fill;
        lstIstemciler.BorderStyle = BorderStyle.None;
        lstIstemciler.BackColor = AppleTheme.CardBackground;
        lstIstemciler.ForeColor = AppleTheme.TextPrimary;
        lstIstemciler.Font = AppleTheme.FontBody;
        lstIstemciler.IntegralHeight = false;

        cardLog.Dock = DockStyle.Fill;
        cardLog.Padding = new Padding(14, 12, 14, 12);
        cardLog.Controls.Add(rtbLog);
        cardLog.Controls.Add(lblLog);

        lblLog.Dock = DockStyle.Top;
        lblLog.Height = 28;
        lblLog.Font = AppleTheme.FontSection;
        lblLog.ForeColor = AppleTheme.TextPrimary;
        lblLog.Text = "Sunucu Olay ve Mesaj Kayıtları";

        rtbLog.Dock = DockStyle.Fill;
        rtbLog.BorderStyle = BorderStyle.None;
        rtbLog.BackColor = AppleTheme.CardBackground;
        rtbLog.ForeColor = AppleTheme.TextPrimary;
        rtbLog.Font = new Font("Consolas", 9.5F);
        rtbLog.ReadOnly = true;

        statusStrip1.BackColor = AppleTheme.WindowBackground;
        statusStrip1.ForeColor = AppleTheme.TextSecondary;
        statusStrip1.Items.Add(lblAltBilgi);
        lblAltBilgi.Spring = true;
        lblAltBilgi.TextAlign = ContentAlignment.MiddleLeft;
        lblAltBilgi.Text = "Hazır — Başlatmak için port seçip 'Sunucuyu Başlat' butonuna basın.";

        AutoScaleDimensions = new SizeF(7F, 15F);
        AutoScaleMode = AutoScaleMode.Font;
        BackColor = AppleTheme.WindowBackground;
        ClientSize = new Size(920, 560);
        MinimumSize = new Size(780, 460);
        Controls.Add(pnlMain);
        Controls.Add(pnlHeaderBorder);
        Controls.Add(pnlHeader);
        Controls.Add(statusStrip1);
        Name = "ServerForm";
        StartPosition = FormStartPosition.CenterScreen;
        Text = "YMH 219 — Chat Sunucusu (Apple Console Mimarisi)";
        Load += ServerForm_Load;
        FormClosing += ServerForm_FormClosing;

        pnlHeader.ResumeLayout(false);
        pnlMain.ResumeLayout(false);
        cardKontrol.ResumeLayout(false);
        ((System.ComponentModel.ISupportInitialize)numPort).EndInit();
        splitAna.Panel1.ResumeLayout(false);
        splitAna.Panel2.ResumeLayout(false);
        ((System.ComponentModel.ISupportInitialize)splitAna).EndInit();
        splitAna.ResumeLayout(false);
        cardIstemciler.ResumeLayout(false);
        cardLog.ResumeLayout(false);
        statusStrip1.ResumeLayout(false);
        statusStrip1.PerformLayout();
        ResumeLayout(false);
        PerformLayout();
    }
}
