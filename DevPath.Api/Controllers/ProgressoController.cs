using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using DevPath.Api.DTOs;
using DevPath.Api.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace DevPath.Api.Controllers;

[ApiController]
[Route("api/progresso")]
[Authorize(Roles = "usuario")]
public class ProgressoController : ControllerBase
{
    private readonly IProgressoService _service;

    public ProgressoController(IProgressoService service)
    {
        _service = service;
    }

    [HttpGet("me")]
    [ProducesResponseType(typeof(ApiResponse<List<int>>), StatusCodes.Status200OK)]
    public async Task<IActionResult> GetMe()
    {
        var id = GetUsuarioIdFromToken();
        return Ok(ApiResponse<List<int>>.Ok(
            await _service.GetMeAsync(id), "Progresso carregado com sucesso."));
    }

    [HttpPut("me")]
    [ProducesResponseType(typeof(ApiResponse<List<int>>), StatusCodes.Status200OK)]
    public async Task<IActionResult> UpdateMe([FromBody] ProgressoRequest request)
    {
        var id = GetUsuarioIdFromToken();
        return Ok(ApiResponse<List<int>>.Ok(
            await _service.UpdateMeAsync(id, request), "Progresso salvo com sucesso."));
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
