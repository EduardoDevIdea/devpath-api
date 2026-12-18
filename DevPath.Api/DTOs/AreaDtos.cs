using System.ComponentModel.DataAnnotations;

namespace DevPath.Api.DTOs;

public class AreaRequest
{
    [Required(ErrorMessage = "O nome da área é obrigatório.")]
    [MaxLength(150)]
    public string Nome { get; set; } = string.Empty;

    [Required(ErrorMessage = "A descrição da área é obrigatória.")]
    [MaxLength(500)]
    public string Descricao { get; set; } = string.Empty;
}

public class AreaResponse
{
    public int Id { get; set; }
    public string Nome { get; set; } = string.Empty;
    public string Descricao { get; set; } = string.Empty;
}
