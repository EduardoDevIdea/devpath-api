namespace DevPath.Api.Models;

public class UsuarioTecnologia
{
    public int Id { get; set; }

    public int UsuarioId { get; set; }
    public Usuario? Usuario { get; set; }

    public int TecnologiaId { get; set; }
    public Tecnologia? Tecnologia { get; set; }
}
