using DevPath.Api.DTOs;
using DevPath.Api.Models;
using DevPath.Api.Repositories;

namespace DevPath.Api.Services;

public interface ITecnologiaService
{
    Task<List<TecnologiaResponse>> GetAllAsync();
    Task<TecnologiaResponse> GetByIdAsync(int id);
    Task<TecnologiaResponse> CreateAsync(TecnologiaRequest request);
    Task<TecnologiaResponse> UpdateAsync(int id, TecnologiaRequest request);
    Task DeleteAsync(int id);
}

public class TecnologiaService : ITecnologiaService
{
    private readonly ITecnologiaRepository _repository;

    public TecnologiaService(ITecnologiaRepository repository)
    {
        _repository = repository;
    }

    public async Task<List<TecnologiaResponse>> GetAllAsync()
    {
        var tecnologias = await _repository.GetAllAsync();
        return tecnologias.Select(ToResponse).ToList();
    }

    public async Task<TecnologiaResponse> GetByIdAsync(int id)
    {
        var tecnologia = await _repository.GetByIdAsync(id)
            ?? throw new KeyNotFoundException("Tecnologia não encontrada.");
        return ToResponse(tecnologia);
    }

    public async Task<TecnologiaResponse> CreateAsync(TecnologiaRequest request)
    {
        var nome = request.Nome.Trim();
        if (await _repository.NameExistsAsync(nome))
            throw new InvalidOperationException("Já existe uma tecnologia cadastrada com este nome.");

        var tecnologia = new Tecnologia
        {
            Nome = nome,
            Descricao = request.Descricao.Trim()
        };

        await _repository.AddAsync(tecnologia);
        await _repository.SaveChangesAsync();
        return ToResponse(tecnologia);
    }

    public async Task<TecnologiaResponse> UpdateAsync(int id, TecnologiaRequest request)
    {
        var tecnologia = await _repository.GetByIdAsync(id)
            ?? throw new KeyNotFoundException("Tecnologia não encontrada.");

        var nome = request.Nome.Trim();
        if (await _repository.NameExistsAsync(nome, id))
            throw new InvalidOperationException("Já existe uma tecnologia cadastrada com este nome.");

        tecnologia.Nome = nome;
        tecnologia.Descricao = request.Descricao.Trim();

        _repository.Update(tecnologia);
        await _repository.SaveChangesAsync();
        return ToResponse(tecnologia);
    }

    public async Task DeleteAsync(int id)
    {
        var tecnologia = await _repository.GetByIdAsync(id)
            ?? throw new KeyNotFoundException("Tecnologia não encontrada.");

        if (await _repository.HasVinculosAsync(id))
            throw new InvalidOperationException("Não é possível excluir a tecnologia porque existem vínculos com áreas ou usuários.");

        _repository.Remove(tecnologia);
        await _repository.SaveChangesAsync();
    }

    private static TecnologiaResponse ToResponse(Tecnologia tecnologia) => new()
    {
        Id = tecnologia.Id,
        Nome = tecnologia.Nome,
        Descricao = tecnologia.Descricao
    };
}
