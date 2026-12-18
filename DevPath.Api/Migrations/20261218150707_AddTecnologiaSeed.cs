using Microsoft.EntityFrameworkCore.Metadata;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace DevPath.Api.Migrations
{
    /// <inheritdoc />
    public partial class AddTecnologiaSeed : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "tecnologias",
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
                    table.PrimaryKey("PK_tecnologias", x => x.Id);
                })
                .Annotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.InsertData(
                table: "tecnologias",
                columns: new[] { "Id", "Descricao", "Nome" },
                values: new object[,]
                {
                    { 1, "Variáveis, condicionais, laços de repetição e pensamento computacional.", "Lógica de Programação" },
                    { 2, "Controle de versão distribuído, branches, commits e pull requests.", "Git e GitHub" },
                    { 3, "Linguagem de marcação semântica para estruturar páginas web e acessibilidade.", "HTML5" },
                    { 4, "Estilização moderna com Flexbox, Grid, responsividade e animações.", "CSS3" },
                    { 5, "Linguagem de programação da web para interatividade, DOM e requisições assíncronas.", "JavaScript (ES6+)" },
                    { 6, "Superset tipado do JavaScript que traz segurança estática e escalabilidade.", "TypeScript" },
                    { 7, "Biblioteca baseada em componentes com ecossistema amplo para interfaces web.", "React" },
                    { 8, "Framework completo e opinativo com TypeScript nativo mantido pelo Google.", "Angular" },
                    { 9, "Framework progressivo, intuitivo e reativo para construção de UIs.", "Vue.js" },
                    { 10, "Linguagem fortemente tipada com alto desempenho para APIs e sistemas corporativos.", "C# (.NET)" },
                    { 11, "Linguagem robusta, orientada a objetos e amplamente usada em grandes empresas.", "Java" },
                    { 12, "Ambiente de execução JavaScript/TypeScript no servidor com I/O assíncrono.", "Node.js" },
                    { 13, "Linguagem de sintaxe limpa, produtiva para back-end, automação e dados.", "Python" },
                    { 14, "Banco de dados relacional popular, leve e amplamente usado na web.", "MySQL" },
                    { 15, "Banco de dados relacional avançado, robusto e rico em recursos SQL.", "PostgreSQL" },
                    { 16, "SGBD relacional da Microsoft com integração nativa ao ecossistema .NET.", "SQL Server" },
                    { 17, "Framework moderno e veloz para construção de APIs REST em C#.", "ASP.NET Core" },
                    { 18, "Padrão de mercado para criação de APIs RESTful em Java.", "Spring Boot" },
                    { 19, "Frameworks para criação de APIs REST escaláveis em Node.js.", "Express / NestJS" },
                    { 20, "Plataforma de containers para empacotar aplicações e bancos de forma portátil.", "Docker" },
                    { 21, "Orquestração de containers, escalabilidade automática e alta disponibilidade.", "Kubernetes" },
                    { 22, "Framework multiplataforma para apps Android e iOS usando React.", "React Native" },
                    { 23, "Kit de desenvolvimento multiplataforma da Google com linguagem Dart.", "Flutter" },
                    { 24, "Linguagem oficial moderna para desenvolvimento nativo Android.", "Kotlin" },
                    { 25, "Linguagem oficial da Apple para desenvolvimento nativo iOS.", "Swift" },
                    { 26, "Joins complexos, window functions, CTEs e otimização de consultas.", "SQL Avançado" },
                    { 27, "Bibliotecas Python essenciais para análise, limpeza e cálculo vetorial de dados.", "Pandas e NumPy" },
                    { 28, "Biblioteca Python para algoritmos clássicos de Machine Learning.", "Scikit-learn" },
                    { 29, "Frameworks líderes para Deep Learning e redes neurais.", "PyTorch / TensorFlow" },
                    { 30, "Administração de servidores, linha de comando, permissões e processos.", "Linux" },
                    { 31, "Automação de testes, builds e deploys contínuos.", "CI/CD (GitHub Actions)" },
                    { 32, "Infraestrutura como Código (IaC) para provisionamento em nuvem.", "Terraform" },
                    { 33, "Ferramentas para testar e validar endpoints REST e contratos JSON.", "Postman / Insomnia" },
                    { 34, "Framework moderno para automação de testes end-to-end (E2E) na web.", "Cypress" },
                    { 35, "Automação rápida multi-navegador com suporte a várias linguagens.", "Playwright" },
                    { 36, "Linguagens de baixo nível com controle direto de memória e alta performance.", "C / C++" },
                    { 37, "Microcontroladores para prototipagem eletrônica e projetos de IoT.", "Arduino / ESP32" },
                    { 38, "Protocolo leve de mensageria ideal para dispositivos conectados e IoT.", "MQTT" },
                    { 39, "Motor de jogo versátil em C# para desenvolvimento 2D, 3D e mobile.", "Unity" },
                    { 40, "Engine com alta fidelidade gráfica baseada em C++ e Blueprints.", "Unreal Engine" },
                    { 41, "Engine leve e open-source com suporte a GDScript e C#.", "Godot" },
                    { 42, "Guia das principais vulnerabilidades web como SQL Injection, XSS e CSRF.", "OWASP Top 10" },
                    { 43, "Testes de intrusão controlados para identificar falhas de segurança.", "Pentest Ético" },
                    { 44, "Monitoramento, análise de logs e resposta a incidentes defensivos.", "SIEM / Blue Team" },
                    { 45, "Frameworks da Microsoft para criar aplicações desktop nativas em C# no Windows.", "WPF / WinUI" },
                    { 46, "Frameworks para construir aplicações desktop multiplataforma com tecnologias web.", "Electron / Tauri" }
                });

            migrationBuilder.CreateIndex(
                name: "IX_tecnologias_Nome",
                table: "tecnologias",
                column: "Nome",
                unique: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "tecnologias");
        }
    }
}
