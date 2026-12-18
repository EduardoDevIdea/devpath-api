using DevPath.Api.DTOs;
using DevPath.Api.Models;
using DevPath.Api.Repositories;

namespace DevPath.Api.Services;

public interface INivelAreaService
{
    Task<List<NivelAreaResponse>> GetByAreaAsync(int areaId);
    Task<NivelAreaResponse> CreateAsync(int areaId, NivelAreaRequest request);
    Task<NivelAreaResponse> UpdateAsync(int areaId, int id, NivelAreaRequest request);
    Task DeleteAsync(int areaId, int id);
}

public class NivelAreaService : INivelAreaService
{
    private readonly INivelAreaRepository _nivelRepository;
    private readonly IAreaRepository _areaRepository;

    public NivelAreaService(INivelAreaRepository nivelRepository, IAreaRepository areaRepository)
    {
        _nivelRepository = nivelRepository;
        _areaRepository = areaRepository;
    }

    public async Task<List<NivelAreaResponse>> GetByAreaAsync(int areaId)
    {
        if (!await _areaRepository.ExistsAsync(areaId))
            throw new KeyNotFoundException("Área não encontrada.");

        var niveis = await _nivelRepository.GetByAreaAsync(areaId);
        return niveis.Select(ToResponse).ToList();
    }

    public async Task<NivelAreaResponse> CreateAsync(int areaId, NivelAreaRequest request)
    {
        if (!await _areaRepository.ExistsAsync(areaId))
            throw new KeyNotFoundException("Área não encontrada.");

        var nome = request.Nome.Trim();
        var dica = string.IsNullOrWhiteSpace(request.Dica) ? null : request.Dica.Trim();

        if (await _nivelRepository.NameExistsAsync(areaId, nome))
            throw new InvalidOperationException("Já existe um nível com este nome nesta área.");
        if (await _nivelRepository.NumeroExistsAsync(areaId, request.Numero))
            throw new InvalidOperationException("Já existe um nível com este número nesta área.");

        var nivel = new NivelArea
        {
            AreaId = areaId,
            Numero = request.Numero,
            Nome = nome,
            Dica = dica
        };

        await _nivelRepository.AddAsync(nivel);
        await _nivelRepository.SaveChangesAsync();
        return ToResponse(nivel);
    }

    public async Task<NivelAreaResponse> UpdateAsync(int areaId, int id, NivelAreaRequest request)
    {
        var nivel = await _nivelRepository.GetByIdAsync(id);
        if (nivel is null || nivel.AreaId != areaId)
            throw new KeyNotFoundException("Nível não encontrado nesta área.");

        var nome = request.Nome.Trim();
        var dica = string.IsNullOrWhiteSpace(request.Dica) ? null : request.Dica.Trim();

        if (await _nivelRepository.NameExistsAsync(areaId, nome, id))
            throw new InvalidOperationException("Já existe um nível com este nome nesta área.");
        if (await _nivelRepository.NumeroExistsAsync(areaId, request.Numero, id))
            throw new InvalidOperationException("Já existe um nível com este número nesta área.");

        nivel.Nome = nome;
        nivel.Dica = dica;
        nivel.Numero = request.Numero;

        _nivelRepository.Update(nivel);
        await _nivelRepository.SaveChangesAsync();
        return ToResponse(nivel);
    }

    public async Task DeleteAsync(int areaId, int id)
    {
        var nivel = await _nivelRepository.GetByIdAsync(id);
        if (nivel is null || nivel.AreaId != areaId)
            throw new KeyNotFoundException("Nível não encontrado nesta área.");

        if (await _nivelRepository.HasTecnologiaAreaAsync(id))
            throw new InvalidOperationException("Não é possível remover o nível porque existem tecnologias vinculadas.");

        _nivelRepository.Remove(nivel);
        await _nivelRepository.SaveChangesAsync();
    }

    private static NivelAreaResponse ToResponse(NivelArea nivel) => new()
    {
        Id = nivel.Id,
        AreaId = nivel.AreaId,
        Numero = nivel.Numero,
        Nome = nivel.Nome,
        Dica = nivel.Dica
    };
}
