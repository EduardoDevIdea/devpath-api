using DevPath.Api.DTOs;
using DevPath.Api.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace DevPath.Api.Controllers;

[ApiController]
[Route("api/roadmap")]
public class RoadmapController : ControllerBase
{
    private readonly ITecnologiaAreaService _service;

    public RoadmapController(ITecnologiaAreaService service)
    {
        _service = service;
    }

    [HttpGet]
    [AllowAnonymous]
    [ProducesResponseType(typeof(ApiResponse<List<RoadmapAreaResponse>>), StatusCodes.Status200OK)]
    public async Task<IActionResult> Get()
        => Ok(ApiResponse<List<RoadmapAreaResponse>>.Ok(
            await _service.GetRoadmapAsync(), "Roadmap consolidado com sucesso."));
}
