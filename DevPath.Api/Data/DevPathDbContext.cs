using DevPath.Api.Data;
using DevPath.Api.Models;
using Microsoft.EntityFrameworkCore;

namespace DevPath.Api.Data;

public class DevPathDbContext : DbContext
{
    public DevPathDbContext(DbContextOptions<DevPathDbContext> options) : base(options)
    {
    }

    public DbSet<Suporte> Suportes => Set<Suporte>();
    public DbSet<Usuario> Usuarios => Set<Usuario>();
    public DbSet<Area> Areas => Set<Area>();
    public DbSet<NivelArea> NiveisArea => Set<NivelArea>();
    public DbSet<Tecnologia> Tecnologias => Set<Tecnologia>();
    public DbSet<TecnologiaArea> TecnologiaArea => Set<TecnologiaArea>();
    public DbSet<UsuarioTecnologia> UsuarioTecnologia => Set<UsuarioTecnologia>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.Entity<Suporte>(entity =>
        {
            entity.ToTable("suportes");
            entity.HasKey(e => e.Id);
            entity.Property(e => e.Nome).IsRequired().HasMaxLength(100);
            entity.Property(e => e.Sobrenome).IsRequired().HasMaxLength(100);
            entity.Property(e => e.Email).IsRequired().HasMaxLength(255);
            entity.Property(e => e.SenhaHash).IsRequired();
            entity.Property(e => e.Tipo).IsRequired().HasMaxLength(20).HasDefaultValue("suporte");
            entity.Property(e => e.DataCriacao).IsRequired();
            entity.HasIndex(e => e.Email).IsUnique();

            entity.HasData(new Suporte
            {
                Id = 1,
                Nome = "Admin",
                Sobrenome = "DevPath",
                Email = "suporte@email.com",
                SenhaHash = SeedPasswordHashes.Suporte123,
                Tipo = "suporte",
                DataCriacao = new DateTime(2026, 1, 1, 0, 0, 0, DateTimeKind.Utc)
            });
        });

        modelBuilder.Entity<Usuario>(entity =>
        {
            entity.ToTable("usuarios");
            entity.HasKey(e => e.Id);
            entity.Property(e => e.Nome).IsRequired().HasMaxLength(100);
            entity.Property(e => e.Sobrenome).IsRequired().HasMaxLength(100);
            entity.Property(e => e.Email).IsRequired().HasMaxLength(255);
            entity.Property(e => e.SenhaHash).IsRequired();
            entity.Property(e => e.Tipo).IsRequired().HasMaxLength(20).HasDefaultValue("usuario");
            entity.Property(e => e.DataCriacao).IsRequired();
            entity.HasIndex(e => e.Email).IsUnique();

            entity.HasData(
                new Usuario
                {
                    Id = 1,
                    Nome = "Lucas",
                    Sobrenome = "Almeida",
                    Email = "usuario@email.com",
                    SenhaHash = SeedPasswordHashes.Usuario123,
                    Tipo = "usuario",
                    DataCriacao = new DateTime(2026, 1, 1, 0, 0, 0, DateTimeKind.Utc)
                },
                new Usuario
                {
                    Id = 2,
                    Nome = "Usuario",
                    Sobrenome = "X",
                    Email = "usuariox@email.com",
                    SenhaHash = SeedPasswordHashes.UsuarioX123,
                    Tipo = "usuario",
                    DataCriacao = new DateTime(2026, 1, 1, 0, 0, 0, DateTimeKind.Utc)
                },
                new Usuario
                {
                    Id = 3,
                    Nome = "Usuario",
                    Sobrenome = "Y",
                    Email = "usuarioY@email.com",
                    SenhaHash = SeedPasswordHashes.UsuarioY123,
                    Tipo = "usuario",
                    DataCriacao = new DateTime(2026, 1, 1, 0, 0, 0, DateTimeKind.Utc)
                }
            );
        });

        modelBuilder.Entity<Area>(entity =>
        {
            entity.ToTable("areas");
            entity.HasKey(e => e.Id);
            entity.Property(e => e.Nome).IsRequired().HasMaxLength(150);
            entity.Property(e => e.Descricao).IsRequired().HasMaxLength(500);
            entity.HasIndex(e => e.Nome).IsUnique();

            entity.HasData(
                new Area { Id = 1, Nome = "Front-end", Descricao = "Desenvolvimento da interface visual, experiência do usuário e integração com APIs no navegador." },
                new Area { Id = 2, Nome = "Back-end", Descricao = "Regras de negócio, APIs REST, autenticação, segurança e persistência em bancos de dados." },
                new Area { Id = 3, Nome = "Full Stack", Descricao = "Atuação completa, conectando interface, API e banco de dados de ponta a ponta." },
                new Area { Id = 4, Nome = "Mobile", Descricao = "Criação de aplicativos para Android e iOS, com foco em usabilidade, sensores e publicação nas lojas." },
                new Area { Id = 5, Nome = "Desktop", Descricao = "Desenvolvimento de aplicações instaláveis para computadores, com interfaces nativas ou multiplataforma." },
                new Area { Id = 6, Nome = "Dados IA e Machine Learning", Descricao = "Análise e engenharia de dados, estatística e treinamento de modelos de Machine Learning e IA." },
                new Area { Id = 7, Nome = "DevOps", Descricao = "Automação de builds, testes, deploys, containers, infraestrutura como código e monitoramento." },
                new Area { Id = 8, Nome = "QA e Testes", Descricao = "Garantia de qualidade por meio de testes manuais, automatizados, de API, performance e carga." },
                new Area { Id = 9, Nome = "Sistemas Embarcados e IoT", Descricao = "Programação de microcontroladores, sensores e dispositivos conectados com foco em hardware." },
                new Area { Id = 10, Nome = "Jogos Digitais", Descricao = "Desenvolvimento de jogos, motores gráficos, física, narrativa interativa e publicação." },
                new Area { Id = 11, Nome = "Segurança da Informação (AppSec / Cibersegurança)", Descricao = "Proteção de sistemas, aplicações, redes e dados contra ataques, com análise de vulnerabilidades e defesa cibernética." }
            );
        });

        modelBuilder.Entity<NivelArea>(entity =>
        {
            entity.ToTable("niveis_area");
            entity.HasKey(e => e.Id);
            entity.Property(e => e.Nome).IsRequired().HasMaxLength(150);
            entity.Property(e => e.Dica).HasMaxLength(300);
            entity.Property(e => e.Numero).IsRequired();
            entity.HasOne(e => e.Area)
                .WithMany()
                .HasForeignKey(e => e.AreaId)
                .OnDelete(DeleteBehavior.Restrict);
            entity.HasIndex(e => new { e.AreaId, e.Nome }).IsUnique();
            entity.HasIndex(e => new { e.AreaId, e.Numero }).IsUnique();

            entity.HasData(
                // Front-end (AreaId 1)
                new NivelArea { Id = 1, AreaId = 1, Numero = 1, Nome = "Fundamentos e Versionamento", Dica = "(base recomendada para todos os caminhos)" },
                new NivelArea { Id = 2, AreaId = 1, Numero = 2, Nome = "Estrutura e Estilo Web", Dica = "(essencial antes de avançar para JavaScript)" },
                new NivelArea { Id = 3, AreaId = 1, Numero = 3, Nome = "Linguagens da Web", Dica = "(aprenda JavaScript antes de evoluir para TypeScript)" },
                new NivelArea { Id = 4, AreaId = 1, Numero = 4, Nome = "Frameworks e Bibliotecas", Dica = "(escolha um framework/biblioteca principal)" },
                // Back-end (AreaId 2)
                new NivelArea { Id = 5, AreaId = 2, Numero = 1, Nome = "Linguagem e POO", Dica = "(escolha uma das linguagens)" },
                new NivelArea { Id = 6, AreaId = 2, Numero = 2, Nome = "Bancos de Dados Relacionais", Dica = "(escolha um banco relacional)" },
                new NivelArea { Id = 7, AreaId = 2, Numero = 3, Nome = "Criação de APIs REST", Dica = "(escolha de acordo com a linguagem e POO)" },
                new NivelArea { Id = 8, AreaId = 2, Numero = 4, Nome = "Arquitetura e Containers", Dica = "(recomendado após dominar APIs REST)" },
                // Full Stack (AreaId 3)
                new NivelArea { Id = 9, AreaId = 3, Numero = 1, Nome = "Base Front-end", Dica = "(base recomendada para a interface web)" },
                new NivelArea { Id = 10, AreaId = 3, Numero = 2, Nome = "Base Back-end e Banco", Dica = "(escolha uma linguagem back-end e um banco relacional)" },
                new NivelArea { Id = 11, AreaId = 3, Numero = 3, Nome = "Integração e Infraestrutura", Dica = "(conecte o front-end à API e empacote com Docker)" },
                // Mobile (AreaId 4)
                new NivelArea { Id = 12, AreaId = 4, Numero = 1, Nome = "Fundamentos de Programação", Dica = "(essencial antes de escolher a plataforma)" },
                new NivelArea { Id = 13, AreaId = 4, Numero = 2, Nome = "Multiplataforma ou Nativo", Dica = "(escolha uma abordagem: multiplataforma ou nativo)" },
                new NivelArea { Id = 14, AreaId = 4, Numero = 3, Nome = "Armazenamento e Recursos", Dica = "(recomendado para persistência local no app)" },
                // Desktop (AreaId 5)
                new NivelArea { Id = 15, AreaId = 5, Numero = 1, Nome = "Linguagem e Base Desktop", Dica = "(escolha uma linguagem e domine lógica e POO)" },
                new NivelArea { Id = 16, AreaId = 5, Numero = 2, Nome = "Interfaces Nativas ou Multiplataforma", Dica = "(escolha entre interface nativa ou framework multiplataforma)" },
                new NivelArea { Id = 17, AreaId = 5, Numero = 3, Nome = "Empacotamento e Distribuição", Dica = "(prepare o build para instalar em Windows, macOS ou Linux)" },
                // Dados IA e Machine Learning (AreaId 6)
                new NivelArea { Id = 18, AreaId = 6, Numero = 1, Nome = "Base Matemática e Programação", Dica = "(base recomendada para todos os caminhos em dados)" },
                new NivelArea { Id = 19, AreaId = 6, Numero = 2, Nome = "Manipulação e Análise", Dica = "(essencial para limpar e explorar dados)" },
                new NivelArea { Id = 20, AreaId = 6, Numero = 3, Nome = "Machine Learning e IA", Dica = "(escolha conforme o foco em modelos clássicos ou redes neurais)" },
                // DevOps (AreaId 7)
                new NivelArea { Id = 21, AreaId = 7, Numero = 1, Nome = "Sistemas Operacionais e Redes", Dica = "(essencial antes de automatizar entregas)" },
                new NivelArea { Id = 22, AreaId = 7, Numero = 2, Nome = "Containers e Orquestração", Dica = "(comece por Docker antes de avançar para Kubernetes)" },
                new NivelArea { Id = 23, AreaId = 7, Numero = 3, Nome = "CI/CD e IaC", Dica = "(automatize pipelines e infraestrutura na nuvem)" },
                // QA e Testes (AreaId 8)
                new NivelArea { Id = 24, AreaId = 8, Numero = 1, Nome = "Testes de API e Banco", Dica = "(base recomendada para validar contratos e dados)" },
                new NivelArea { Id = 25, AreaId = 8, Numero = 2, Nome = "Frameworks de Automação", Dica = "(escolha uma ferramenta de automação E2E)" },
                new NivelArea { Id = 26, AreaId = 8, Numero = 3, Nome = "Performance e CI/CD", Dica = "(integre os testes ao pipeline de entrega)" },
                // Sistemas Embarcados e IoT (AreaId 9)
                new NivelArea { Id = 27, AreaId = 9, Numero = 1, Nome = "Linguagens de Baixo Nível", Dica = "(essencial para controlar hardware e memória)" },
                new NivelArea { Id = 28, AreaId = 9, Numero = 2, Nome = "Microcontroladores", Dica = "(escolha uma placa para iniciar seus projetos)" },
                new NivelArea { Id = 29, AreaId = 9, Numero = 3, Nome = "Protocolos de IoT", Dica = "(recomendado para comunicação entre dispositivos)" },
                // Jogos Digitais (AreaId 10)
                new NivelArea { Id = 30, AreaId = 10, Numero = 1, Nome = "Lógica e POO", Dica = "(escolha uma linguagem compatível com a engine desejada)" },
                new NivelArea { Id = 31, AreaId = 10, Numero = 2, Nome = "Motores de Jogo (Engines)", Dica = "(escolha uma engine principal para começar)" },
                new NivelArea { Id = 32, AreaId = 10, Numero = 3, Nome = "Versionamento e Publicação", Dica = "(base recomendada para gerenciar projetos e builds)" },
                // Segurança da Informação (AreaId 11)
                new NivelArea { Id = 33, AreaId = 11, Numero = 1, Nome = "Base de TI e Banco de Dados", Dica = "(essencial antes de estudar ataques e defesas)" },
                new NivelArea { Id = 34, AreaId = 11, Numero = 2, Nome = "Vulnerabilidades Web", Dica = "(base recomendada para entender riscos em aplicações)" },
                new NivelArea { Id = 35, AreaId = 11, Numero = 3, Nome = "Defesa e Análise", Dica = "(escolha conforme o foco em Red Team ou Blue Team)" }
            );
        });

        modelBuilder.Entity<Tecnologia>(entity =>
        {
            entity.ToTable("tecnologias");
            entity.HasKey(e => e.Id);
            entity.Property(e => e.Nome).IsRequired().HasMaxLength(150);
            entity.Property(e => e.Descricao).IsRequired().HasMaxLength(500);
            entity.HasIndex(e => e.Nome).IsUnique();

            entity.HasData(
                new Tecnologia { Id = 1, Nome = "Lógica de Programação", Descricao = "Variáveis, condicionais, laços de repetição e pensamento computacional." },
                new Tecnologia { Id = 2, Nome = "Git e GitHub", Descricao = "Controle de versão distribuído, branches, commits e pull requests." },
                new Tecnologia { Id = 3, Nome = "HTML5", Descricao = "Linguagem de marcação semântica para estruturar páginas web e acessibilidade." },
                new Tecnologia { Id = 4, Nome = "CSS3", Descricao = "Estilização moderna com Flexbox, Grid, responsividade e animações." },
                new Tecnologia { Id = 5, Nome = "JavaScript (ES6+)", Descricao = "Linguagem de programação da web para interatividade, DOM e requisições assíncronas." },
                new Tecnologia { Id = 6, Nome = "TypeScript", Descricao = "Superset tipado do JavaScript que traz segurança estática e escalabilidade." },
                new Tecnologia { Id = 7, Nome = "React", Descricao = "Biblioteca baseada em componentes com ecossistema amplo para interfaces web." },
                new Tecnologia { Id = 8, Nome = "Angular", Descricao = "Framework completo e opinativo com TypeScript nativo mantido pelo Google." },
                new Tecnologia { Id = 9, Nome = "Vue.js", Descricao = "Framework progressivo, intuitivo e reativo para construção de UIs." },
                new Tecnologia { Id = 10, Nome = "C# (.NET)", Descricao = "Linguagem fortemente tipada com alto desempenho para APIs e sistemas corporativos." },
                new Tecnologia { Id = 11, Nome = "Java", Descricao = "Linguagem robusta, orientada a objetos e amplamente usada em grandes empresas." },
                new Tecnologia { Id = 12, Nome = "Node.js", Descricao = "Ambiente de execução JavaScript/TypeScript no servidor com I/O assíncrono." },
                new Tecnologia { Id = 13, Nome = "Python", Descricao = "Linguagem de sintaxe limpa, produtiva para back-end, automação e dados." },
                new Tecnologia { Id = 14, Nome = "MySQL", Descricao = "Banco de dados relacional popular, leve e amplamente usado na web." },
                new Tecnologia { Id = 15, Nome = "PostgreSQL", Descricao = "Banco de dados relacional avançado, robusto e rico em recursos SQL." },
                new Tecnologia { Id = 16, Nome = "SQL Server", Descricao = "SGBD relacional da Microsoft com integração nativa ao ecossistema .NET." },
                new Tecnologia { Id = 17, Nome = "ASP.NET Core", Descricao = "Framework moderno e veloz para construção de APIs REST em C#." },
                new Tecnologia { Id = 18, Nome = "Spring Boot", Descricao = "Padrão de mercado para criação de APIs RESTful em Java." },
                new Tecnologia { Id = 19, Nome = "Express / NestJS", Descricao = "Frameworks para criação de APIs REST escaláveis em Node.js." },
                new Tecnologia { Id = 20, Nome = "Docker", Descricao = "Plataforma de containers para empacotar aplicações e bancos de forma portátil." },
                new Tecnologia { Id = 21, Nome = "Kubernetes", Descricao = "Orquestração de containers, escalabilidade automática e alta disponibilidade." },
                new Tecnologia { Id = 22, Nome = "React Native", Descricao = "Framework multiplataforma para apps Android e iOS usando React." },
                new Tecnologia { Id = 23, Nome = "Flutter", Descricao = "Kit de desenvolvimento multiplataforma da Google com linguagem Dart." },
                new Tecnologia { Id = 24, Nome = "Kotlin", Descricao = "Linguagem oficial moderna para desenvolvimento nativo Android." },
                new Tecnologia { Id = 25, Nome = "Swift", Descricao = "Linguagem oficial da Apple para desenvolvimento nativo iOS." },
                new Tecnologia { Id = 26, Nome = "SQL Avançado", Descricao = "Joins complexos, window functions, CTEs e otimização de consultas." },
                new Tecnologia { Id = 27, Nome = "Pandas e NumPy", Descricao = "Bibliotecas Python essenciais para análise, limpeza e cálculo vetorial de dados." },
                new Tecnologia { Id = 28, Nome = "Scikit-learn", Descricao = "Biblioteca Python para algoritmos clássicos de Machine Learning." },
                new Tecnologia { Id = 29, Nome = "PyTorch / TensorFlow", Descricao = "Frameworks líderes para Deep Learning e redes neurais." },
                new Tecnologia { Id = 30, Nome = "Linux", Descricao = "Administração de servidores, linha de comando, permissões e processos." },
                new Tecnologia { Id = 31, Nome = "CI/CD (GitHub Actions)", Descricao = "Automação de testes, builds e deploys contínuos." },
                new Tecnologia { Id = 32, Nome = "Terraform", Descricao = "Infraestrutura como Código (IaC) para provisionamento em nuvem." },
                new Tecnologia { Id = 33, Nome = "Postman / Insomnia", Descricao = "Ferramentas para testar e validar endpoints REST e contratos JSON." },
                new Tecnologia { Id = 34, Nome = "Cypress", Descricao = "Framework moderno para automação de testes end-to-end (E2E) na web." },
                new Tecnologia { Id = 35, Nome = "Playwright", Descricao = "Automação rápida multi-navegador com suporte a várias linguagens." },
                new Tecnologia { Id = 36, Nome = "C / C++", Descricao = "Linguagens de baixo nível com controle direto de memória e alta performance." },
                new Tecnologia { Id = 37, Nome = "Arduino / ESP32", Descricao = "Microcontroladores para prototipagem eletrônica e projetos de IoT." },
                new Tecnologia { Id = 38, Nome = "MQTT", Descricao = "Protocolo leve de mensageria ideal para dispositivos conectados e IoT." },
                new Tecnologia { Id = 39, Nome = "Unity", Descricao = "Motor de jogo versátil em C# para desenvolvimento 2D, 3D e mobile." },
                new Tecnologia { Id = 40, Nome = "Unreal Engine", Descricao = "Engine com alta fidelidade gráfica baseada em C++ e Blueprints." },
                new Tecnologia { Id = 41, Nome = "Godot", Descricao = "Engine leve e open-source com suporte a GDScript e C#." },
                new Tecnologia { Id = 42, Nome = "OWASP Top 10", Descricao = "Guia das principais vulnerabilidades web como SQL Injection, XSS e CSRF." },
                new Tecnologia { Id = 43, Nome = "Pentest Ético", Descricao = "Testes de intrusão controlados para identificar falhas de segurança." },
                new Tecnologia { Id = 44, Nome = "SIEM / Blue Team", Descricao = "Monitoramento, análise de logs e resposta a incidentes defensivos." },
                new Tecnologia { Id = 45, Nome = "WPF / WinUI", Descricao = "Frameworks da Microsoft para criar aplicações desktop nativas em C# no Windows." },
                new Tecnologia { Id = 46, Nome = "Electron / Tauri", Descricao = "Frameworks para construir aplicações desktop multiplataforma com tecnologias web." }
            );
        });

        modelBuilder.Entity<TecnologiaArea>(entity =>
        {
            entity.ToTable("tecnologia_area");
            entity.HasKey(e => e.Id);
            entity.HasOne(e => e.Tecnologia)
                .WithMany()
                .HasForeignKey(e => e.TecnologiaId)
                .OnDelete(DeleteBehavior.Restrict);
            entity.HasOne(e => e.Area)
                .WithMany()
                .HasForeignKey(e => e.AreaId)
                .OnDelete(DeleteBehavior.Restrict);
            entity.HasOne(e => e.Nivel)
                .WithMany()
                .HasForeignKey(e => e.NivelId)
                .OnDelete(DeleteBehavior.Restrict);
            entity.HasIndex(e => new { e.AreaId, e.TecnologiaId }).IsUnique();
            entity.HasIndex(e => e.NivelId);

            entity.HasData(
                // Front-end (AreaId 1)
                new TecnologiaArea { Id = 1, AreaId = 1, TecnologiaId = 1, NivelId = 1 },
                new TecnologiaArea { Id = 2, AreaId = 1, TecnologiaId = 2, NivelId = 1 },
                new TecnologiaArea { Id = 3, AreaId = 1, TecnologiaId = 3, NivelId = 2 },
                new TecnologiaArea { Id = 4, AreaId = 1, TecnologiaId = 4, NivelId = 2 },
                new TecnologiaArea { Id = 5, AreaId = 1, TecnologiaId = 5, NivelId = 3 },
                new TecnologiaArea { Id = 6, AreaId = 1, TecnologiaId = 6, NivelId = 3 },
                new TecnologiaArea { Id = 7, AreaId = 1, TecnologiaId = 7, NivelId = 4 },
                new TecnologiaArea { Id = 8, AreaId = 1, TecnologiaId = 8, NivelId = 4 },
                new TecnologiaArea { Id = 9, AreaId = 1, TecnologiaId = 9, NivelId = 4 },
                // Back-end (AreaId 2)
                new TecnologiaArea { Id = 10, AreaId = 2, TecnologiaId = 10, NivelId = 5 },
                new TecnologiaArea { Id = 11, AreaId = 2, TecnologiaId = 11, NivelId = 5 },
                new TecnologiaArea { Id = 12, AreaId = 2, TecnologiaId = 12, NivelId = 5 },
                new TecnologiaArea { Id = 13, AreaId = 2, TecnologiaId = 13, NivelId = 5 },
                new TecnologiaArea { Id = 14, AreaId = 2, TecnologiaId = 14, NivelId = 6 },
                new TecnologiaArea { Id = 15, AreaId = 2, TecnologiaId = 15, NivelId = 6 },
                new TecnologiaArea { Id = 16, AreaId = 2, TecnologiaId = 16, NivelId = 6 },
                new TecnologiaArea { Id = 17, AreaId = 2, TecnologiaId = 17, NivelId = 7 },
                new TecnologiaArea { Id = 18, AreaId = 2, TecnologiaId = 18, NivelId = 7 },
                new TecnologiaArea { Id = 19, AreaId = 2, TecnologiaId = 19, NivelId = 7 },
                new TecnologiaArea { Id = 20, AreaId = 2, TecnologiaId = 20, NivelId = 8 },
                // Full Stack (AreaId 3)
                new TecnologiaArea { Id = 21, AreaId = 3, TecnologiaId = 3, NivelId = 9 },
                new TecnologiaArea { Id = 22, AreaId = 3, TecnologiaId = 4, NivelId = 9 },
                new TecnologiaArea { Id = 23, AreaId = 3, TecnologiaId = 5, NivelId = 9 },
                new TecnologiaArea { Id = 24, AreaId = 3, TecnologiaId = 6, NivelId = 9 },
                new TecnologiaArea { Id = 25, AreaId = 3, TecnologiaId = 10, NivelId = 10 },
                new TecnologiaArea { Id = 26, AreaId = 3, TecnologiaId = 12, NivelId = 10 },
                new TecnologiaArea { Id = 27, AreaId = 3, TecnologiaId = 14, NivelId = 10 },
                new TecnologiaArea { Id = 28, AreaId = 3, TecnologiaId = 7, NivelId = 11 },
                new TecnologiaArea { Id = 29, AreaId = 3, TecnologiaId = 20, NivelId = 11 },
                // Mobile (AreaId 4)
                new TecnologiaArea { Id = 30, AreaId = 4, TecnologiaId = 1, NivelId = 12 },
                new TecnologiaArea { Id = 31, AreaId = 4, TecnologiaId = 2, NivelId = 12 },
                new TecnologiaArea { Id = 32, AreaId = 4, TecnologiaId = 22, NivelId = 13 },
                new TecnologiaArea { Id = 33, AreaId = 4, TecnologiaId = 23, NivelId = 13 },
                new TecnologiaArea { Id = 34, AreaId = 4, TecnologiaId = 24, NivelId = 13 },
                new TecnologiaArea { Id = 35, AreaId = 4, TecnologiaId = 25, NivelId = 13 },
                new TecnologiaArea { Id = 36, AreaId = 4, TecnologiaId = 14, NivelId = 14 },
                // Desktop (AreaId 5)
                new TecnologiaArea { Id = 37, AreaId = 5, TecnologiaId = 1, NivelId = 15 },
                new TecnologiaArea { Id = 38, AreaId = 5, TecnologiaId = 10, NivelId = 15 },
                new TecnologiaArea { Id = 39, AreaId = 5, TecnologiaId = 11, NivelId = 15 },
                new TecnologiaArea { Id = 40, AreaId = 5, TecnologiaId = 13, NivelId = 15 },
                new TecnologiaArea { Id = 41, AreaId = 5, TecnologiaId = 45, NivelId = 16 },
                new TecnologiaArea { Id = 42, AreaId = 5, TecnologiaId = 46, NivelId = 16 },
                new TecnologiaArea { Id = 43, AreaId = 5, TecnologiaId = 2, NivelId = 17 },
                new TecnologiaArea { Id = 44, AreaId = 5, TecnologiaId = 20, NivelId = 17 },
                // Dados IA e Machine Learning (AreaId 6)
                new TecnologiaArea { Id = 45, AreaId = 6, TecnologiaId = 13, NivelId = 18 },
                new TecnologiaArea { Id = 46, AreaId = 6, TecnologiaId = 26, NivelId = 18 },
                new TecnologiaArea { Id = 47, AreaId = 6, TecnologiaId = 27, NivelId = 19 },
                new TecnologiaArea { Id = 48, AreaId = 6, TecnologiaId = 28, NivelId = 20 },
                new TecnologiaArea { Id = 49, AreaId = 6, TecnologiaId = 29, NivelId = 20 },
                // DevOps (AreaId 7)
                new TecnologiaArea { Id = 50, AreaId = 7, TecnologiaId = 30, NivelId = 21 },
                new TecnologiaArea { Id = 51, AreaId = 7, TecnologiaId = 20, NivelId = 22 },
                new TecnologiaArea { Id = 52, AreaId = 7, TecnologiaId = 21, NivelId = 22 },
                new TecnologiaArea { Id = 53, AreaId = 7, TecnologiaId = 31, NivelId = 23 },
                new TecnologiaArea { Id = 54, AreaId = 7, TecnologiaId = 32, NivelId = 23 },
                // QA e Testes (AreaId 8)
                new TecnologiaArea { Id = 55, AreaId = 8, TecnologiaId = 33, NivelId = 24 },
                new TecnologiaArea { Id = 56, AreaId = 8, TecnologiaId = 14, NivelId = 24 },
                new TecnologiaArea { Id = 57, AreaId = 8, TecnologiaId = 34, NivelId = 25 },
                new TecnologiaArea { Id = 58, AreaId = 8, TecnologiaId = 35, NivelId = 25 },
                new TecnologiaArea { Id = 59, AreaId = 8, TecnologiaId = 31, NivelId = 26 },
                // Sistemas Embarcados e IoT (AreaId 9)
                new TecnologiaArea { Id = 60, AreaId = 9, TecnologiaId = 36, NivelId = 27 },
                new TecnologiaArea { Id = 61, AreaId = 9, TecnologiaId = 37, NivelId = 28 },
                new TecnologiaArea { Id = 62, AreaId = 9, TecnologiaId = 38, NivelId = 29 },
                // Jogos Digitais (AreaId 10)
                new TecnologiaArea { Id = 63, AreaId = 10, TecnologiaId = 10, NivelId = 30 },
                new TecnologiaArea { Id = 64, AreaId = 10, TecnologiaId = 36, NivelId = 30 },
                new TecnologiaArea { Id = 65, AreaId = 10, TecnologiaId = 39, NivelId = 31 },
                new TecnologiaArea { Id = 66, AreaId = 10, TecnologiaId = 40, NivelId = 31 },
                new TecnologiaArea { Id = 67, AreaId = 10, TecnologiaId = 41, NivelId = 31 },
                new TecnologiaArea { Id = 68, AreaId = 10, TecnologiaId = 2, NivelId = 32 },
                // Segurança da Informação (AreaId 11)
                new TecnologiaArea { Id = 69, AreaId = 11, TecnologiaId = 30, NivelId = 33 },
                new TecnologiaArea { Id = 70, AreaId = 11, TecnologiaId = 26, NivelId = 33 },
                new TecnologiaArea { Id = 71, AreaId = 11, TecnologiaId = 42, NivelId = 34 },
                new TecnologiaArea { Id = 72, AreaId = 11, TecnologiaId = 43, NivelId = 35 },
                new TecnologiaArea { Id = 73, AreaId = 11, TecnologiaId = 44, NivelId = 35 }
            );
        });

        modelBuilder.Entity<UsuarioTecnologia>(entity =>
        {
            entity.ToTable("usuario_tecnologia");
            entity.HasKey(e => e.Id);
            entity.HasOne(e => e.Usuario)
                .WithMany()
                .HasForeignKey(e => e.UsuarioId)
                .OnDelete(DeleteBehavior.Restrict);
            entity.HasOne(e => e.Tecnologia)
                .WithMany()
                .HasForeignKey(e => e.TecnologiaId)
                .OnDelete(DeleteBehavior.Restrict);
            entity.HasIndex(e => new { e.UsuarioId, e.TecnologiaId }).IsUnique();

            entity.HasData(
                // usuario@email.com
                new UsuarioTecnologia { Id = 1, UsuarioId = 1, TecnologiaId = 1 },
                new UsuarioTecnologia { Id = 2, UsuarioId = 1, TecnologiaId = 3 },
                new UsuarioTecnologia { Id = 3, UsuarioId = 1, TecnologiaId = 4 },
                // usuariox@email.com
                new UsuarioTecnologia { Id = 4, UsuarioId = 2, TecnologiaId = 1 },
                new UsuarioTecnologia { Id = 5, UsuarioId = 2, TecnologiaId = 3 },
                new UsuarioTecnologia { Id = 6, UsuarioId = 2, TecnologiaId = 4 },
                new UsuarioTecnologia { Id = 7, UsuarioId = 2, TecnologiaId = 5 },
                // usuarioY@email.com
                new UsuarioTecnologia { Id = 8, UsuarioId = 3, TecnologiaId = 1 },
                new UsuarioTecnologia { Id = 9, UsuarioId = 3, TecnologiaId = 2 },
                new UsuarioTecnologia { Id = 10, UsuarioId = 3, TecnologiaId = 7 }
            );
        });
    }
}
