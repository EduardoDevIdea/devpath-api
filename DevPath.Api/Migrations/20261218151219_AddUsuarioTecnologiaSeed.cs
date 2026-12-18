using System;
using Microsoft.EntityFrameworkCore.Metadata;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace DevPath.Api.Migrations
{
    /// <inheritdoc />
    public partial class AddUsuarioTecnologiaSeed : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "usuario_tecnologia",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("MySql:ValueGenerationStrategy", MySqlValueGenerationStrategy.IdentityColumn),
                    UsuarioId = table.Column<int>(type: "int", nullable: false),
                    TecnologiaId = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_usuario_tecnologia", x => x.Id);
                    table.ForeignKey(
                        name: "FK_usuario_tecnologia_tecnologias_TecnologiaId",
                        column: x => x.TecnologiaId,
                        principalTable: "tecnologias",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_usuario_tecnologia_usuarios_UsuarioId",
                        column: x => x.UsuarioId,
                        principalTable: "usuarios",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                })
                .Annotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.InsertData(
                table: "usuario_tecnologia",
                columns: new[] { "Id", "TecnologiaId", "UsuarioId" },
                values: new object[,]
                {
                    { 1, 1, 1 },
                    { 2, 3, 1 },
                    { 3, 4, 1 }
                });

            migrationBuilder.InsertData(
                table: "usuarios",
                columns: new[] { "Id", "DataCriacao", "Email", "Nome", "SenhaHash", "Sobrenome", "Tipo" },
                values: new object[,]
                {
                    { 2, new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), "usuariox@email.com", "Usuario", "AQAAAAIAAYagAAAAENGYptY6aAxzpnUons6PZcLnDA8Chpf7rT249fYxC9mpls032mTSxE9g9JME433kbw==", "X", "usuario" },
                    { 3, new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), "usuarioY@email.com", "Usuario", "AQAAAAIAAYagAAAAEDJMjNxVvn+KK8FiWEoljITGXhdxPRlQDN7TAoUEKvOmEexFxgmx3Oy5O76noEsayg==", "Y", "usuario" }
                });

            migrationBuilder.InsertData(
                table: "usuario_tecnologia",
                columns: new[] { "Id", "TecnologiaId", "UsuarioId" },
                values: new object[,]
                {
                    { 4, 1, 2 },
                    { 5, 3, 2 },
                    { 6, 4, 2 },
                    { 7, 5, 2 },
                    { 8, 1, 3 },
                    { 9, 2, 3 },
                    { 10, 7, 3 }
                });

            migrationBuilder.CreateIndex(
                name: "IX_usuario_tecnologia_TecnologiaId",
                table: "usuario_tecnologia",
                column: "TecnologiaId");

            migrationBuilder.CreateIndex(
                name: "IX_usuario_tecnologia_UsuarioId_TecnologiaId",
                table: "usuario_tecnologia",
                columns: new[] { "UsuarioId", "TecnologiaId" },
                unique: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "usuario_tecnologia");

            migrationBuilder.DeleteData(
                table: "usuarios",
                keyColumn: "Id",
                keyValue: 2);

            migrationBuilder.DeleteData(
                table: "usuarios",
                keyColumn: "Id",
                keyValue: 3);
        }
    }
}
