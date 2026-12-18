using System.ComponentModel.DataAnnotations;

namespace DevPath.Api.Models;

public class Usuario
{
    public int Id { get; set; }

    [Required, MaxLength(100)]
    public string Nome { get; set; } = string.Empty;

    [Required, MaxLength(100)]
    public string Sobrenome { get; set; } = string.Empty;

    [Required, MaxLength(255)]
    public string Email { get; set; } = string.Empty;

    [Required]
    public string SenhaHash { get; set; } = string.Empty;

    [Required, MaxLength(20)]
    public string Tipo { get; set; } = "usuario";

    public DateTime DataCriacao { get; set; } = DateTime.UtcNow;
}
