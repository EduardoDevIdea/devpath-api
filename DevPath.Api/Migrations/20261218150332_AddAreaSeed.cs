using Microsoft.EntityFrameworkCore.Metadata;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace DevPath.Api.Migrations
{
    /// <inheritdoc />
    public partial class AddAreaSeed : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "areas",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("MySql:ValueGenerationStrategy", MySqlValueGenerationStrategy.IdentityColumn),
                    Nome = table.Column<string>(type: "varchar(150)", maxLength: 150, nullable: false)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    Descricao = table.Column<string>(type: "varchar(500)", maxLength: 500, nullable: false)
                        .Annotation("MySql:CharSet", "utf8mb4")
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_areas", x => x.Id);
                })
                .Annotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.InsertData(
                table: "areas",
                columns: new[] { "Id", "Descricao", "Nome" },
                values: new object[,]
                {
                    { 1, "Desenvolvimento da interface visual, experiência do usuário e integração com APIs no navegador.", "Front-end" },
                    { 2, "Regras de negócio, APIs REST, autenticação, segurança e persistência em bancos de dados.", "Back-end" },
                    { 3, "Atuação completa, conectando interface, API e banco de dados de ponta a ponta.", "Full Stack" },
                    { 4, "Criação de aplicativos para Android e iOS, com foco em usabilidade, sensores e publicação nas lojas.", "Mobile" },
                    { 5, "Desenvolvimento de aplicações instaláveis para computadores, com interfaces nativas ou multiplataforma.", "Desktop" },
                    { 6, "Análise e engenharia de dados, estatística e treinamento de modelos de Machine Learning e IA.", "Dados IA e Machine Learning" },
                    { 7, "Automação de builds, testes, deploys, containers, infraestrutura como código e monitoramento.", "DevOps" },
                    { 8, "Garantia de qualidade por meio de testes manuais, automatizados, de API, performance e carga.", "QA e Testes" },
                    { 9, "Programação de microcontroladores, sensores e dispositivos conectados com foco em hardware.", "Sistemas Embarcados e IoT" },
                    { 10, "Desenvolvimento de jogos, motores gráficos, física, narrativa interativa e publicação.", "Jogos Digitais" },
                    { 11, "Proteção de sistemas, aplicações, redes e dados contra ataques, com análise de vulnerabilidades e defesa cibernética.", "Segurança da Informação (AppSec / Cibersegurança)" }
                });

            migrationBuilder.CreateIndex(
                name: "IX_areas_Nome",
                table: "areas",
                column: "Nome",
                unique: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "areas");
        }
    }
}
