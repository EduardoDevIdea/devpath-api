using DevPath.Api.DTOs;
using DevPath.Api.Models;
using DevPath.Api.Repositories;

namespace DevPath.Api.Services;

public interface IAreaService
{
    Task<List<AreaResponse>> GetAllAsync();
    Task<AreaResponse> GetByIdAsync(int id);
    Task<AreaResponse> CreateAsync(AreaRequest request);
    Task<AreaResponse> UpdateAsync(int id, AreaRequest request);
    Task DeleteAsync(int id);
}

public class AreaService : IAreaService
{
    private readonly IAreaRepository _repository;

    public AreaService(IAreaRepository repository)
    {
        _repository = repository;
    }

    public async Task<List<AreaResponse>> GetAllAsync()
    {
        var areas = await _repository.GetAllAsync();
        return areas.Select(ToResponse).ToList();
    }

    public async Task<AreaResponse> GetByIdAsync(int id)
    {
        var area = await _repository.GetByIdAsync(id)
            ?? throw new KeyNotFoundException("Área não encontrada.");
        return ToResponse(area);
    }

    public async Task<AreaResponse> CreateAsync(AreaRequest request)
    {
        var nome = request.Nome.Trim();
        if (await _repository.NameExistsAsync(nome))
            throw new InvalidOperationException("Já existe uma área cadastrada com este nome.");

        var area = new Area
        {
            Nome = nome,
            Descricao = request.Descricao.Trim()
        };

        await _repository.AddAsync(area);
        await _repository.SaveChangesAsync();
        return ToResponse(area);
    }

    public async Task<AreaResponse> UpdateAsync(int id, AreaRequest request)
    {
        var area = await _repository.GetByIdAsync(id)
            ?? throw new KeyNotFoundException("Área não encontrada.");

        var nome = request.Nome.Trim();
        if (await _repository.NameExistsAsync(nome, id))
            throw new InvalidOperationException("Já existe uma área cadastrada com este nome.");

        area.Nome = nome;
        area.Descricao = request.Descricao.Trim();

        _repository.Update(area);
        await _repository.SaveChangesAsync();
        return ToResponse(area);
    }

    public async Task DeleteAsync(int id)
    {
        var area = await _repository.GetByIdAsync(id)
            ?? throw new KeyNotFoundException("Área não encontrada.");

        if (await _repository.HasNiveisAsync(id))
            throw new InvalidOperationException("Não é possível excluir a área porque existem níveis cadastrados.");
        if (await _repository.HasTecnologiaAreaAsync(id))
            throw new InvalidOperationException("Não é possível excluir a área porque existem tecnologias vinculadas.");

        _repository.Remove(area);
        await _repository.SaveChangesAsync();
    }

    private static AreaResponse ToResponse(Area area) => new()
    {
        Id = area.Id,
        Nome = area.Nome,
        Descricao = area.Descricao
    };
}
