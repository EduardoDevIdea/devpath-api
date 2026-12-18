using DevPath.Api.DTOs;
using DevPath.Api.Models;
using DevPath.Api.Repositories;

namespace DevPath.Api.Services;

public interface IProgressoService
{
    Task<List<int>> GetMeAsync(int usuarioId);
    Task<List<int>> UpdateMeAsync(int usuarioId, ProgressoRequest request);
}

public class ProgressoService : IProgressoService
{
    private readonly IUsuarioTecnologiaRepository _progressoRepository;
    private readonly ITecnologiaRepository _tecnologiaRepository;
    private readonly IUsuarioRepository _usuarioRepository;

    public ProgressoService(
        IUsuarioTecnologiaRepository progressoRepository,
        ITecnologiaRepository tecnologiaRepository,
        IUsuarioRepository usuarioRepository)
    {
        _progressoRepository = progressoRepository;
        _tecnologiaRepository = tecnologiaRepository;
        _usuarioRepository = usuarioRepository;
    }

    public async Task<List<int>> GetMeAsync(int usuarioId)
    {
        await EnsureUsuarioExistsAsync(usuarioId);
        return await _progressoRepository.GetTecnologiaIdsAsync(usuarioId);
    }

    public async Task<List<int>> UpdateMeAsync(int usuarioId, ProgressoRequest request)
    {
        await EnsureUsuarioExistsAsync(usuarioId);

        var tecnologiaIds = (request.TecnologiaIds ?? new List<int>())
            .Distinct()
            .OrderBy(id => id)
            .ToList();

        if (tecnologiaIds.Count > 0)
        {
            var existingIds = await _tecnologiaRepository.GetExistingIdsAsync(tecnologiaIds);
            if (existingIds.Count != tecnologiaIds.Count)
                throw new ArgumentException("Uma ou mais tecnologias informadas não existem.");
        }

        var currentLinks = await _progressoRepository.GetByUsuarioIdAsync(usuarioId);
        _progressoRepository.RemoveRange(currentLinks);

        var newLinks = tecnologiaIds.Select(tecnologiaId => new UsuarioTecnologia
        {
            UsuarioId = usuarioId,
            TecnologiaId = tecnologiaId
        });
        await _progressoRepository.AddRangeAsync(newLinks);

        await _progressoRepository.SaveChangesAsync();
        return tecnologiaIds;
    }

    private async Task EnsureUsuarioExistsAsync(int usuarioId)
    {
        var usuario = await _usuarioRepository.GetByIdAsync(usuarioId);
        if (usuario is null)
            throw new KeyNotFoundException("Usuário não encontrado.");
    }
}
