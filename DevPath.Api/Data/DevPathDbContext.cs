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

            entity.HasData(new Usuario
            {
                Id = 1,
                Nome = "Lucas",
                Sobrenome = "Almeida",
                Email = "usuario@email.com",
                SenhaHash = SeedPasswordHashes.Usuario123,
                Tipo = "usuario",
                DataCriacao = new DateTime(2026, 1, 1, 0, 0, 0, DateTimeKind.Utc)
            });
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
    }
}
