using Microsoft.EntityFrameworkCore.Metadata;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace DevPath.Api.Migrations
{
    /// <inheritdoc />
    public partial class AddTecnologiaAreaSeed : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "tecnologia_area",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("MySql:ValueGenerationStrategy", MySqlValueGenerationStrategy.IdentityColumn),
                    TecnologiaId = table.Column<int>(type: "int", nullable: false),
                    AreaId = table.Column<int>(type: "int", nullable: false),
                    NivelId = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_tecnologia_area", x => x.Id);
                    table.ForeignKey(
                        name: "FK_tecnologia_area_areas_AreaId",
                        column: x => x.AreaId,
                        principalTable: "areas",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_tecnologia_area_niveis_area_NivelId",
                        column: x => x.NivelId,
                        principalTable: "niveis_area",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_tecnologia_area_tecnologias_TecnologiaId",
                        column: x => x.TecnologiaId,
                        principalTable: "tecnologias",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                })
                .Annotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.InsertData(
                table: "tecnologia_area",
                columns: new[] { "Id", "AreaId", "NivelId", "TecnologiaId" },
                values: new object[,]
                {
                    { 1, 1, 1, 1 },
                    { 2, 1, 1, 2 },
                    { 3, 1, 2, 3 },
                    { 4, 1, 2, 4 },
                    { 5, 1, 3, 5 },
                    { 6, 1, 3, 6 },
                    { 7, 1, 4, 7 },
                    { 8, 1, 4, 8 },
                    { 9, 1, 4, 9 },
                    { 10, 2, 5, 10 },
                    { 11, 2, 5, 11 },
                    { 12, 2, 5, 12 },
                    { 13, 2, 5, 13 },
                    { 14, 2, 6, 14 },
                    { 15, 2, 6, 15 },
                    { 16, 2, 6, 16 },
                    { 17, 2, 7, 17 },
                    { 18, 2, 7, 18 },
                    { 19, 2, 7, 19 },
                    { 20, 2, 8, 20 },
                    { 21, 3, 9, 3 },
                    { 22, 3, 9, 4 },
                    { 23, 3, 9, 5 },
                    { 24, 3, 9, 6 },
                    { 25, 3, 10, 10 },
                    { 26, 3, 10, 12 },
                    { 27, 3, 10, 14 },
                    { 28, 3, 11, 7 },
                    { 29, 3, 11, 20 },
                    { 30, 4, 12, 1 },
                    { 31, 4, 12, 2 },
                    { 32, 4, 13, 22 },
                    { 33, 4, 13, 23 },
                    { 34, 4, 13, 24 },
                    { 35, 4, 13, 25 },
                    { 36, 4, 14, 14 },
                    { 37, 5, 15, 1 },
                    { 38, 5, 15, 10 },
                    { 39, 5, 15, 11 },
                    { 40, 5, 15, 13 },
                    { 41, 5, 16, 45 },
                    { 42, 5, 16, 46 },
                    { 43, 5, 17, 2 },
                    { 44, 5, 17, 20 },
                    { 45, 6, 18, 13 },
                    { 46, 6, 18, 26 },
                    { 47, 6, 19, 27 },
                    { 48, 6, 20, 28 },
                    { 49, 6, 20, 29 },
                    { 50, 7, 21, 30 },
                    { 51, 7, 22, 20 },
                    { 52, 7, 22, 21 },
                    { 53, 7, 23, 31 },
                    { 54, 7, 23, 32 },
                    { 55, 8, 24, 33 },
                    { 56, 8, 24, 14 },
                    { 57, 8, 25, 34 },
                    { 58, 8, 25, 35 },
                    { 59, 8, 26, 31 },
                    { 60, 9, 27, 36 },
                    { 61, 9, 28, 37 },
                    { 62, 9, 29, 38 },
                    { 63, 10, 30, 10 },
                    { 64, 10, 30, 36 },
                    { 65, 10, 31, 39 },
                    { 66, 10, 31, 40 },
                    { 67, 10, 31, 41 },
                    { 68, 10, 32, 2 },
                    { 69, 11, 33, 30 },
                    { 70, 11, 33, 26 },
                    { 71, 11, 34, 42 },
                    { 72, 11, 35, 43 },
                    { 73, 11, 35, 44 }
                });

            migrationBuilder.CreateIndex(
                name: "IX_tecnologia_area_AreaId_TecnologiaId",
                table: "tecnologia_area",
                columns: new[] { "AreaId", "TecnologiaId" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_tecnologia_area_NivelId",
                table: "tecnologia_area",
                column: "NivelId");

            migrationBuilder.CreateIndex(
                name: "IX_tecnologia_area_TecnologiaId",
                table: "tecnologia_area",
                column: "TecnologiaId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "tecnologia_area");
        }
    }
}
