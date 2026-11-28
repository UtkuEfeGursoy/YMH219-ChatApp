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

    // Left Dark NOC Rail (Zero top header bar!)
    private Panel pnlNocRail = null!;
    private Label lblBrand = null!;
    private Label lblStateBadge = null!;
    private Label lblPort = null!;
    private NumericUpDown numPort = null!;
    private NocButton btnBaslat = null!;
    private NocButton btnDurdur = null!;
    private NocKpiTile tilePort = null!;
    private NocKpiTile tileIstemci = null!;
    private NocKpiTile tileMesaj = null!;
    private Label lblIstemciler = null!;
    private ListBox lstIstemciler = null!;
    private NocButton btnKaydetLog = null!;

    // Right Packet & Event Terminal
    private Panel pnlTerminal = null!;
    private Label lblLogHeader = null!;
    private RichTextBox rtbLog = null!;
    private Panel pnlAnnouncement = null!;
    private NocTextInput txtDuyuru = null!;
    private NocButton btnDuyuru = null!;

    private void InitializeComponent()
    {
        pnlNocRail = new Panel();
        lblBrand = new Label();
        lblStateBadge = new Label();
        lblPort = new Label();
        numPort = new NumericUpDown();
        btnBaslat = new NocButton();
        btnDurdur = new NocButton();
        tilePort = new NocKpiTile();
        tileIstemci = new NocKpiTile();
        tileMesaj = new NocKpiTile();
        lblIstemciler = new Label();
        lstIstemciler = new ListBox();
        btnKaydetLog = new NocButton();

        pnlTerminal = new Panel();
        lblLogHeader = new Label();
        rtbLog = new RichTextBox();
        pnlAnnouncement = new Panel();
        txtDuyuru = new NocTextInput();
        btnDuyuru = new NocButton();

        pnlNocRail.SuspendLayout();
        ((System.ComponentModel.ISupportInitialize)numPort).BeginInit();
        pnlTerminal.SuspendLayout();
        pnlAnnouncement.SuspendLayout();
        SuspendLayout();

        // Left NOC Rail
        pnlNocRail.Dock = DockStyle.Left;
        pnlNocRail.Width = 300;
        pnlNocRail.BackColor = NocTheme.RailBg;
        pnlNocRail.Padding = new Padding(16);
        pnlNocRail.Controls.AddRange(new Control[]
        {
            lblBrand, lblStateBadge, lblPort, numPort,
            btnBaslat, btnDurdur,
            tilePort, tileIstemci, tileMesaj,
            lblIstemciler, lstIstemciler, btnKaydetLog
        });
        pnlNocRail.Resize += (_, _) =>
        {
            btnKaydetLog.Top = pnlNocRail.ClientSize.Height - btnKaydetLog.Height - 16;
            lstIstemciler.Height = Math.Max(80, btnKaydetLog.Top - lstIstemciler.Top - 12);
        };

        lblBrand.Location = new Point(16, 16);
        lblBrand.Size = new Size(268, 24);
        lblBrand.Font = new Font("Consolas", 11.5F, FontStyle.Bold);
        lblBrand.ForeColor = NocTheme.Cyan;
        lblBrand.Text = "PULSE NOC // TCP SERVER";

        lblStateBadge.Location = new Point(16, 44);
        lblStateBadge.Size = new Size(268, 26);
        lblStateBadge.Font = new Font("Segoe UI", 8.5F, FontStyle.Bold);
        lblStateBadge.BackColor = NocTheme.RoseSoft;
        lblStateBadge.ForeColor = Color.FromArgb(254, 205, 211);
        lblStateBadge.TextAlign = ContentAlignment.MiddleCenter;
        lblStateBadge.Text = "SUNUCU KAPALI";

        lblPort.Location = new Point(16, 86);
        lblPort.Size = new Size(74, 22);
        lblPort.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
        lblPort.ForeColor = NocTheme.TextDim;
        lblPort.Text = "Port No:";

        numPort.Location = new Point(92, 83);
        numPort.Size = new Size(192, 26);
        numPort.BackColor = NocTheme.InputBg;
        numPort.ForeColor = NocTheme.TextBright;
        numPort.Font = new Font("Consolas", 9.5F);
        numPort.Minimum = 1024;
        numPort.Maximum = 65535;
        numPort.Value = 5000;

        btnBaslat.Variant = NocVariant.Emerald;
        btnBaslat.Glyph = NocGlyph.Play;
        btnBaslat.Location = new Point(16, 118);
        btnBaslat.Size = new Size(130, 36);
        btnBaslat.Text = "Başlat";
        btnBaslat.Click += BtnBaslat_Click;

        btnDurdur.Variant = NocVariant.Rose;
        btnDurdur.Glyph = NocGlyph.Stop;
        btnDurdur.Location = new Point(154, 118);
        btnDurdur.Size = new Size(130, 36);
        btnDurdur.Enabled = false;
        btnDurdur.Text = "Durdur";
        btnDurdur.Click += BtnDurdur_Click;

        tilePort.Location = new Point(16, 166);
        tilePort.Size = new Size(268, 52);
        tilePort.AccentColor = NocTheme.Cyan;
        tilePort.Caption = "Dinlenen Port";
        tilePort.ValueText = "5000";

        tileIstemci.Location = new Point(16, 224);
        tileIstemci.Size = new Size(268, 52);
        tileIstemci.AccentColor = NocTheme.Emerald;
        tileIstemci.Caption = "Aktif İstemci";
        tileIstemci.ValueText = "0";

        tileMesaj.Location = new Point(16, 282);
        tileMesaj.Size = new Size(268, 52);
        tileMesaj.AccentColor = NocTheme.Violet;
        tileMesaj.Caption = "Kayıtlı Olay";
        tileMesaj.ValueText = "0";

        lblIstemciler.Location = new Point(16, 346);
        lblIstemciler.Size = new Size(268, 20);
        lblIstemciler.Font = new Font("Segoe UI", 8.5F, FontStyle.Bold);
        lblIstemciler.ForeColor = NocTheme.Cyan;
        lblIstemciler.Text = "BAĞLI İSTEMCİLER (0)";

        lstIstemciler.Location = new Point(16, 370);
        lstIstemciler.Size = new Size(268, 210);
        lstIstemciler.BorderStyle = BorderStyle.None;
        lstIstemciler.BackColor = NocTheme.RailBg;
        lstIstemciler.DrawMode = DrawMode.OwnerDrawFixed;
        lstIstemciler.ItemHeight = 46;
        lstIstemciler.IntegralHeight = false;
        lstIstemciler.DrawItem += LstIstemciler_DrawItem;

        btnKaydetLog.Variant = NocVariant.Ghost;
        btnKaydetLog.Glyph = NocGlyph.Export;
        btnKaydetLog.Location = new Point(16, 594);
        btnKaydetLog.Size = new Size(268, 36);
        btnKaydetLog.Text = "Log Kaydını Dışa Aktar (.txt)";
        btnKaydetLog.Click += BtnKaydetLog_Click;

        // Right Packet Terminal
        pnlTerminal.Dock = DockStyle.Fill;
        pnlTerminal.BackColor = NocTheme.ConsoleBg;
        pnlTerminal.Padding = new Padding(16, 14, 16, 16);
        pnlTerminal.Controls.Add(rtbLog);
        pnlTerminal.Controls.Add(lblLogHeader);
        pnlTerminal.Controls.Add(pnlAnnouncement);

        lblLogHeader.Dock = DockStyle.Top;
        lblLogHeader.Height = 28;
        lblLogHeader.Font = new Font("Consolas", 9.5F, FontStyle.Bold);
        lblLogHeader.ForeColor = NocTheme.Cyan;
        lblLogHeader.Text = ">> SUNUCU OLAY VE PAKET YAYIN KONSOLU";

        rtbLog.Dock = DockStyle.Fill;
        rtbLog.BorderStyle = BorderStyle.None;
        rtbLog.BackColor = NocTheme.ConsoleBg;
        rtbLog.ForeColor = NocTheme.TextBright;
        rtbLog.Font = new Font("Consolas", 9.5F);
        rtbLog.ReadOnly = true;

        pnlAnnouncement.Dock = DockStyle.Bottom;
        pnlAnnouncement.Height = 54;
        pnlAnnouncement.BackColor = NocTheme.RailBg;
        pnlAnnouncement.Padding = new Padding(10);
        pnlAnnouncement.Controls.Add(txtDuyuru);
        pnlAnnouncement.Controls.Add(btnDuyuru);
        pnlAnnouncement.Resize += (_, _) =>
        {
            btnDuyuru.Left = pnlAnnouncement.ClientSize.Width - btnDuyuru.Width - 10;
            txtDuyuru.Width = Math.Max(160, btnDuyuru.Left - 20);
        };

        txtDuyuru.Location = new Point(10, 9);
        txtDuyuru.Size = new Size(490, 36);
        txtDuyuru.PlaceholderText = "Tüm bağlı istemcilere sistem duyurusu yayınla...";
        txtDuyuru.Enabled = false;
        txtDuyuru.InputKeyDown += TxtDuyuru_KeyDown;

        btnDuyuru.Variant = NocVariant.Cyan;
        btnDuyuru.Glyph = NocGlyph.Send;
        btnDuyuru.Location = new Point(510, 9);
        btnDuyuru.Size = new Size(148, 36);
        btnDuyuru.Enabled = false;
        btnDuyuru.Text = "Duyuru Gönder";
        btnDuyuru.Click += BtnDuyuru_Click;

        // ServerForm
        AutoScaleDimensions = new SizeF(7F, 15F);
        AutoScaleMode = AutoScaleMode.Font;
        BackColor = NocTheme.ConsoleBg;
        ClientSize = new Size(1000, 640);
        MinimumSize = new Size(840, 520);
        Controls.Add(pnlTerminal);
        Controls.Add(pnlNocRail);
        Name = "ServerForm";
        StartPosition = FormStartPosition.CenterScreen;
        Text = "YMH 219 — Pulse NOC TCP Sunucusu";
        Load += ServerForm_Load;
        FormClosing += ServerForm_FormClosing;

        pnlNocRail.ResumeLayout(false);
        ((System.ComponentModel.ISupportInitialize)numPort).EndInit();
        pnlTerminal.ResumeLayout(false);
        pnlAnnouncement.ResumeLayout(false);
        ResumeLayout(false);
    }
}
