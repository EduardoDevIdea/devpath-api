using DevPath.Api.DTOs;
using DevPath.Api.Models;
using DevPath.Api.Repositories;
using DevPath.Api.Security;

namespace DevPath.Api.Services;

public interface ISuporteService
{
    Task<List<SuporteResponse>> GetAllAsync();
    Task<SuporteResponse> GetByIdAsync(int id);
    Task<SuporteResponse> CreateAsync(CreateSuporteRequest request);
    Task<SuporteResponse> UpdateAsync(int id, UpdateSuporteRequest request);
    Task DeleteAsync(int id);
}

public class SuporteService : ISuporteService
{
    private readonly ISuporteRepository _repository;
    private readonly IPasswordHasherService _passwordHasher;

    public SuporteService(ISuporteRepository repository, IPasswordHasherService passwordHasher)
    {
        _repository = repository;
        _passwordHasher = passwordHasher;
    }

    public async Task<List<SuporteResponse>> GetAllAsync()
    {
        var suportes = await _repository.GetAllAsync();
        return suportes.Select(ToResponse).ToList();
    }

    public async Task<SuporteResponse> GetByIdAsync(int id)
    {
        var suporte = await _repository.GetByIdAsync(id)
            ?? throw new KeyNotFoundException("Suporte não encontrado.");
        return ToResponse(suporte);
    }

    public async Task<SuporteResponse> CreateAsync(CreateSuporteRequest request)
    {
        var email = request.Email.Trim().ToLowerInvariant();
        if (await _repository.EmailExistsAsync(email))
            throw new InvalidOperationException("Já existe um suporte cadastrado com este e-mail.");

        var suporte = new Suporte
        {
            Nome = request.Nome.Trim(),
            Sobrenome = request.Sobrenome.Trim(),
            Email = email,
            SenhaHash = _passwordHasher.Hash(request.Senha),
            Tipo = "suporte",
            DataCriacao = DateTime.UtcNow
        };

        await _repository.AddAsync(suporte);
        await _repository.SaveChangesAsync();
        return ToResponse(suporte);
    }

    public async Task<SuporteResponse> UpdateAsync(int id, UpdateSuporteRequest request)
    {
        var suporte = await _repository.GetByIdAsync(id)
            ?? throw new KeyNotFoundException("Suporte não encontrado.");

        var email = request.Email.Trim().ToLowerInvariant();
        if (await _repository.EmailExistsAsync(email, id))
            throw new InvalidOperationException("Já existe um suporte cadastrado com este e-mail.");

        suporte.Nome = request.Nome.Trim();
        suporte.Sobrenome = request.Sobrenome.Trim();
        suporte.Email = email;

        if (!string.IsNullOrWhiteSpace(request.Senha))
            suporte.SenhaHash = _passwordHasher.Hash(request.Senha);

        _repository.Update(suporte);
        await _repository.SaveChangesAsync();
        return ToResponse(suporte);
    }

    public async Task DeleteAsync(int id)
    {
        var suporte = await _repository.GetByIdAsync(id)
            ?? throw new KeyNotFoundException("Suporte não encontrado.");

        if (await _repository.CountAsync() <= 1)
            throw new InvalidOperationException("Não é possível excluir o último suporte cadastrado.");

        _repository.Remove(suporte);
        await _repository.SaveChangesAsync();
    }

    private static SuporteResponse ToResponse(Suporte suporte) => new()
    {
        Id = suporte.Id,
        Nome = suporte.Nome,
        Sobrenome = suporte.Sobrenome,
        Email = suporte.Email,
        Tipo = suporte.Tipo,
        DataCriacao = suporte.DataCriacao
    };
}
