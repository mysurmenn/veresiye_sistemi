namespace VeresiyeTakip;

using Microsoft.Data.SqlClient;

public static class Veritabani
{
    private const string DatabaseName = "VeresiyeTakipDb";
    private const string MasterConnectionString = "Server=(localdb)\\MSSQLLocalDB;Database=master;Trusted_Connection=True;TrustServerCertificate=True";

    public const string ConnectionString = "Server=(localdb)\\MSSQLLocalDB;Database=VeresiyeTakipDb;Trusted_Connection=True;TrustServerCertificate=True";

    public static void Hazirla()
    {
        using (var masterBaglanti = new SqlConnection(MasterConnectionString))
        {
            masterBaglanti.Open();

            var dbKomut = masterBaglanti.CreateCommand();
            dbKomut.CommandText = $"IF DB_ID('{DatabaseName}') IS NULL CREATE DATABASE {DatabaseName}";
            dbKomut.ExecuteNonQuery();
        }

        using var baglanti = new SqlConnection(ConnectionString);
        baglanti.Open();

        var komut = baglanti.CreateCommand();
        komut.CommandText =
        """
        IF OBJECT_ID('Kullanicilar', 'U') IS NULL
        BEGIN
            CREATE TABLE Kullanicilar (
                Id INT IDENTITY(1,1) PRIMARY KEY,
                KullaniciAdi NVARCHAR(50) NOT NULL,
                Sifre NVARCHAR(50) NOT NULL
            );
        END

        IF NOT EXISTS (SELECT 1 FROM Kullanicilar WHERE KullaniciAdi = 'admin')
        BEGIN
            INSERT INTO Kullanicilar (KullaniciAdi, Sifre)
            VALUES ('admin', '1234');
        END

        IF OBJECT_ID('Musteriler', 'U') IS NULL
        BEGIN
            CREATE TABLE Musteriler (
                Id INT IDENTITY(1,1) PRIMARY KEY,
                AdSoyad NVARCHAR(100) NOT NULL,
                Telefon NVARCHAR(30) NULL,
                BorcLimiti DECIMAL(18,2) NOT NULL DEFAULT 1000,
                Tarih DATETIME NOT NULL
            );
        END

        IF COL_LENGTH('Musteriler', 'BorcLimiti') IS NULL
        BEGIN
            ALTER TABLE Musteriler ADD BorcLimiti DECIMAL(18,2) NOT NULL DEFAULT 1000;
        END

        IF OBJECT_ID('Hareketler', 'U') IS NULL
        BEGIN
            CREATE TABLE Hareketler (
                Id INT IDENTITY(1,1) PRIMARY KEY,
                MusteriId INT NOT NULL,
                IslemTuru NVARCHAR(20) NOT NULL,
                Tutar DECIMAL(18,2) NOT NULL,
                Aciklama NVARCHAR(200) NULL,
                Tarih DATETIME NOT NULL,
                FOREIGN KEY (MusteriId) REFERENCES Musteriler(Id)
            );
        END
        """;
        komut.ExecuteNonQuery();
    }
}
