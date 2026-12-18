using DevPath.Api.DTOs;
using DevPath.Api.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace DevPath.Api.Controllers;

[ApiController]
[Route("api/suportes")]
[Authorize(Roles = "suporte")]
public class SuportesController : ControllerBase
{
    private readonly ISuporteService _service;

    public SuportesController(ISuporteService service)
    {
        _service = service;
    }

    [HttpGet]
    [ProducesResponseType(typeof(ApiResponse<List<SuporteResponse>>), StatusCodes.Status200OK)]
    public async Task<IActionResult> GetAll()
        => Ok(ApiResponse<List<SuporteResponse>>.Ok(await _service.GetAllAsync(), "Suportes listados com sucesso."));

    [HttpGet("{id:int}")]
    [ProducesResponseType(typeof(ApiResponse<SuporteResponse>), StatusCodes.Status200OK)]
    public async Task<IActionResult> GetById(int id)
        => Ok(ApiResponse<SuporteResponse>.Ok(await _service.GetByIdAsync(id), "Suporte encontrado."));

    [HttpPost]
    [ProducesResponseType(typeof(ApiResponse<SuporteResponse>), StatusCodes.Status201Created)]
    public async Task<IActionResult> Create([FromBody] CreateSuporteRequest request)
    {
        var created = await _service.CreateAsync(request);
        return CreatedAtAction(nameof(GetById), new { id = created.Id },
            ApiResponse<SuporteResponse>.Created(created, "Suporte cadastrado com sucesso."));
    }

    [HttpPut("{id:int}")]
    [ProducesResponseType(typeof(ApiResponse<SuporteResponse>), StatusCodes.Status200OK)]
    public async Task<IActionResult> Update(int id, [FromBody] UpdateSuporteRequest request)
        => Ok(ApiResponse<SuporteResponse>.Ok(await _service.UpdateAsync(id, request), "Suporte atualizado com sucesso."));

    [HttpDelete("{id:int}")]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status200OK)]
    public async Task<IActionResult> Delete(int id)
    {
        await _service.DeleteAsync(id);
        return Ok(ApiResponse<object>.Ok(null, "Suporte excluído com sucesso."));
    }
}
