using System.ComponentModel.DataAnnotations;

namespace DevPath.Api.DTOs;

public class NivelAreaRequest
{
    [Required(ErrorMessage = "O nome do nível é obrigatório.")]
    [MaxLength(150)]
    public string Nome { get; set; } = string.Empty;

    [MaxLength(300)]
    public string? Dica { get; set; }

    [Range(1, int.MaxValue, ErrorMessage = "O número do nível deve ser maior que zero.")]
    public int Numero { get; set; }
}

public class NivelAreaResponse
{
    public int Id { get; set; }
    public int AreaId { get; set; }
    public int Numero { get; set; }
    public string Nome { get; set; } = string.Empty;
    public string? Dica { get; set; }
}
