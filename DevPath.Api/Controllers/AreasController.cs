using DevPath.Api.DTOs;
using DevPath.Api.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace DevPath.Api.Controllers;

[ApiController]
[Route("api/areas")]
public class AreasController : ControllerBase
{
    private readonly IAreaService _service;

    public AreasController(IAreaService service)
    {
        _service = service;
    }

    [HttpGet]
    [AllowAnonymous]
    [ProducesResponseType(typeof(ApiResponse<List<AreaResponse>>), StatusCodes.Status200OK)]
    public async Task<IActionResult> GetAll()
        => Ok(ApiResponse<List<AreaResponse>>.Ok(await _service.GetAllAsync(), "Áreas listadas com sucesso."));

    [HttpGet("{id:int}")]
    [AllowAnonymous]
    [ProducesResponseType(typeof(ApiResponse<AreaResponse>), StatusCodes.Status200OK)]
    public async Task<IActionResult> GetById(int id)
        => Ok(ApiResponse<AreaResponse>.Ok(await _service.GetByIdAsync(id), "Área encontrada."));

    [HttpPost]
    [Authorize(Roles = "suporte")]
    [ProducesResponseType(typeof(ApiResponse<AreaResponse>), StatusCodes.Status201Created)]
    public async Task<IActionResult> Create([FromBody] AreaRequest request)
    {
        var created = await _service.CreateAsync(request);
        return CreatedAtAction(nameof(GetById), new { id = created.Id },
            ApiResponse<AreaResponse>.Created(created, "Área cadastrada com sucesso."));
    }

    [HttpPut("{id:int}")]
    [Authorize(Roles = "suporte")]
    [ProducesResponseType(typeof(ApiResponse<AreaResponse>), StatusCodes.Status200OK)]
    public async Task<IActionResult> Update(int id, [FromBody] AreaRequest request)
        => Ok(ApiResponse<AreaResponse>.Ok(await _service.UpdateAsync(id, request), "Área atualizada com sucesso."));

    [HttpDelete("{id:int}")]
    [Authorize(Roles = "suporte")]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status200OK)]
    public async Task<IActionResult> Delete(int id)
    {
        await _service.DeleteAsync(id);
        return Ok(ApiResponse<object>.Ok(null, "Área excluída com sucesso."));
    }
}
