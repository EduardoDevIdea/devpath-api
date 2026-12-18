using System.ComponentModel.DataAnnotations;

namespace DevPath.Api.Models;

public class Tecnologia
{
    public int Id { get; set; }

    [Required, MaxLength(150)]
    public string Nome { get; set; } = string.Empty;

    [Required, MaxLength(500)]
    public string Descricao { get; set; } = string.Empty;
}
