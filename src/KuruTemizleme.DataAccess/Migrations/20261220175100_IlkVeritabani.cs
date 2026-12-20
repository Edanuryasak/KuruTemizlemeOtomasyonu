using System;
using Microsoft.EntityFrameworkCore.Migrations;
using Npgsql.EntityFrameworkCore.PostgreSQL.Metadata;

#nullable disable

namespace KuruTemizleme.DataAccess.Migrations;

/// <inheritdoc />
public partial class _20261220175100_IlkVeritabani : Migration
{
    /// <inheritdoc />
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.CreateTable(
            name: "HizmetTurleri",
            columns: table => new
            {
                Id = table.Column<int>(type: "integer", nullable: false)
                    .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                Ad = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: false),
                IslemSuresiGun = table.Column<int>(type: "integer", nullable: false),
                OlusturmaTarihi = table.Column<DateTime>(type: "timestamp without time zone", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_HizmetTurleri", x => x.Id);
            });

        migrationBuilder.CreateTable(
            name: "KiyafetTurleri",
            columns: table => new
            {
                Id = table.Column<int>(type: "integer", nullable: false)
                    .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                Ad = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: false),
                Aciklama = table.Column<string>(type: "character varying(200)", maxLength: 200, nullable: true),
                OlusturmaTarihi = table.Column<DateTime>(type: "timestamp without time zone", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_KiyafetTurleri", x => x.Id);
            });

        migrationBuilder.CreateTable(
            name: "Musteriler",
            columns: table => new
            {
                Id = table.Column<int>(type: "integer", nullable: false)
                    .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                Adres = table.Column<string>(type: "character varying(250)", maxLength: 250, nullable: true),
                Eposta = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: true),
                OlusturmaTarihi = table.Column<DateTime>(type: "timestamp without time zone", nullable: false),
                Ad = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: false),
                Soyad = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: false),
                Telefon = table.Column<string>(type: "character varying(11)", maxLength: 11, nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_Musteriler", x => x.Id);
            });

        migrationBuilder.CreateTable(
            name: "Personeller",
            columns: table => new
            {
                Id = table.Column<int>(type: "integer", nullable: false)
                    .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                KullaniciAdi = table.Column<string>(type: "character varying(30)", maxLength: 30, nullable: false),
                SifreHash = table.Column<string>(type: "character varying(64)", maxLength: 64, nullable: false),
                Rol = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: false),
                Aktif = table.Column<bool>(type: "boolean", nullable: false),
                OlusturmaTarihi = table.Column<DateTime>(type: "timestamp without time zone", nullable: false),
                Ad = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: false),
                Soyad = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: false),
                Telefon = table.Column<string>(type: "character varying(11)", maxLength: 11, nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_Personeller", x => x.Id);
            });

        migrationBuilder.CreateTable(
            name: "FiyatTarifeleri",
            columns: table => new
            {
                Id = table.Column<int>(type: "integer", nullable: false)
                    .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                KiyafetTuruId = table.Column<int>(type: "integer", nullable: false),
                HizmetTuruId = table.Column<int>(type: "integer", nullable: false),
                Fiyat = table.Column<decimal>(type: "numeric(10,2)", precision: 10, scale: 2, nullable: false),
                OlusturmaTarihi = table.Column<DateTime>(type: "timestamp without time zone", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_FiyatTarifeleri", x => x.Id);
                table.ForeignKey(
                    name: "FK_FiyatTarifeleri_HizmetTurleri_HizmetTuruId",
                    column: x => x.HizmetTuruId,
                    principalTable: "HizmetTurleri",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Cascade);
                table.ForeignKey(
                    name: "FK_FiyatTarifeleri_KiyafetTurleri_KiyafetTuruId",
                    column: x => x.KiyafetTuruId,
                    principalTable: "KiyafetTurleri",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Cascade);
            });

        migrationBuilder.CreateTable(
            name: "Siparisler",
            columns: table => new
            {
                Id = table.Column<int>(type: "integer", nullable: false)
                    .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                SiparisNo = table.Column<string>(type: "character varying(30)", maxLength: 30, nullable: false),
                MusteriId = table.Column<int>(type: "integer", nullable: false),
                PersonelId = table.Column<int>(type: "integer", nullable: true),
                AlisTarihi = table.Column<DateTime>(type: "timestamp without time zone", nullable: false),
                TahminiTeslimTarihi = table.Column<DateTime>(type: "timestamp without time zone", nullable: false),
                TeslimEdilmeTarihi = table.Column<DateTime>(type: "timestamp without time zone", nullable: true),
                Durum = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: false),
                Ekspres = table.Column<bool>(type: "boolean", nullable: false),
                Notlar = table.Column<string>(type: "character varying(500)", maxLength: 500, nullable: true),
                ToplamTutar = table.Column<decimal>(type: "numeric(10,2)", precision: 10, scale: 2, nullable: false),
                OlusturmaTarihi = table.Column<DateTime>(type: "timestamp without time zone", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_Siparisler", x => x.Id);
                table.ForeignKey(
                    name: "FK_Siparisler_Musteriler_MusteriId",
                    column: x => x.MusteriId,
                    principalTable: "Musteriler",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Restrict);
                table.ForeignKey(
                    name: "FK_Siparisler_Personeller_PersonelId",
                    column: x => x.PersonelId,
                    principalTable: "Personeller",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.SetNull);
            });

        migrationBuilder.CreateTable(
            name: "Odemeler",
            columns: table => new
            {
                Id = table.Column<int>(type: "integer", nullable: false)
                    .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                SiparisId = table.Column<int>(type: "integer", nullable: false),
                Tutar = table.Column<decimal>(type: "numeric(10,2)", precision: 10, scale: 2, nullable: false),
                OdemeTipi = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: false),
                OdemeTarihi = table.Column<DateTime>(type: "timestamp without time zone", nullable: false),
                OlusturmaTarihi = table.Column<DateTime>(type: "timestamp without time zone", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_Odemeler", x => x.Id);
                table.ForeignKey(
                    name: "FK_Odemeler_Siparisler_SiparisId",
                    column: x => x.SiparisId,
                    principalTable: "Siparisler",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Cascade);
            });

        migrationBuilder.CreateTable(
            name: "SiparisDetaylari",
            columns: table => new
            {
                Id = table.Column<int>(type: "integer", nullable: false)
                    .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                SiparisId = table.Column<int>(type: "integer", nullable: false),
                KiyafetTuruId = table.Column<int>(type: "integer", nullable: false),
                HizmetTuruId = table.Column<int>(type: "integer", nullable: false),
                Adet = table.Column<int>(type: "integer", nullable: false),
                BirimFiyat = table.Column<decimal>(type: "numeric(10,2)", precision: 10, scale: 2, nullable: false),
                LekeNotu = table.Column<string>(type: "character varying(500)", maxLength: 500, nullable: true),
                OlusturmaTarihi = table.Column<DateTime>(type: "timestamp without time zone", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_SiparisDetaylari", x => x.Id);
                table.ForeignKey(
                    name: "FK_SiparisDetaylari_HizmetTurleri_HizmetTuruId",
                    column: x => x.HizmetTuruId,
                    principalTable: "HizmetTurleri",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Restrict);
                table.ForeignKey(
                    name: "FK_SiparisDetaylari_KiyafetTurleri_KiyafetTuruId",
                    column: x => x.KiyafetTuruId,
                    principalTable: "KiyafetTurleri",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Restrict);
                table.ForeignKey(
                    name: "FK_SiparisDetaylari_Siparisler_SiparisId",
                    column: x => x.SiparisId,
                    principalTable: "Siparisler",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Cascade);
            });

        migrationBuilder.CreateIndex(
            name: "IX_FiyatTarifeleri_HizmetTuruId",
            table: "FiyatTarifeleri",
            column: "HizmetTuruId");

        migrationBuilder.CreateIndex(
            name: "IX_FiyatTarifeleri_KiyafetTuruId_HizmetTuruId",
            table: "FiyatTarifeleri",
            columns: new[] { "KiyafetTuruId", "HizmetTuruId" },
            unique: true);

        migrationBuilder.CreateIndex(
            name: "IX_HizmetTurleri_Ad",
            table: "HizmetTurleri",
            column: "Ad",
            unique: true);

        migrationBuilder.CreateIndex(
            name: "IX_KiyafetTurleri_Ad",
            table: "KiyafetTurleri",
            column: "Ad",
            unique: true);

        migrationBuilder.CreateIndex(
            name: "IX_Musteriler_Telefon",
            table: "Musteriler",
            column: "Telefon",
            unique: true);

        migrationBuilder.CreateIndex(
            name: "IX_Odemeler_SiparisId",
            table: "Odemeler",
            column: "SiparisId");

        migrationBuilder.CreateIndex(
            name: "IX_Personeller_KullaniciAdi",
            table: "Personeller",
            column: "KullaniciAdi",
            unique: true);

        migrationBuilder.CreateIndex(
            name: "IX_SiparisDetaylari_HizmetTuruId",
            table: "SiparisDetaylari",
            column: "HizmetTuruId");

        migrationBuilder.CreateIndex(
            name: "IX_SiparisDetaylari_KiyafetTuruId",
            table: "SiparisDetaylari",
            column: "KiyafetTuruId");

        migrationBuilder.CreateIndex(
            name: "IX_SiparisDetaylari_SiparisId",
            table: "SiparisDetaylari",
            column: "SiparisId");

        migrationBuilder.CreateIndex(
            name: "IX_Siparisler_MusteriId",
            table: "Siparisler",
            column: "MusteriId");

        migrationBuilder.CreateIndex(
            name: "IX_Siparisler_PersonelId",
            table: "Siparisler",
            column: "PersonelId");

        migrationBuilder.CreateIndex(
            name: "IX_Siparisler_SiparisNo",
            table: "Siparisler",
            column: "SiparisNo",
            unique: true);
    }

    /// <inheritdoc />
    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropTable(
            name: "FiyatTarifeleri");

        migrationBuilder.DropTable(
            name: "Odemeler");

        migrationBuilder.DropTable(
            name: "SiparisDetaylari");

        migrationBuilder.DropTable(
            name: "HizmetTurleri");

        migrationBuilder.DropTable(
            name: "KiyafetTurleri");

        migrationBuilder.DropTable(
            name: "Siparisler");

        migrationBuilder.DropTable(
            name: "Musteriler");

        migrationBuilder.DropTable(
            name: "Personeller");
    }
}
