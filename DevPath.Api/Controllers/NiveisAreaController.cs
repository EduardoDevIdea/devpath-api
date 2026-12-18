using DevPath.Api.DTOs;
using DevPath.Api.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace DevPath.Api.Controllers;

[ApiController]
[Route("api/areas/{areaId:int}/niveis")]
public class NiveisAreaController : ControllerBase
{
    private readonly INivelAreaService _service;

    public NiveisAreaController(INivelAreaService service)
    {
        _service = service;
    }

    [HttpGet]
    [AllowAnonymous]
    [ProducesResponseType(typeof(ApiResponse<List<NivelAreaResponse>>), StatusCodes.Status200OK)]
    public async Task<IActionResult> GetByArea(int areaId)
        => Ok(ApiResponse<List<NivelAreaResponse>>.Ok(
            await _service.GetByAreaAsync(areaId), "Níveis listados em ordem crescente de número."));

    [HttpPost]
    [Authorize(Roles = "suporte")]
    [ProducesResponseType(typeof(ApiResponse<NivelAreaResponse>), StatusCodes.Status201Created)]
    public async Task<IActionResult> Create(int areaId, [FromBody] NivelAreaRequest request)
    {
        var created = await _service.CreateAsync(areaId, request);
        return StatusCode(StatusCodes.Status201Created,
            ApiResponse<NivelAreaResponse>.Created(created, "Nível cadastrado com sucesso."));
    }

    [HttpPut("{id:int}")]
    [Authorize(Roles = "suporte")]
    [ProducesResponseType(typeof(ApiResponse<NivelAreaResponse>), StatusCodes.Status200OK)]
    public async Task<IActionResult> Update(int areaId, int id, [FromBody] NivelAreaRequest request)
        => Ok(ApiResponse<NivelAreaResponse>.Ok(
            await _service.UpdateAsync(areaId, id, request), "Nível atualizado com sucesso."));

    [HttpDelete("{id:int}")]
    [Authorize(Roles = "suporte")]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status200OK)]
    public async Task<IActionResult> Delete(int areaId, int id)
    {
        await _service.DeleteAsync(areaId, id);
        return Ok(ApiResponse<object>.Ok(null, "Nível removido com sucesso."));
    }
}
