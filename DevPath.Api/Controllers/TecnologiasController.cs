using DevPath.Api.DTOs;
using DevPath.Api.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace DevPath.Api.Controllers;

[ApiController]
[Route("api/tecnologias")]
public class TecnologiasController : ControllerBase
{
    private readonly ITecnologiaService _service;

    public TecnologiasController(ITecnologiaService service)
    {
        _service = service;
    }

    [HttpGet]
    [AllowAnonymous]
    [ProducesResponseType(typeof(ApiResponse<List<TecnologiaResponse>>), StatusCodes.Status200OK)]
    public async Task<IActionResult> GetAll()
        => Ok(ApiResponse<List<TecnologiaResponse>>.Ok(
            await _service.GetAllAsync(), "Tecnologias listadas com sucesso."));

    [HttpGet("{id:int}")]
    [AllowAnonymous]
    [ProducesResponseType(typeof(ApiResponse<TecnologiaResponse>), StatusCodes.Status200OK)]
    public async Task<IActionResult> GetById(int id)
        => Ok(ApiResponse<TecnologiaResponse>.Ok(
            await _service.GetByIdAsync(id), "Tecnologia encontrada."));

    [HttpPost]
    [Authorize(Roles = "suporte")]
    [ProducesResponseType(typeof(ApiResponse<TecnologiaResponse>), StatusCodes.Status201Created)]
    public async Task<IActionResult> Create([FromBody] TecnologiaRequest request)
    {
        var created = await _service.CreateAsync(request);
        return CreatedAtAction(nameof(GetById), new { id = created.Id },
            ApiResponse<TecnologiaResponse>.Created(created, "Tecnologia cadastrada com sucesso."));
    }

    [HttpPut("{id:int}")]
    [Authorize(Roles = "suporte")]
    [ProducesResponseType(typeof(ApiResponse<TecnologiaResponse>), StatusCodes.Status200OK)]
    public async Task<IActionResult> Update(int id, [FromBody] TecnologiaRequest request)
        => Ok(ApiResponse<TecnologiaResponse>.Ok(
            await _service.UpdateAsync(id, request), "Tecnologia atualizada com sucesso."));

    [HttpDelete("{id:int}")]
    [Authorize(Roles = "suporte")]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status200OK)]
    public async Task<IActionResult> Delete(int id)
    {
        await _service.DeleteAsync(id);
        return Ok(ApiResponse<object>.Ok(null, "Tecnologia excluída com sucesso."));
    }
}
