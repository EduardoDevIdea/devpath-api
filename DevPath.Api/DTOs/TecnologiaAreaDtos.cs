using System.ComponentModel.DataAnnotations;

namespace DevPath.Api.DTOs;

public class TecnologiaAreaCreateRequest
{
    [Range(1, int.MaxValue, ErrorMessage = "Informe uma tecnologia válida.")]
    public int TecnologiaId { get; set; }

    [Range(1, int.MaxValue, ErrorMessage = "Informe um nível válido.")]
    public int NivelId { get; set; }
}

public class TecnologiaAreaUpdateRequest
{
    [Range(1, int.MaxValue, ErrorMessage = "Informe uma tecnologia válida.")]
    public int TecnologiaId { get; set; }

    [Range(1, int.MaxValue, ErrorMessage = "Informe um nível válido.")]
    public int NivelId { get; set; }
}

public class TecnologiaAreaResponse
{
    public int Id { get; set; }
    public int AreaId { get; set; }
    public int NivelId { get; set; }
    public int NivelNumero { get; set; }
    public string NivelNome { get; set; } = string.Empty;
    public int TecnologiaId { get; set; }
    public string TecnologiaNome { get; set; } = string.Empty;
    public string TecnologiaDescricao { get; set; } = string.Empty;
}

public class RoadmapAreaResponse
{
    public int AreaId { get; set; }
    public string Nome { get; set; } = string.Empty;
    public string Descricao { get; set; } = string.Empty;
    public List<RoadmapNivelResponse> Niveis { get; set; } = new();
}

public class RoadmapNivelResponse
{
    public int Id { get; set; }
    public int Numero { get; set; }
    public string Nome { get; set; } = string.Empty;
    public string? Dica { get; set; }
    public List<RoadmapTecnologiaResponse> Tecnologias { get; set; } = new();
}

public class RoadmapTecnologiaResponse
{
    public int Id { get; set; }
    public string Nome { get; set; } = string.Empty;
    public string Descricao { get; set; } = string.Empty;
}
