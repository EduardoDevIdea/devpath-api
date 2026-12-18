using DevPath.Api.DTOs;
using DevPath.Api.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace DevPath.Api.Controllers;

[ApiController]
[Route("api/areas/{areaId:int}/tecnologias")]
public class AreasTecnologiasController : ControllerBase
{
    private readonly ITecnologiaAreaService _service;

    public AreasTecnologiasController(ITecnologiaAreaService service)
    {
        _service = service;
    }

    [HttpGet]
    [AllowAnonymous]
    [ProducesResponseType(typeof(ApiResponse<List<TecnologiaAreaResponse>>), StatusCodes.Status200OK)]
    public async Task<IActionResult> GetByArea(int areaId)
        => Ok(ApiResponse<List<TecnologiaAreaResponse>>.Ok(
            await _service.GetByAreaAsync(areaId), "Tecnologias da área listadas com sucesso."));

    [HttpPost]
    [Authorize(Roles = "suporte")]
    [ProducesResponseType(typeof(ApiResponse<TecnologiaAreaResponse>), StatusCodes.Status201Created)]
    public async Task<IActionResult> Create(int areaId, [FromBody] TecnologiaAreaCreateRequest request)
    {
        var created = await _service.CreateAsync(areaId, request);
        return StatusCode(StatusCodes.Status201Created,
            ApiResponse<TecnologiaAreaResponse>.Created(created, "Tecnologia vinculada à área com sucesso."));
    }
}

[ApiController]
[Route("api/tecnologia-area")]
[Authorize(Roles = "suporte")]
public class TecnologiaAreaController : ControllerBase
{
    private readonly ITecnologiaAreaService _service;

    public TecnologiaAreaController(ITecnologiaAreaService service)
    {
        _service = service;
    }

    [HttpPut("{id:int}")]
    [ProducesResponseType(typeof(ApiResponse<TecnologiaAreaResponse>), StatusCodes.Status200OK)]
    public async Task<IActionResult> Update(int id, [FromBody] TecnologiaAreaUpdateRequest request)
        => Ok(ApiResponse<TecnologiaAreaResponse>.Ok(
            await _service.UpdateAsync(id, request), "Vínculo atualizado com sucesso."));

    [HttpDelete("{id:int}")]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status200OK)]
    public async Task<IActionResult> Delete(int id)
    {
        await _service.DeleteAsync(id);
        return Ok(ApiResponse<object>.Ok(null, "Vínculo removido com sucesso."));
    }
}
