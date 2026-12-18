using DevPath.Api.DTOs;
using DevPath.Api.Models;
using DevPath.Api.Repositories;
using DevPath.Api.Security;

namespace DevPath.Api.Services;

public interface IAuthService
{
    Task<AuthResponse> LoginSuporteAsync(LoginRequest request);
    Task<AuthResponse> LoginUsuarioAsync(LoginRequest request);
    Task<AuthResponse> RegisterUsuarioAsync(RegisterUsuarioRequest request);
}

public class AuthService : IAuthService
{
    private readonly ISuporteRepository _suporteRepository;
    private readonly IUsuarioRepository _usuarioRepository;
    private readonly IPasswordHasherService _passwordHasher;
    private readonly IJwtTokenService _jwtTokenService;

    public AuthService(
        ISuporteRepository suporteRepository,
        IUsuarioRepository usuarioRepository,
        IPasswordHasherService passwordHasher,
        IJwtTokenService jwtTokenService)
    {
        _suporteRepository = suporteRepository;
        _usuarioRepository = usuarioRepository;
        _passwordHasher = passwordHasher;
        _jwtTokenService = jwtTokenService;
    }

    public async Task<AuthResponse> LoginSuporteAsync(LoginRequest request)
    {
        var email = NormalizeEmail(request.Email);
        var suporte = await _suporteRepository.GetByEmailAsync(email);

        if (suporte is null || !_passwordHasher.Verify(suporte.SenhaHash, request.Senha))
            throw new UnauthorizedAccessException("E-mail ou senha inválidos.");

        var token = _jwtTokenService.GenerateToken(suporte.Id, suporte.Nome, suporte.Sobrenome, suporte.Email, "suporte");
        return BuildAuthResponse(token, suporte.Id, suporte.Nome, suporte.Sobrenome, suporte.Email, "suporte");
    }

    public async Task<AuthResponse> LoginUsuarioAsync(LoginRequest request)
    {
        var email = NormalizeEmail(request.Email);
        var usuario = await _usuarioRepository.GetByEmailAsync(email);

        if (usuario is null || !_passwordHasher.Verify(usuario.SenhaHash, request.Senha))
            throw new UnauthorizedAccessException("E-mail ou senha inválidos.");

        var token = _jwtTokenService.GenerateToken(usuario.Id, usuario.Nome, usuario.Sobrenome, usuario.Email, "usuario");
        return BuildAuthResponse(token, usuario.Id, usuario.Nome, usuario.Sobrenome, usuario.Email, "usuario");
    }

    public async Task<AuthResponse> RegisterUsuarioAsync(RegisterUsuarioRequest request)
    {
        var email = NormalizeEmail(request.Email);
        if (await _usuarioRepository.EmailExistsAsync(email))
            throw new InvalidOperationException("Já existe um usuário cadastrado com este e-mail.");

        var usuario = new Usuario
        {
            Nome = request.Nome.Trim(),
            Sobrenome = request.Sobrenome.Trim(),
            Email = email,
            SenhaHash = _passwordHasher.Hash(request.Senha),
            Tipo = "usuario",
            DataCriacao = DateTime.UtcNow
        };

        await _usuarioRepository.AddAsync(usuario);
        await _usuarioRepository.SaveChangesAsync();

        var token = _jwtTokenService.GenerateToken(usuario.Id, usuario.Nome, usuario.Sobrenome, usuario.Email, "usuario");
        return BuildAuthResponse(token, usuario.Id, usuario.Nome, usuario.Sobrenome, usuario.Email, "usuario");
    }

    private static string NormalizeEmail(string email) => email.Trim().ToLowerInvariant();

    private static AuthResponse BuildAuthResponse(
        JwtTokenResult token, int id, string nome, string sobrenome, string email, string tipo)
        => new()
        {
            Token = token.Token,
            Expiracao = token.ExpiraEm,
            Id = id,
            Nome = nome,
            Sobrenome = sobrenome,
            Email = email,
            Tipo = tipo
        };
}
