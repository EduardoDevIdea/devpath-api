using Microsoft.EntityFrameworkCore.Metadata;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace DevPath.Api.Migrations
{
    /// <inheritdoc />
    public partial class AddNivelAreaSeed : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "niveis_area",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("MySql:ValueGenerationStrategy", MySqlValueGenerationStrategy.IdentityColumn),
                    Nome = table.Column<string>(type: "varchar(150)", maxLength: 150, nullable: false)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    Dica = table.Column<string>(type: "varchar(300)", maxLength: 300, nullable: true)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    Numero = table.Column<int>(type: "int", nullable: false),
                    AreaId = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_niveis_area", x => x.Id);
                    table.ForeignKey(
                        name: "FK_niveis_area_areas_AreaId",
                        column: x => x.AreaId,
                        principalTable: "areas",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                })
                .Annotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.InsertData(
                table: "niveis_area",
                columns: new[] { "Id", "AreaId", "Dica", "Nome", "Numero" },
                values: new object[,]
                {
                    { 1, 1, "(base recomendada para todos os caminhos)", "Fundamentos e Versionamento", 1 },
                    { 2, 1, "(essencial antes de avançar para JavaScript)", "Estrutura e Estilo Web", 2 },
                    { 3, 1, "(aprenda JavaScript antes de evoluir para TypeScript)", "Linguagens da Web", 3 },
                    { 4, 1, "(escolha um framework/biblioteca principal)", "Frameworks e Bibliotecas", 4 },
                    { 5, 2, "(escolha uma das linguagens)", "Linguagem e POO", 1 },
                    { 6, 2, "(escolha um banco relacional)", "Bancos de Dados Relacionais", 2 },
                    { 7, 2, "(escolha de acordo com a linguagem e POO)", "Criação de APIs REST", 3 },
                    { 8, 2, "(recomendado após dominar APIs REST)", "Arquitetura e Containers", 4 },
                    { 9, 3, "(base recomendada para a interface web)", "Base Front-end", 1 },
                    { 10, 3, "(escolha uma linguagem back-end e um banco relacional)", "Base Back-end e Banco", 2 },
                    { 11, 3, "(conecte o front-end à API e empacote com Docker)", "Integração e Infraestrutura", 3 },
                    { 12, 4, "(essencial antes de escolher a plataforma)", "Fundamentos de Programação", 1 },
                    { 13, 4, "(escolha uma abordagem: multiplataforma ou nativo)", "Multiplataforma ou Nativo", 2 },
                    { 14, 4, "(recomendado para persistência local no app)", "Armazenamento e Recursos", 3 },
                    { 15, 5, "(escolha uma linguagem e domine lógica e POO)", "Linguagem e Base Desktop", 1 },
                    { 16, 5, "(escolha entre interface nativa ou framework multiplataforma)", "Interfaces Nativas ou Multiplataforma", 2 },
                    { 17, 5, "(prepare o build para instalar em Windows, macOS ou Linux)", "Empacotamento e Distribuição", 3 },
                    { 18, 6, "(base recomendada para todos os caminhos em dados)", "Base Matemática e Programação", 1 },
                    { 19, 6, "(essencial para limpar e explorar dados)", "Manipulação e Análise", 2 },
                    { 20, 6, "(escolha conforme o foco em modelos clássicos ou redes neurais)", "Machine Learning e IA", 3 },
                    { 21, 7, "(essencial antes de automatizar entregas)", "Sistemas Operacionais e Redes", 1 },
                    { 22, 7, "(comece por Docker antes de avançar para Kubernetes)", "Containers e Orquestração", 2 },
                    { 23, 7, "(automatize pipelines e infraestrutura na nuvem)", "CI/CD e IaC", 3 },
                    { 24, 8, "(base recomendada para validar contratos e dados)", "Testes de API e Banco", 1 },
                    { 25, 8, "(escolha uma ferramenta de automação E2E)", "Frameworks de Automação", 2 },
                    { 26, 8, "(integre os testes ao pipeline de entrega)", "Performance e CI/CD", 3 },
                    { 27, 9, "(essencial para controlar hardware e memória)", "Linguagens de Baixo Nível", 1 },
                    { 28, 9, "(escolha uma placa para iniciar seus projetos)", "Microcontroladores", 2 },
                    { 29, 9, "(recomendado para comunicação entre dispositivos)", "Protocolos de IoT", 3 },
                    { 30, 10, "(escolha uma linguagem compatível com a engine desejada)", "Lógica e POO", 1 },
                    { 31, 10, "(escolha uma engine principal para começar)", "Motores de Jogo (Engines)", 2 },
                    { 32, 10, "(base recomendada para gerenciar projetos e builds)", "Versionamento e Publicação", 3 },
                    { 33, 11, "(essencial antes de estudar ataques e defesas)", "Base de TI e Banco de Dados", 1 },
                    { 34, 11, "(base recomendada para entender riscos em aplicações)", "Vulnerabilidades Web", 2 },
                    { 35, 11, "(escolha conforme o foco em Red Team ou Blue Team)", "Defesa e Análise", 3 }
                });

            migrationBuilder.CreateIndex(
                name: "IX_niveis_area_AreaId_Nome",
                table: "niveis_area",
                columns: new[] { "AreaId", "Nome" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_niveis_area_AreaId_Numero",
                table: "niveis_area",
                columns: new[] { "AreaId", "Numero" },
                unique: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "niveis_area");
        }
    }
}
