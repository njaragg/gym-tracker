using GymTracker.Business.DTOs;
using GymTracker.Business.Services;
using Microsoft.AspNetCore.Mvc;

namespace GymTracker.Api.Controllers;

[ApiController]
[Route("api/ejercicios")]
public sealed class EjerciciosController : ControllerBase
{
    private readonly IEjercicioService _ejercicioService;

    public EjerciciosController(IEjercicioService ejercicioService)
    {
        _ejercicioService = ejercicioService;
    }

    [HttpGet]
    [EndpointSummary("Listar ejercicios")]
    [ProducesResponseType<IReadOnlyList<EjercicioDto>>(StatusCodes.Status200OK)]
    public async Task<ActionResult<IReadOnlyList<EjercicioDto>>> ObtenerTodos(
        CancellationToken cancellationToken)
    {
        var ejercicios = await _ejercicioService.ObtenerTodosAsync(cancellationToken);
        return Ok(ejercicios);
    }

    [HttpGet("{id}")]
    [EndpointSummary("Obtener un ejercicio por ID")]
    [ProducesResponseType<EjercicioDto>(StatusCodes.Status200OK)]
    [ProducesResponseType<ValidationProblemDetails>(StatusCodes.Status400BadRequest)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<EjercicioDto>> ObtenerPorId(
        [FromRoute] int id, CancellationToken cancellationToken)
    {
        var ejercicio = await _ejercicioService.ObtenerPorIdAsync(id, cancellationToken);
        return ejercicio is null ? NotFound() : Ok(ejercicio);
    }
}
