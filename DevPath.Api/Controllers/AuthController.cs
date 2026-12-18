using DevPath.Api.DTOs;
using DevPath.Api.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace DevPath.Api.Controllers;

[ApiController]
[Route("api/auth")]
public class AuthController : ControllerBase
{
    private readonly IAuthService _authService;

    public AuthController(IAuthService authService)
    {
        _authService = authService;
    }

    [HttpPost("login-suporte")]
    [AllowAnonymous]
    [ProducesResponseType(typeof(ApiResponse<AuthResponse>), StatusCodes.Status200OK)]
    public async Task<IActionResult> LoginSuporte([FromBody] LoginRequest request)
    {
        var response = await _authService.LoginSuporteAsync(request);
        return Ok(ApiResponse<AuthResponse>.Ok(response, "Login de suporte realizado com sucesso."));
    }

    [HttpPost("login-usuario")]
    [AllowAnonymous]
    [ProducesResponseType(typeof(ApiResponse<AuthResponse>), StatusCodes.Status200OK)]
    public async Task<IActionResult> LoginUsuario([FromBody] LoginRequest request)
    {
        var response = await _authService.LoginUsuarioAsync(request);
        return Ok(ApiResponse<AuthResponse>.Ok(response, "Login de usuário realizado com sucesso."));
    }

    [HttpPost("register-usuario")]
    [AllowAnonymous]
    [ProducesResponseType(typeof(ApiResponse<AuthResponse>), StatusCodes.Status201Created)]
    public async Task<IActionResult> RegisterUsuario([FromBody] RegisterUsuarioRequest request)
    {
        var response = await _authService.RegisterUsuarioAsync(request);
        return StatusCode(StatusCodes.Status201Created,
            ApiResponse<AuthResponse>.Created(response, "Usuário cadastrado com sucesso."));
    }
}
