using DevPath.Api.DTOs;
using DevPath.Api.Models;
using DevPath.Api.Repositories;

namespace DevPath.Api.Services;

public interface ITecnologiaAreaService
{
    Task<List<TecnologiaAreaResponse>> GetByAreaAsync(int areaId);
    Task<TecnologiaAreaResponse> CreateAsync(int areaId, TecnologiaAreaCreateRequest request);
    Task<TecnologiaAreaResponse> UpdateAsync(int id, TecnologiaAreaUpdateRequest request);
    Task DeleteAsync(int id);
    Task<List<RoadmapAreaResponse>> GetRoadmapAsync();
}

public class TecnologiaAreaService : ITecnologiaAreaService
{
    private readonly ITecnologiaAreaRepository _linkRepository;
    private readonly IAreaRepository _areaRepository;
    private readonly INivelAreaRepository _nivelRepository;
    private readonly ITecnologiaRepository _tecnologiaRepository;

    public TecnologiaAreaService(
        ITecnologiaAreaRepository linkRepository,
        IAreaRepository areaRepository,
        INivelAreaRepository nivelRepository,
        ITecnologiaRepository tecnologiaRepository)
    {
        _linkRepository = linkRepository;
        _areaRepository = areaRepository;
        _nivelRepository = nivelRepository;
        _tecnologiaRepository = tecnologiaRepository;
    }

    public async Task<List<TecnologiaAreaResponse>> GetByAreaAsync(int areaId)
    {
        if (!await _areaRepository.ExistsAsync(areaId))
            throw new KeyNotFoundException("Área não encontrada.");

        var links = await _linkRepository.GetByAreaAsync(areaId);
        return links.Select(ToResponse).ToList();
    }

    public async Task<TecnologiaAreaResponse> CreateAsync(int areaId, TecnologiaAreaCreateRequest request)
    {
        if (!await _areaRepository.ExistsAsync(areaId))
            throw new KeyNotFoundException("Área não encontrada.");

        var tecnologia = await _tecnologiaRepository.GetByIdAsync(request.TecnologiaId)
            ?? throw new KeyNotFoundException("Tecnologia não encontrada.");

        var nivel = await _nivelRepository.GetByIdAsync(request.NivelId)
            ?? throw new KeyNotFoundException("Nível não encontrado.");

        if (nivel.AreaId != areaId)
            throw new ArgumentException("O nível informado não pertence à área selecionada.");

        if (await _linkRepository.ExistsAsync(areaId, request.TecnologiaId))
            throw new InvalidOperationException("Esta tecnologia já está vinculada a esta área.");

        var link = new TecnologiaArea
        {
            AreaId = areaId,
            TecnologiaId = request.TecnologiaId,
            NivelId = request.NivelId
        };

        await _linkRepository.AddAsync(link);
        await _linkRepository.SaveChangesAsync();

        return BuildResponse(link, nivel, tecnologia);
    }

    public async Task<TecnologiaAreaResponse> UpdateAsync(int id, TecnologiaAreaUpdateRequest request)
    {
        var link = await _linkRepository.GetByIdAsync(id)
            ?? throw new KeyNotFoundException("Vínculo TecnologiaArea não encontrado.");

        var tecnologia = await _tecnologiaRepository.GetByIdAsync(request.TecnologiaId)
            ?? throw new KeyNotFoundException("Tecnologia não encontrada.");

        var nivel = await _nivelRepository.GetByIdAsync(request.NivelId)
            ?? throw new KeyNotFoundException("Nível não encontrado.");

        if (nivel.AreaId != link.AreaId)
            throw new ArgumentException("O nível informado não pertence à área do vínculo.");

        if (await _linkRepository.ExistsAsync(link.AreaId, request.TecnologiaId, id))
            throw new InvalidOperationException("Esta tecnologia já está vinculada a esta área.");

        link.TecnologiaId = request.TecnologiaId;
        link.NivelId = request.NivelId;

        _linkRepository.Update(link);
        await _linkRepository.SaveChangesAsync();

        return BuildResponse(link, nivel, tecnologia);
    }

    public async Task DeleteAsync(int id)
    {
        var link = await _linkRepository.GetByIdAsync(id)
            ?? throw new KeyNotFoundException("Vínculo TecnologiaArea não encontrado.");

        _linkRepository.Remove(link);
        await _linkRepository.SaveChangesAsync();
    }

    public async Task<List<RoadmapAreaResponse>> GetRoadmapAsync()
    {
        var areas = await _areaRepository.GetAllAsync();
        var niveis = await _nivelRepository.GetAllOrderedAsync();
        var links = await _linkRepository.GetAllWithDetailsAsync();

        return areas.Select(area =>
        {
            var areaLevels = niveis
                .Where(n => n.AreaId == area.Id)
                .OrderBy(n => n.Numero)
                .Select(nivel => new RoadmapNivelResponse
                {
                    Id = nivel.Id,
                    Numero = nivel.Numero,
                    Nome = nivel.Nome,
                    Dica = nivel.Dica,
                    Tecnologias = links
                        .Where(link => link.NivelId == nivel.Id && link.Tecnologia is not null)
                        .OrderBy(link => link.Tecnologia!.Nome)
                        .Select(link => new RoadmapTecnologiaResponse
                        {
                            Id = link.TecnologiaId,
                            Nome = link.Tecnologia!.Nome,
                            Descricao = link.Tecnologia.Descricao
                        })
                        .ToList()
                })
                .ToList();

            return new RoadmapAreaResponse
            {
                AreaId = area.Id,
                Nome = area.Nome,
                Descricao = area.Descricao,
                Niveis = areaLevels
            };
        }).ToList();
    }

    private static TecnologiaAreaResponse ToResponse(TecnologiaArea link) => new()
    {
        Id = link.Id,
        AreaId = link.AreaId,
        NivelId = link.NivelId,
        NivelNumero = link.Nivel?.Numero ?? 0,
        NivelNome = link.Nivel?.Nome ?? string.Empty,
        TecnologiaId = link.TecnologiaId,
        TecnologiaNome = link.Tecnologia?.Nome ?? string.Empty,
        TecnologiaDescricao = link.Tecnologia?.Descricao ?? string.Empty
    };

    private static TecnologiaAreaResponse BuildResponse(
        TecnologiaArea link, NivelArea nivel, Tecnologia tecnologia) => new()
    {
        Id = link.Id,
        AreaId = link.AreaId,
        NivelId = nivel.Id,
        NivelNumero = nivel.Numero,
        NivelNome = nivel.Nome,
        TecnologiaId = tecnologia.Id,
        TecnologiaNome = tecnologia.Nome,
        TecnologiaDescricao = tecnologia.Descricao
    };
}
