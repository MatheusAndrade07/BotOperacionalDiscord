using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace BotOperacionalDiscord.Infrastructure.Persistencia.Migracoes
{
    public partial class CriarEstruturaInicial : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "Chamados",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    SolicitanteId = table.Column<decimal>(type: "decimal(20,0)", precision: 20, scale: 0, nullable: false),
                    SolicitanteNome = table.Column<string>(type: "nvarchar(128)", maxLength: 128, nullable: false),
                    Setor = table.Column<string>(type: "nvarchar(64)", maxLength: 64, nullable: false),
                    Titulo = table.Column<string>(type: "nvarchar(120)", maxLength: 120, nullable: false),
                    Descricao = table.Column<string>(type: "nvarchar(4000)", maxLength: 4000, nullable: false),
                    Prioridade = table.Column<int>(type: "int", nullable: false),
                    Status = table.Column<int>(type: "int", nullable: false),
                    ResponsavelId = table.Column<decimal>(type: "decimal(20,0)", precision: 20, scale: 0, nullable: true),
                    ResponsavelNome = table.Column<string>(type: "nvarchar(128)", maxLength: 128, nullable: true),
                    CriadoEmUtc = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: false),
                    AtualizadoEmUtc = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: false),
                    EncerradoEmUtc = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Chamados", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "SessoesUsoLista",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    SiglaTorre = table.Column<string>(type: "nvarchar(64)", maxLength: 64, nullable: false),
                    ResponsavelNome = table.Column<string>(type: "nvarchar(128)", maxLength: 128, nullable: false),
                    NomeComputador = table.Column<string>(type: "nvarchar(128)", maxLength: 128, nullable: false),
                    IniciadaEmUtc = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: false),
                    LiberadaEmUtc = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_SessoesUsoLista", x => x.Id);
                });

            migrationBuilder.CreateIndex(
                name: "IX_SessoesUsoLista_SiglaTorre",
                table: "SessoesUsoLista",
                column: "SiglaTorre",
                unique: true,
                filter: "[LiberadaEmUtc] IS NULL");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "Chamados");

            migrationBuilder.DropTable(
                name: "SessoesUsoLista");
        }
    }
}
