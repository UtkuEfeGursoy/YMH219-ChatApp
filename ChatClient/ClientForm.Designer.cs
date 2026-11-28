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

    private Panel pnlBaglanti = null!;
    private Label lblSunucuIp = null!;
    private TextBox txtHost = null!;
    private Label lblPort = null!;
    private NumericUpDown numPort = null!;
    private Label lblKullanici = null!;
    private TextBox txtKullaniciAdi = null!;
    private AppleButton btnBaglan = null!;
    private AppleButton btnBaglantiyiKes = null!;
    private AppleStatusBadge badgeBaglanti = null!;
    private Panel pnlTopBorder = null!;

    private SplitContainer splitAna = null!;
    private Label lblKisilerBaslik = null!;
    private ListBox lstKullanicilar = null!;
    private AppleButton btnSohbetKaydet = null!;

    private Panel pnlSagWrapper = null!;
    private AppleCardPanel cardSohbet = null!;
    private Label lblSohbetBaslik = null!;
    private RichTextBox rtbMesajlar = null!;
    private Panel pnlGonderBar = null!;
    private TextBox txtMesaj = null!;
    private AppleButton btnGonder = null!;

    private StatusStrip statusStrip1 = null!;
    private ToolStripStatusLabel lblDurum = null!;

    private void InitializeComponent()
    {
        pnlBaglanti = new Panel();
        lblSunucuIp = new Label();
        txtHost = new TextBox();
        lblPort = new Label();
        numPort = new NumericUpDown();
        lblKullanici = new Label();
        txtKullaniciAdi = new TextBox();
        btnBaglan = new AppleButton();
        btnBaglantiyiKes = new AppleButton();
        badgeBaglanti = new AppleStatusBadge();
        pnlTopBorder = new Panel();

        splitAna = new SplitContainer();
        lblKisilerBaslik = new Label();
        lstKullanicilar = new ListBox();
        btnSohbetKaydet = new AppleButton();

        pnlSagWrapper = new Panel();
        cardSohbet = new AppleCardPanel();
        lblSohbetBaslik = new Label();
        rtbMesajlar = new RichTextBox();
        pnlGonderBar = new Panel();
        txtMesaj = new TextBox();
        btnGonder = new AppleButton();

        statusStrip1 = new StatusStrip();
        lblDurum = new ToolStripStatusLabel();

        pnlBaglanti.SuspendLayout();
        ((System.ComponentModel.ISupportInitialize)numPort).BeginInit();
        ((System.ComponentModel.ISupportInitialize)splitAna).BeginInit();
        splitAna.Panel1.SuspendLayout();
        splitAna.Panel2.SuspendLayout();
        splitAna.SuspendLayout();
        pnlSagWrapper.SuspendLayout();
        cardSohbet.SuspendLayout();
        pnlGonderBar.SuspendLayout();
        statusStrip1.SuspendLayout();
        SuspendLayout();

        // Top Connection Bar
        pnlBaglanti.Dock = DockStyle.Top;
        pnlBaglanti.BackColor = AppleTheme.WindowBackground;
        pnlBaglanti.Size = new Size(980, 62);
        pnlBaglanti.Padding = new Padding(14, 12, 14, 10);
        pnlBaglanti.Controls.AddRange(new Control[]
        {
            lblSunucuIp, txtHost, lblPort, numPort, lblKullanici, txtKullaniciAdi, btnBaglan, btnBaglantiyiKes, badgeBaglanti
        });

        lblSunucuIp.Location = new Point(14, 20);
        lblSunucuIp.Size = new Size(34, 22);
        lblSunucuIp.Font = AppleTheme.FontBody;
        lblSunucuIp.ForeColor = AppleTheme.TextSecondary;
        lblSunucuIp.Text = "IP:";

        txtHost.Location = new Point(48, 17);
        txtHost.Size = new Size(118, 26);
        txtHost.Font = AppleTheme.FontBody;
        txtHost.Text = "127.0.0.1";

        lblPort.Location = new Point(176, 20);
        lblPort.Size = new Size(40, 22);
        lblPort.Font = AppleTheme.FontBody;
        lblPort.ForeColor = AppleTheme.TextSecondary;
        lblPort.Text = "Port:";

        numPort.Location = new Point(218, 17);
        numPort.Size = new Size(76, 26);
        numPort.Font = AppleTheme.FontBody;
        numPort.Minimum = 1024;
        numPort.Maximum = 65535;
        numPort.Value = 5000;

        lblKullanici.Location = new Point(304, 20);
        lblKullanici.Size = new Size(88, 22);
        lblKullanici.Font = AppleTheme.FontBody;
        lblKullanici.ForeColor = AppleTheme.TextSecondary;
        lblKullanici.Text = "Kullanıcı Adı:";

        txtKullaniciAdi.Location = new Point(395, 17);
        txtKullaniciAdi.Size = new Size(140, 26);
        txtKullaniciAdi.Font = AppleTheme.FontBody;
        txtKullaniciAdi.Text = "Utku";

        btnBaglan.Variant = AppleButtonVariant.Primary;
        btnBaglan.Location = new Point(546, 13);
        btnBaglan.Size = new Size(92, 34);
        btnBaglan.Text = "Bağlan";
        btnBaglan.Click += BtnBaglan_Click;

        btnBaglantiyiKes.Variant = AppleButtonVariant.Destructive;
        btnBaglantiyiKes.Location = new Point(646, 13);
        btnBaglantiyiKes.Size = new Size(118, 34);
        btnBaglantiyiKes.Enabled = false;
        btnBaglantiyiKes.Text = "Bağlantıyı Kes";
        btnBaglantiyiKes.Click += BtnBaglantiyiKes_Click;

        badgeBaglanti.Anchor = AnchorStyles.Top | AnchorStyles.Right;
        badgeBaglanti.Location = new Point(774, 16);
        badgeBaglanti.Size = new Size(192, 28);
        badgeBaglanti.Text = "Bağlı Değil";

        pnlTopBorder.Dock = DockStyle.Top;
        pnlTopBorder.Height = 1;
        pnlTopBorder.BackColor = AppleTheme.HairlineBorder;

        // SplitContainer (Apple Messages sidebar + conversation card)
        splitAna.Dock = DockStyle.Fill;
        splitAna.Location = new Point(0, 63);
        splitAna.Size = new Size(980, 520);
        splitAna.SplitterDistance = 260;
        splitAna.SplitterWidth = 1;
        splitAna.BackColor = AppleTheme.HairlineBorder;
        splitAna.Panel1.BackColor = AppleTheme.SidebarBackground;
        splitAna.Panel1.Padding = new Padding(14);
        splitAna.Panel2.BackColor = AppleTheme.WindowBackground;
        splitAna.Panel2.Padding = new Padding(16);

        splitAna.Panel1.Controls.Add(lstKullanicilar);
        splitAna.Panel1.Controls.Add(lblKisilerBaslik);
        splitAna.Panel1.Controls.Add(btnSohbetKaydet);

        lblKisilerBaslik.Dock = DockStyle.Top;
        lblKisilerBaslik.Height = 32;
        lblKisilerBaslik.Font = AppleTheme.FontSection;
        lblKisilerBaslik.ForeColor = AppleTheme.TextPrimary;
        lblKisilerBaslik.Text = "Kişiler / Odalar";

        lstKullanicilar.Dock = DockStyle.Fill;
        lstKullanicilar.BorderStyle = BorderStyle.None;
        lstKullanicilar.BackColor = AppleTheme.SidebarBackground;
        lstKullanicilar.ForeColor = AppleTheme.TextPrimary;
        lstKullanicilar.Font = AppleTheme.FontBody;
        lstKullanicilar.ItemHeight = 26;
        lstKullanicilar.IntegralHeight = false;
        lstKullanicilar.SelectedIndexChanged += LstKullanicilar_SelectedIndexChanged;

        btnSohbetKaydet.Variant = AppleButtonVariant.Secondary;
        btnSohbetKaydet.Dock = DockStyle.Bottom;
        btnSohbetKaydet.Height = 36;
        btnSohbetKaydet.Text = "Sohbeti Kaydet (.txt)";
        btnSohbetKaydet.Click += BtnSohbetKaydet_Click;

        // Right Conversation Card
        splitAna.Panel2.Controls.Add(pnlSagWrapper);
        pnlSagWrapper.Dock = DockStyle.Fill;
        pnlSagWrapper.BackColor = AppleTheme.WindowBackground;
        pnlSagWrapper.Controls.Add(cardSohbet);

        cardSohbet.Dock = DockStyle.Fill;
        cardSohbet.Padding = new Padding(16, 14, 16, 14);
        cardSohbet.Controls.Add(rtbMesajlar);
        cardSohbet.Controls.Add(lblSohbetBaslik);
        cardSohbet.Controls.Add(pnlGonderBar);

        lblSohbetBaslik.Dock = DockStyle.Top;
        lblSohbetBaslik.Height = 30;
        lblSohbetBaslik.Font = AppleTheme.FontSection;
        lblSohbetBaslik.ForeColor = AppleTheme.TextPrimary;
        lblSohbetBaslik.Text = "Alıcı: Herkes (Genel Oda)";

        rtbMesajlar.Dock = DockStyle.Fill;
        rtbMesajlar.BorderStyle = BorderStyle.None;
        rtbMesajlar.BackColor = AppleTheme.CardBackground;
        rtbMesajlar.ForeColor = AppleTheme.TextPrimary;
        rtbMesajlar.Font = new Font("Segoe UI", 10F);
        rtbMesajlar.ReadOnly = true;

        pnlGonderBar.Dock = DockStyle.Bottom;
        pnlGonderBar.BackColor = AppleTheme.CardBackground;
        pnlGonderBar.Size = new Size(650, 48);
        pnlGonderBar.Padding = new Padding(0, 10, 0, 0);
        pnlGonderBar.Controls.Add(txtMesaj);
        pnlGonderBar.Controls.Add(btnGonder);
        pnlGonderBar.Resize += (_, _) =>
        {
            btnGonder.Left = pnlGonderBar.ClientSize.Width - btnGonder.Width;
            txtMesaj.Width = Math.Max(120, btnGonder.Left - 10);
        };

        txtMesaj.Location = new Point(0, 14);
        txtMesaj.Size = new Size(520, 28);
        txtMesaj.Font = new Font("Segoe UI", 10F);
        txtMesaj.PlaceholderText = "Mesajınızı yazın...";
        txtMesaj.Enabled = false;
        txtMesaj.KeyDown += TxtMesaj_KeyDown;

        btnGonder.Variant = AppleButtonVariant.Primary;
        btnGonder.Location = new Point(530, 10);
        btnGonder.Size = new Size(120, 36);
        btnGonder.Enabled = false;
        btnGonder.Text = "Mesaj Gönder";
        btnGonder.Click += BtnGonder_Click;

        statusStrip1.BackColor = AppleTheme.WindowBackground;
        statusStrip1.ForeColor = AppleTheme.TextSecondary;
        statusStrip1.Items.Add(lblDurum);
        lblDurum.Spring = true;
        lblDurum.TextAlign = ContentAlignment.MiddleLeft;
        lblDurum.Text = "Bağlantı bekleniyor...";

        AutoScaleDimensions = new SizeF(7F, 15F);
        AutoScaleMode = AutoScaleMode.Font;
        BackColor = AppleTheme.WindowBackground;
        ClientSize = new Size(980, 610);
        MinimumSize = new Size(820, 480);
        Controls.Add(splitAna);
        Controls.Add(pnlTopBorder);
        Controls.Add(pnlBaglanti);
        Controls.Add(statusStrip1);
        Name = "ClientForm";
        StartPosition = FormStartPosition.CenterScreen;
        Text = "YMH 219 — Chat İstemcisi (Apple Messages Mimarisi)";
        Load += ClientForm_Load;
        FormClosing += ClientForm_FormClosing;

        pnlBaglanti.ResumeLayout(false);
        pnlBaglanti.PerformLayout();
        ((System.ComponentModel.ISupportInitialize)numPort).EndInit();
        splitAna.Panel1.ResumeLayout(false);
        splitAna.Panel2.ResumeLayout(false);
        ((System.ComponentModel.ISupportInitialize)splitAna).EndInit();
        splitAna.ResumeLayout(false);
        pnlSagWrapper.ResumeLayout(false);
        cardSohbet.ResumeLayout(false);
        pnlGonderBar.ResumeLayout(false);
        pnlGonderBar.PerformLayout();
        statusStrip1.ResumeLayout(false);
        statusStrip1.PerformLayout();
        ResumeLayout(false);
        PerformLayout();
    }
}
