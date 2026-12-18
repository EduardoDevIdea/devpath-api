using System.ComponentModel.DataAnnotations;

namespace DevPath.Api.DTOs;

public class ProgressoRequest
{
    [Required(ErrorMessage = "Informe a lista de tecnologias concluídas.")]
    public List<int>? TecnologiaIds { get; set; }
}
