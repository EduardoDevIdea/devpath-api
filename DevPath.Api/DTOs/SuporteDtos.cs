using System.ComponentModel.DataAnnotations;

namespace DevPath.Api.DTOs;

public class CreateSuporteRequest
{
    [Required(ErrorMessage = "O nome é obrigatório.")]
    [MaxLength(100)]
    public string Nome { get; set; } = string.Empty;

    [Required(ErrorMessage = "O sobrenome é obrigatório.")]
    [MaxLength(100)]
    public string Sobrenome { get; set; } = string.Empty;

    [Required(ErrorMessage = "O e-mail é obrigatório.")]
    [EmailAddress(ErrorMessage = "Informe um e-mail válido.")]
    [MaxLength(255)]
    public string Email { get; set; } = string.Empty;

    [Required(ErrorMessage = "A senha é obrigatória.")]
    [MinLength(3, ErrorMessage = "A senha deve ter ao menos 3 caracteres.")]
    public string Senha { get; set; } = string.Empty;
}

public class UpdateSuporteRequest
{
    [Required(ErrorMessage = "O nome é obrigatório.")]
    [MaxLength(100)]
    public string Nome { get; set; } = string.Empty;

    [Required(ErrorMessage = "O sobrenome é obrigatório.")]
    [MaxLength(100)]
    public string Sobrenome { get; set; } = string.Empty;

    [Required(ErrorMessage = "O e-mail é obrigatório.")]
    [EmailAddress(ErrorMessage = "Informe um e-mail válido.")]
    [MaxLength(255)]
    public string Email { get; set; } = string.Empty;

    [MinLength(3, ErrorMessage = "A senha deve ter ao menos 3 caracteres.")]
    public string? Senha { get; set; }
}

public class SuporteResponse
{
    public int Id { get; set; }
    public string Nome { get; set; } = string.Empty;
    public string Sobrenome { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string Tipo { get; set; } = "suporte";
    public DateTime DataCriacao { get; set; }
}
