using DevPath.Api.DTOs;
using DevPath.Api.Models;
using DevPath.Api.Repositories;
using DevPath.Api.Security;

namespace DevPath.Api.Services;

public interface IUsuarioService
{
    Task<UsuarioResponse> GetByIdAsync(int id);
    Task<UsuarioResponse> UpdateAsync(int id, UpdateUsuarioRequest request);
}

public class UsuarioService : IUsuarioService
{
    private readonly IUsuarioRepository _repository;
    private readonly IPasswordHasherService _passwordHasher;

    public UsuarioService(IUsuarioRepository repository, IPasswordHasherService passwordHasher)
    {
        _repository = repository;
        _passwordHasher = passwordHasher;
    }

    public async Task<UsuarioResponse> GetByIdAsync(int id)
    {
        var usuario = await _repository.GetByIdAsync(id)
            ?? throw new KeyNotFoundException("Usuário não encontrado.");
        return ToResponse(usuario);
    }

    public async Task<UsuarioResponse> UpdateAsync(int id, UpdateUsuarioRequest request)
    {
        var usuario = await _repository.GetByIdAsync(id)
            ?? throw new KeyNotFoundException("Usuário não encontrado.");

        var email = request.Email.Trim().ToLowerInvariant();
        if (await _repository.EmailExistsAsync(email, id))
            throw new InvalidOperationException("Já existe um usuário cadastrado com este e-mail.");

        usuario.Nome = request.Nome.Trim();
        usuario.Sobrenome = request.Sobrenome.Trim();
        usuario.Email = email;

        if (!string.IsNullOrWhiteSpace(request.Senha))
            usuario.SenhaHash = _passwordHasher.Hash(request.Senha);

        _repository.Update(usuario);
        await _repository.SaveChangesAsync();
        return ToResponse(usuario);
    }

    private static UsuarioResponse ToResponse(Usuario usuario) => new()
    {
        Id = usuario.Id,
        Nome = usuario.Nome,
        Sobrenome = usuario.Sobrenome,
        Email = usuario.Email,
        Tipo = usuario.Tipo,
        DataCriacao = usuario.DataCriacao
    };
}
