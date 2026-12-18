using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using DevPath.Api.DTOs;
using DevPath.Api.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace DevPath.Api.Controllers;

[ApiController]
[Route("api/usuarios")]
[Authorize]
public class UsuariosController : ControllerBase
{
    private readonly IUsuarioService _service;

    public UsuariosController(IUsuarioService service)
    {
        _service = service;
    }

    [HttpGet("me")]
    [ProducesResponseType(typeof(ApiResponse<UsuarioResponse>), StatusCodes.Status200OK)]
    public async Task<IActionResult> GetMe()
    {
        var id = GetUsuarioIdFromToken();
        return Ok(ApiResponse<UsuarioResponse>.Ok(await _service.GetByIdAsync(id), "Perfil recuperado com sucesso."));
    }

    [HttpPut("me")]
    [ProducesResponseType(typeof(ApiResponse<UsuarioResponse>), StatusCodes.Status200OK)]
    public async Task<IActionResult> UpdateMe([FromBody] UpdateUsuarioRequest request)
    {
        var id = GetUsuarioIdFromToken();
        return Ok(ApiResponse<UsuarioResponse>.Ok(await _service.UpdateAsync(id, request), "Perfil atualizado com sucesso."));
    }

    private int GetUsuarioIdFromToken()
    {
        var raw = User.FindFirstValue(JwtRegisteredClaimNames.Sub)
            ?? User.FindFirstValue("sub")
            ?? throw new UnauthorizedAccessException("Token inválido: identificador do usuário ausente.");

        if (!int.TryParse(raw, out var id))
            throw new UnauthorizedAccessException("Token inválido: identificador do usuário malformado.");

        return id;
    }
}
