using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace WebProgramlamaProje.Migrations
{
    /// <inheritdoc />
    public partial class VeriTabani : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "HayvanSahipleri",
                columns: table => new
                {
                    id = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    ad = table.Column<string>(type: "TEXT", nullable: false),
                    soyad = table.Column<string>(type: "TEXT", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_HayvanSahipleri", x => x.id);
                });

            migrationBuilder.CreateTable(
                name: "Klinikler",
                columns: table => new
                {
                    id = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    calismaSaati = table.Column<string>(type: "TEXT", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Klinikler", x => x.id);
                });

            migrationBuilder.CreateTable(
                name: "Randevular",
                columns: table => new
                {
                    id = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    aciklama = table.Column<string>(type: "TEXT", nullable: false),
                    randevuTarihi = table.Column<DateOnly>(type: "TEXT", nullable: false),
                    baslangicZamani = table.Column<TimeOnly>(type: "TEXT", nullable: false),
                    bitisZamani = table.Column<TimeOnly>(type: "TEXT", nullable: false),
                    randevuDurumu = table.Column<int>(type: "INTEGER", nullable: false),
                    evcilHayvanId = table.Column<int>(type: "INTEGER", nullable: false),
                    veterinerId = table.Column<int>(type: "INTEGER", nullable: false),
                    hizmetId = table.Column<int>(type: "INTEGER", nullable: false),
                    randevuNotu = table.Column<string>(type: "TEXT", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Randevular", x => x.id);
                });

            migrationBuilder.CreateTable(
                name: "EvcilHayvanlar",
                columns: table => new
                {
                    id = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    ad = table.Column<string>(type: "TEXT", nullable: false),
                    hayvanSahibiId = table.Column<int>(type: "INTEGER", nullable: false),
                    tur = table.Column<string>(type: "TEXT", nullable: false),
                    irk = table.Column<string>(type: "TEXT", nullable: false),
                    dogumTarhi = table.Column<DateTime>(type: "TEXT", nullable: false),
                    cinsiyet = table.Column<string>(type: "TEXT", nullable: false),
                    kilo = table.Column<string>(type: "TEXT", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_EvcilHayvanlar", x => x.id);
                    table.ForeignKey(
                        name: "FK_EvcilHayvanlar_HayvanSahipleri_hayvanSahibiId",
                        column: x => x.hayvanSahibiId,
                        principalTable: "HayvanSahipleri",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "Hizmetler",
                columns: table => new
                {
                    id = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    hizmetAdi = table.Column<string>(type: "TEXT", nullable: false),
                    sureDakika = table.Column<int>(type: "INTEGER", nullable: false),
                    ucreti = table.Column<int>(type: "INTEGER", nullable: false),
                    klinikid = table.Column<int>(type: "INTEGER", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Hizmetler", x => x.id);
                    table.ForeignKey(
                        name: "FK_Hizmetler_Klinikler_klinikid",
                        column: x => x.klinikid,
                        principalTable: "Klinikler",
                        principalColumn: "id");
                });

            migrationBuilder.CreateTable(
                name: "Veterinerler",
                columns: table => new
                {
                    id = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    ad = table.Column<string>(type: "TEXT", nullable: false),
                    soyad = table.Column<string>(type: "TEXT", nullable: false),
                    uzmanlikAlani = table.Column<string>(type: "TEXT", nullable: false),
                    Klinikid = table.Column<int>(type: "INTEGER", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Veterinerler", x => x.id);
                    table.ForeignKey(
                        name: "FK_Veterinerler_Klinikler_Klinikid",
                        column: x => x.Klinikid,
                        principalTable: "Klinikler",
                        principalColumn: "id");
                });

            migrationBuilder.CreateTable(
                name: "AsiKayitlari",
                columns: table => new
                {
                    id = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    asiAdi = table.Column<string>(type: "TEXT", nullable: false),
                    asiTarihi = table.Column<DateTime>(type: "TEXT", nullable: false),
                    sonrakiAsiTarihi = table.Column<DateTime>(type: "TEXT", nullable: false),
                    aciklama = table.Column<string>(type: "TEXT", nullable: false),
                    klinikid = table.Column<int>(type: "INTEGER", nullable: true),
                    EvcilHayvanid = table.Column<int>(type: "INTEGER", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AsiKayitlari", x => x.id);
                    table.ForeignKey(
                        name: "FK_AsiKayitlari_EvcilHayvanlar_EvcilHayvanid",
                        column: x => x.EvcilHayvanid,
                        principalTable: "EvcilHayvanlar",
                        principalColumn: "id");
                    table.ForeignKey(
                        name: "FK_AsiKayitlari_Klinikler_klinikid",
                        column: x => x.klinikid,
                        principalTable: "Klinikler",
                        principalColumn: "id");
                });

            migrationBuilder.CreateTable(
                name: "HizmetVeteriner",
                columns: table => new
                {
                    Veterinerid = table.Column<int>(type: "INTEGER", nullable: false),
                    hizmetid = table.Column<int>(type: "INTEGER", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_HizmetVeteriner", x => new { x.Veterinerid, x.hizmetid });
                    table.ForeignKey(
                        name: "FK_HizmetVeteriner_Hizmetler_hizmetid",
                        column: x => x.hizmetid,
                        principalTable: "Hizmetler",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_HizmetVeteriner_Veterinerler_Veterinerid",
                        column: x => x.Veterinerid,
                        principalTable: "Veterinerler",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "MusaitZamanlar",
                columns: table => new
                {
                    id = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    veterinerId = table.Column<int>(type: "INTEGER", nullable: false),
                    tarih = table.Column<DateOnly>(type: "TEXT", nullable: false),
                    baslangicSaati = table.Column<TimeOnly>(type: "TEXT", nullable: false),
                    bitisSaati = table.Column<TimeOnly>(type: "TEXT", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_MusaitZamanlar", x => x.id);
                    table.ForeignKey(
                        name: "FK_MusaitZamanlar_Veterinerler_veterinerId",
                        column: x => x.veterinerId,
                        principalTable: "Veterinerler",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.InsertData(
                table: "HayvanSahipleri",
                columns: new[] { "id", "ad", "soyad" },
                values: new object[] { 1, "Üye", "Üye " });

            migrationBuilder.CreateIndex(
                name: "IX_AsiKayitlari_EvcilHayvanid",
                table: "AsiKayitlari",
                column: "EvcilHayvanid");

            migrationBuilder.CreateIndex(
                name: "IX_AsiKayitlari_klinikid",
                table: "AsiKayitlari",
                column: "klinikid");

            migrationBuilder.CreateIndex(
                name: "IX_EvcilHayvanlar_hayvanSahibiId",
                table: "EvcilHayvanlar",
                column: "hayvanSahibiId");

            migrationBuilder.CreateIndex(
                name: "IX_Hizmetler_klinikid",
                table: "Hizmetler",
                column: "klinikid");

            migrationBuilder.CreateIndex(
                name: "IX_HizmetVeteriner_hizmetid",
                table: "HizmetVeteriner",
                column: "hizmetid");

            migrationBuilder.CreateIndex(
                name: "IX_MusaitZamanlar_veterinerId",
                table: "MusaitZamanlar",
                column: "veterinerId");

            migrationBuilder.CreateIndex(
                name: "IX_Veterinerler_Klinikid",
                table: "Veterinerler",
                column: "Klinikid");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "AsiKayitlari");

            migrationBuilder.DropTable(
                name: "HizmetVeteriner");

            migrationBuilder.DropTable(
                name: "MusaitZamanlar");

            migrationBuilder.DropTable(
                name: "Randevular");

            migrationBuilder.DropTable(
                name: "EvcilHayvanlar");

            migrationBuilder.DropTable(
                name: "Hizmetler");

            migrationBuilder.DropTable(
                name: "Veterinerler");

            migrationBuilder.DropTable(
                name: "HayvanSahipleri");

            migrationBuilder.DropTable(
                name: "Klinikler");
        }
    }
}
