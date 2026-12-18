using System.ComponentModel.DataAnnotations;

namespace DevPath.Api.Models;

public class NivelArea
{
    public int Id { get; set; }

    [Required, MaxLength(150)]
    public string Nome { get; set; } = string.Empty;

    [MaxLength(300)]
    public string? Dica { get; set; }

    public int Numero { get; set; }

    public int AreaId { get; set; }
    public Area? Area { get; set; }
}
