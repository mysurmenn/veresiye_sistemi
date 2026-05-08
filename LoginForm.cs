namespace VeresiyeTakip;

using Microsoft.Data.SqlClient;

public class LoginForm : Form
{
    private readonly TextBox txtKullaniciAdi;
    private readonly TextBox txtSifre;

    public LoginForm()
    {
        Veritabani.Hazirla();

        Text = "Giris";
        Width = 360;
        Height = 230;
        StartPosition = FormStartPosition.CenterScreen;
        FormBorderStyle = FormBorderStyle.FixedSingle;
        MaximizeBox = false;

        var panel = new TableLayoutPanel
        {
            Dock = DockStyle.Fill,
            ColumnCount = 2,
            RowCount = 4,
            Padding = new Padding(20)
        };
        panel.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 110));
        panel.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));

        var baslik = new Label
        {
            Text = "Veresiye Takip Giris",
            AutoSize = true,
            Font = new Font(Font.FontFamily, 12, FontStyle.Bold),
            Anchor = AnchorStyles.Left
        };

        txtKullaniciAdi = new TextBox { Dock = DockStyle.Fill };
        txtSifre = new TextBox { Dock = DockStyle.Fill, PasswordChar = '*' };

        var btnGiris = new Button { Text = "Giris Yap", Dock = DockStyle.Right, Width = 110 };
        btnGiris.Click += (_, _) => GirisYap();

        panel.Controls.Add(baslik, 0, 0);
        panel.SetColumnSpan(baslik, 2);
        panel.Controls.Add(new Label { Text = "Kullanici Adi:", AutoSize = true, Anchor = AnchorStyles.Left }, 0, 1);
        panel.Controls.Add(txtKullaniciAdi, 1, 1);
        panel.Controls.Add(new Label { Text = "Sifre:", AutoSize = true, Anchor = AnchorStyles.Left }, 0, 2);
        panel.Controls.Add(txtSifre, 1, 2);
        panel.Controls.Add(btnGiris, 1, 3);

        Controls.Add(panel);
        AcceptButton = btnGiris;
    }

    private void GirisYap()
    {
        using var baglanti = new SqlConnection(Veritabani.ConnectionString);
        baglanti.Open();

        var komut = baglanti.CreateCommand();
        komut.CommandText = "SELECT COUNT(*) FROM Kullanicilar WHERE KullaniciAdi = @kullaniciAdi AND Sifre = @sifre";
        komut.Parameters.AddWithValue("@kullaniciAdi", txtKullaniciAdi.Text.Trim());
        komut.Parameters.AddWithValue("@sifre", txtSifre.Text.Trim());

        var sonuc = Convert.ToInt32(komut.ExecuteScalar());
        if (sonuc > 0)
        {
            DialogResult = DialogResult.OK;
            Close();
            return;
        }

        MessageBox.Show("Kullanici adi veya sifre hatali.");
    }
}
