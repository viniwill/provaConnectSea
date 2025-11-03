using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ProvaConnectSea.Api.Migrations
{
    /// <inheritdoc />
    public partial class AdicionarManifestoEscalas : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "Escalas",
                columns: table => new
                {
                    Id = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    Navio = table.Column<string>(type: "TEXT", maxLength: 100, nullable: false),
                    Porto = table.Column<string>(type: "TEXT", maxLength: 100, nullable: false),
                    Status = table.Column<string>(type: "TEXT", maxLength: 50, nullable: false),
                    Eta = table.Column<DateTime>(type: "TEXT", nullable: true),
                    Etb = table.Column<DateTime>(type: "TEXT", nullable: true),
                    Etd = table.Column<DateTime>(type: "TEXT", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Escalas", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Manifestos",
                columns: table => new
                {
                    Id = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    Numero = table.Column<string>(type: "TEXT", maxLength: 50, nullable: false),
                    Tipo = table.Column<string>(type: "TEXT", maxLength: 30, nullable: false),
                    Navio = table.Column<string>(type: "TEXT", maxLength: 100, nullable: false),
                    PortoOrigem = table.Column<string>(type: "TEXT", maxLength: 100, nullable: false),
                    PortoDestino = table.Column<string>(type: "TEXT", maxLength: 100, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Manifestos", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "ManifestoEscalas",
                columns: table => new
                {
                    ManifestoId = table.Column<int>(type: "INTEGER", nullable: false),
                    EscalaId = table.Column<int>(type: "INTEGER", nullable: false),
                    DataVinculacao = table.Column<DateTime>(type: "TEXT", nullable: false),
                    Usuario = table.Column<string>(type: "TEXT", maxLength: 100, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ManifestoEscalas", x => new { x.ManifestoId, x.EscalaId });
                    table.ForeignKey(
                        name: "FK_ManifestoEscalas_Escalas_EscalaId",
                        column: x => x.EscalaId,
                        principalTable: "Escalas",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_ManifestoEscalas_Manifestos_ManifestoId",
                        column: x => x.ManifestoId,
                        principalTable: "Manifestos",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_ManifestoEscalas_EscalaId",
                table: "ManifestoEscalas",
                column: "EscalaId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "ManifestoEscalas");

            migrationBuilder.DropTable(
                name: "Escalas");

            migrationBuilder.DropTable(
                name: "Manifestos");
        }
    }
}
