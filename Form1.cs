namespace VeresiyeTakip;

using Microsoft.Data.SqlClient;
using System.Data;

public partial class Form1 : Form
{
    private TextBox txtMusteriAd = null!;
    private TextBox txtTelefon = null!;
    private TextBox txtArama = null!;
    private TextBox txtAciklama = null!;
    private NumericUpDown nudLimit = null!;
    private NumericUpDown nudBorc = null!;
    private NumericUpDown nudTahsilat = null!;
    private DataGridView dgvMusteriler = null!;
    private DataGridView dgvHareketler = null!;
    private Label lblSeciliMusteri = null!;
    private bool borcaGoreSirala = false;

    public Form1()
    {
        InitializeComponent();
        Veritabani.Hazirla();
        ArayuzuOlustur();
        MusterileriListele();
    }

    private void ArayuzuOlustur()
    {
        Text = "Veresiye Takip";
        Width = 1050;
        Height = 650;
        StartPosition = FormStartPosition.CenterScreen;

        var anaPanel = new TableLayoutPanel
        {
            Dock = DockStyle.Fill,
            ColumnCount = 2,
            RowCount = 2,
            Padding = new Padding(12)
        };
        anaPanel.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 42));
        anaPanel.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 58));
        anaPanel.RowStyles.Add(new RowStyle(SizeType.Absolute, 220));
        anaPanel.RowStyles.Add(new RowStyle(SizeType.Percent, 100));
        Controls.Add(anaPanel);

        anaPanel.Controls.Add(MusteriEklemePaneli(), 0, 0);
        anaPanel.Controls.Add(IslemPaneli(), 1, 0);

        dgvMusteriler = GridOlustur();
        dgvMusteriler.SelectionChanged += (_, _) => HareketleriListele();
        anaPanel.Controls.Add(dgvMusteriler, 0, 1);

        dgvHareketler = GridOlustur();
        anaPanel.Controls.Add(dgvHareketler, 1, 1);
    }

    private GroupBox MusteriEklemePaneli()
    {
        var grup = new GroupBox { Text = "Musteri Ekle", Dock = DockStyle.Fill };

        var panel = new TableLayoutPanel
        {
            Dock = DockStyle.Fill,
            ColumnCount = 2,
            RowCount = 6,
            Padding = new Padding(10)
        };
        panel.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 120));
        panel.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));

        txtMusteriAd = new TextBox { Dock = DockStyle.Fill };
        txtTelefon = new TextBox { Dock = DockStyle.Fill };
        txtArama = new TextBox { Dock = DockStyle.Fill };
        txtArama.TextChanged += (_, _) => MusterileriListele();
        nudLimit = ParaKutusu();
        nudLimit.Value = 1000;

        var btnEkle = new Button { Text = "Kaydet", Dock = DockStyle.Right, Width = 110 };
        btnEkle.Click += (_, _) => MusteriEkle();
        var btnSil = new Button { Text = "Secili Musteriyi Sil", Dock = DockStyle.Fill };
        btnSil.Click += (_, _) => MusteriSil();
        var btnSirala = new Button { Text = "Borca Gore Sirala", Dock = DockStyle.Right, Width = 160 };
        btnSirala.Click += (_, _) =>
        {
            borcaGoreSirala = true;
            MusterileriListele();
        };

        panel.Controls.Add(new Label { Text = "Ad Soyad:", AutoSize = true, Anchor = AnchorStyles.Left }, 0, 0);
        panel.Controls.Add(txtMusteriAd, 1, 0);
        panel.Controls.Add(new Label { Text = "Telefon:", AutoSize = true, Anchor = AnchorStyles.Left }, 0, 1);
        panel.Controls.Add(txtTelefon, 1, 1);
        panel.Controls.Add(new Label { Text = "Limit:", AutoSize = true, Anchor = AnchorStyles.Left }, 0, 2);
        panel.Controls.Add(nudLimit, 1, 2);
        panel.Controls.Add(btnSil, 0, 3);
        panel.Controls.Add(btnEkle, 1, 3);
        panel.Controls.Add(new Label { Text = "Ara:", AutoSize = true, Anchor = AnchorStyles.Left }, 0, 4);
        panel.Controls.Add(txtArama, 1, 4);
        panel.Controls.Add(btnSirala, 1, 5);

        grup.Controls.Add(panel);
        return grup;
    }

    private GroupBox IslemPaneli()
    {
        var grup = new GroupBox { Text = "Borc / Tahsilat Islemleri", Dock = DockStyle.Fill };

        var panel = new TableLayoutPanel
        {
            Dock = DockStyle.Fill,
            ColumnCount = 4,
            RowCount = 4,
            Padding = new Padding(10)
        };
        panel.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 90));
        panel.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50));
        panel.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 90));
        panel.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50));

        lblSeciliMusteri = new Label
        {
            Text = "Secili musteri yok",
            AutoSize = true,
            Font = new Font(Font, FontStyle.Bold),
            Anchor = AnchorStyles.Left
        };

        nudBorc = ParaKutusu();
        nudTahsilat = ParaKutusu();
        txtAciklama = new TextBox { Dock = DockStyle.Fill };

        var btnBorcEkle = new Button { Text = "Borc Ekle", Dock = DockStyle.Fill };
        btnBorcEkle.Click += (_, _) => HareketEkle("Borc", nudBorc.Value);

        var btnTahsilat = new Button { Text = "Tahsilat Yap", Dock = DockStyle.Fill };
        btnTahsilat.Click += (_, _) => HareketEkle("Tahsilat", nudTahsilat.Value);

        panel.Controls.Add(lblSeciliMusteri, 0, 0);
        panel.SetColumnSpan(lblSeciliMusteri, 4);
        panel.Controls.Add(new Label { Text = "Borc:", AutoSize = true, Anchor = AnchorStyles.Left }, 0, 1);
        panel.Controls.Add(nudBorc, 1, 1);
        panel.Controls.Add(btnBorcEkle, 2, 1);
        panel.Controls.Add(new Label { Text = "Tahsilat:", AutoSize = true, Anchor = AnchorStyles.Left }, 0, 2);
        panel.Controls.Add(nudTahsilat, 1, 2);
        panel.Controls.Add(btnTahsilat, 2, 2);
        panel.Controls.Add(new Label { Text = "Aciklama:", AutoSize = true, Anchor = AnchorStyles.Left }, 0, 3);
        panel.Controls.Add(txtAciklama, 1, 3);
        panel.SetColumnSpan(txtAciklama, 3);

        grup.Controls.Add(panel);
        return grup;
    }

    private static NumericUpDown ParaKutusu()
    {
        return new NumericUpDown
        {
            DecimalPlaces = 2,
            Maximum = 1000000,
            Minimum = 0,
            Dock = DockStyle.Fill
        };
    }

    private static DataGridView GridOlustur()
    {
        return new DataGridView
        {
            Dock = DockStyle.Fill,
            ReadOnly = true,
            AllowUserToAddRows = false,
            AllowUserToDeleteRows = false,
            AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill,
            SelectionMode = DataGridViewSelectionMode.FullRowSelect,
            MultiSelect = false
        };
    }

    private void MusteriEkle()
    {
        if (string.IsNullOrWhiteSpace(txtMusteriAd.Text))
        {
            MessageBox.Show("Musteri adi bos olamaz.");
            return;
        }

        using var baglanti = new SqlConnection(Veritabani.ConnectionString);
        baglanti.Open();

        var komut = baglanti.CreateCommand();
        komut.CommandText = "INSERT INTO Musteriler (AdSoyad, Telefon, BorcLimiti, Tarih) VALUES (@ad, @telefon, @limit, @tarih)";
        komut.Parameters.AddWithValue("@ad", txtMusteriAd.Text.Trim());
        komut.Parameters.AddWithValue("@telefon", txtTelefon.Text.Trim());
        komut.Parameters.AddWithValue("@limit", nudLimit.Value);
        komut.Parameters.AddWithValue("@tarih", DateTime.Now);
        komut.ExecuteNonQuery();

        txtMusteriAd.Clear();
        txtTelefon.Clear();
        nudLimit.Value = 1000;
        MusterileriListele();
    }

    private void HareketEkle(string islemTuru, decimal tutar)
    {
        var musteriId = SeciliMusteriId();
        if (musteriId == 0)
        {
            MessageBox.Show("Once bir musteri secmelisin.");
            return;
        }

        if (tutar <= 0)
        {
            MessageBox.Show("Tutar 0'dan buyuk olmali.");
            return;
        }

        using var baglanti = new SqlConnection(Veritabani.ConnectionString);
        baglanti.Open();

        if (islemTuru == "Borc" && LimitAsildiMi(baglanti, musteriId, tutar))
            return;

        var komut = baglanti.CreateCommand();
        komut.CommandText =
            "INSERT INTO Hareketler (MusteriId, IslemTuru, Tutar, Aciklama, Tarih) VALUES (@musteriId, @tur, @tutar, @aciklama, @tarih)";
        komut.Parameters.AddWithValue("@musteriId", musteriId);
        komut.Parameters.AddWithValue("@tur", islemTuru);
        komut.Parameters.AddWithValue("@tutar", tutar);
        komut.Parameters.AddWithValue("@aciklama", txtAciklama.Text.Trim());
        komut.Parameters.AddWithValue("@tarih", DateTime.Now);
        komut.ExecuteNonQuery();

        nudBorc.Value = 0;
        nudTahsilat.Value = 0;
        txtAciklama.Clear();
        MusterileriListele();
        MusteriSec(musteriId);
    }

    private void MusteriSil()
    {
        var musteriId = SeciliMusteriId();
        if (musteriId == 0)
        {
            MessageBox.Show("Silmek icin once bir musteri secmelisin.");
            return;
        }

        var musteriAdi = dgvMusteriler.CurrentRow?.Cells["Musteri"].Value?.ToString();
        var cevap = MessageBox.Show(
            $"{musteriAdi} isimli musteri silinsin mi?",
            "Silme Onayi",
            MessageBoxButtons.YesNo,
            MessageBoxIcon.Question);

        if (cevap != DialogResult.Yes)
            return;

        using var baglanti = new SqlConnection(Veritabani.ConnectionString);
        baglanti.Open();

        var hareketSilKomutu = baglanti.CreateCommand();
        hareketSilKomutu.CommandText = "DELETE FROM Hareketler WHERE MusteriId = @musteriId";
        hareketSilKomutu.Parameters.AddWithValue("@musteriId", musteriId);
        hareketSilKomutu.ExecuteNonQuery();

        var musteriSilKomutu = baglanti.CreateCommand();
        musteriSilKomutu.CommandText = "DELETE FROM Musteriler WHERE Id = @musteriId";
        musteriSilKomutu.Parameters.AddWithValue("@musteriId", musteriId);
        musteriSilKomutu.ExecuteNonQuery();

        MusterileriListele();
    }

    private void MusterileriListele()
    {
        using var baglanti = new SqlConnection(Veritabani.ConnectionString);
        baglanti.Open();

        var komut = baglanti.CreateCommand();
        var siralama = borcaGoreSirala ? "ISNULL(x.KalanBorc, 0) DESC" : "m.AdSoyad";
        komut.CommandText =
        $"""
        SELECT
            m.Id,
            m.AdSoyad AS 'Musteri',
            m.Telefon AS 'Telefon',
            m.BorcLimiti AS 'Limit',
            ISNULL(x.KalanBorc, 0) AS 'Kalan Borc',
            CASE
                WHEN ISNULL(x.KalanBorc, 0) > 0
                     AND DATEDIFF(DAY, ISNULL(x.SonTahsilat, x.IlkBorcTarihi), GETDATE()) >= 30 THEN 1
                ELSE 0
            END AS Gecikti
        FROM Musteriler m
        LEFT JOIN (
            SELECT
                MusteriId,
                SUM(CASE
                    WHEN IslemTuru = 'Borc' THEN Tutar
                    WHEN IslemTuru = 'Tahsilat' THEN -Tutar
                    ELSE 0
                END) AS KalanBorc,
                MAX(CASE WHEN IslemTuru = 'Tahsilat' THEN Tarih END) AS SonTahsilat,
                MIN(CASE WHEN IslemTuru = 'Borc' THEN Tarih END) AS IlkBorcTarihi
            FROM Hareketler
            GROUP BY MusteriId
        ) x ON x.MusteriId = m.Id
        WHERE m.AdSoyad LIKE @arama
        ORDER BY {siralama};
        """;
        komut.Parameters.AddWithValue("@arama", "%" + txtArama.Text.Trim() + "%");

        dgvMusteriler.DataSource = TabloGetir(komut);
        if (dgvMusteriler.Columns["Id"] != null)
            dgvMusteriler.Columns["Id"].Visible = false;
        if (dgvMusteriler.Columns["Gecikti"] != null)
            dgvMusteriler.Columns["Gecikti"].Visible = false;

        GecikenleriBoya();
        HareketleriListele();
    }

    private bool LimitAsildiMi(SqlConnection baglanti, int musteriId, decimal yeniBorc)
    {
        var komut = baglanti.CreateCommand();
        komut.CommandText =
        """
        SELECT
            m.BorcLimiti,
            ISNULL(SUM(CASE
                WHEN h.IslemTuru = 'Borc' THEN h.Tutar
                WHEN h.IslemTuru = 'Tahsilat' THEN -h.Tutar
                ELSE 0
            END), 0) AS KalanBorc
        FROM Musteriler m
        LEFT JOIN Hareketler h ON h.MusteriId = m.Id
        WHERE m.Id = @musteriId
        GROUP BY m.BorcLimiti;
        """;
        komut.Parameters.AddWithValue("@musteriId", musteriId);

        using var okuyucu = komut.ExecuteReader();
        if (!okuyucu.Read())
            return false;

        var limit = okuyucu.GetDecimal(0);
        var kalanBorc = okuyucu.GetDecimal(1);

        if (limit > 0 && kalanBorc + yeniBorc > limit)
        {
            var cevap = MessageBox.Show(
                "Bu borc eklenirse musteri limiti asiliyor. Yine de eklensin mi?",
                "Limit Uyarisi",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Warning);

            return cevap != DialogResult.Yes;
        }

        return false;
    }

    private void GecikenleriBoya()
    {
        foreach (DataGridViewRow satir in dgvMusteriler.Rows)
        {
            if (Convert.ToInt32(satir.Cells["Gecikti"].Value) == 1)
            {
                satir.DefaultCellStyle.BackColor = Color.MistyRose;
                satir.DefaultCellStyle.SelectionBackColor = Color.IndianRed;
            }
        }
    }

    private void HareketleriListele()
    {
        var musteriId = SeciliMusteriId();
        if (musteriId == 0)
        {
            lblSeciliMusteri.Text = "Secili musteri yok";
            dgvHareketler.DataSource = null;
            return;
        }

        lblSeciliMusteri.Text = "Secili musteri: " + dgvMusteriler.CurrentRow?.Cells["Musteri"].Value;

        using var baglanti = new SqlConnection(Veritabani.ConnectionString);
        baglanti.Open();

        var komut = baglanti.CreateCommand();
        komut.CommandText =
        """
        SELECT
            Tarih,
            IslemTuru AS 'Islem',
            Tutar,
            Aciklama AS 'Aciklama'
        FROM Hareketler
        WHERE MusteriId = @musteriId
        ORDER BY Id DESC;
        """;
        komut.Parameters.AddWithValue("@musteriId", musteriId);

        dgvHareketler.DataSource = TabloGetir(komut);
    }

    private int SeciliMusteriId()
    {
        if (dgvMusteriler.CurrentRow == null)
            return 0;

        return Convert.ToInt32(dgvMusteriler.CurrentRow.Cells["Id"].Value);
    }

    private void MusteriSec(int musteriId)
    {
        foreach (DataGridViewRow satir in dgvMusteriler.Rows)
        {
            if (Convert.ToInt32(satir.Cells["Id"].Value) == musteriId)
            {
                satir.Selected = true;
                dgvMusteriler.CurrentCell = satir.Cells["Musteri"];
                break;
            }
        }
    }

    private static DataTable TabloGetir(SqlCommand komut)
    {
        var tablo = new DataTable();
        using var okuyucu = komut.ExecuteReader();
        tablo.Load(okuyucu);
        return tablo;
    }
}
