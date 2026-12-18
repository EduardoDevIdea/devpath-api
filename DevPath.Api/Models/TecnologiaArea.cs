namespace DevPath.Api.Models;

public class TecnologiaArea
{
    public int Id { get; set; }

    public int TecnologiaId { get; set; }
    public Tecnologia? Tecnologia { get; set; }

    public int AreaId { get; set; }
    public Area? Area { get; set; }

    public int NivelId { get; set; }
    public NivelArea? Nivel { get; set; }
}
