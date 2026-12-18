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
    }
}
