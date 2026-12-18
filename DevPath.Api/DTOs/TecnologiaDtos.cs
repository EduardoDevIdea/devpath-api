using System.ComponentModel.DataAnnotations;

namespace DevPath.Api.DTOs;

public class TecnologiaRequest
{
    [Required(ErrorMessage = "O nome da tecnologia é obrigatório.")]
    [MaxLength(150)]
    public string Nome { get; set; } = string.Empty;

    [Required(ErrorMessage = "A descrição da tecnologia é obrigatória.")]
    [MaxLength(500)]
    public string Descricao { get; set; } = string.Empty;
}

public class TecnologiaResponse
{
    public int Id { get; set; }
    public string Nome { get; set; } = string.Empty;
    public string Descricao { get; set; } = string.Empty;
}
