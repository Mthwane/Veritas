using Microsoft.AspNetCore.Mvc;
using Veritas.Application.Dtos.Handlers.SourceSystemSlice;

namespace Veritas.Api.Controllers;

[ApiController]
[Route("/api/sourcesystems")]

public class SourceSystemsController(SourceSystemService source) : ControllerBase
{

    [HttpGet]
    [ProducesResponseType(typeof(IReadOnlyList<SourceSystemResponse>), StatusCodes.Status200OK)]
    public async Task<ActionResult<IReadOnlyList<SourceSystemResponse>>> List
    ([FromQuery] bool inclludeInactive, CancellationToken ct)
    {
        return Ok(await source.ListAsync(inclludeInactive, ct));
    }

    [HttpGet("{id:int}")]
    [ProducesResponseType(typeof(SourceSystemResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<SourceSystemResponse>> GetById(int id, CancellationToken ct)
    {
        var result = await source.GetByIdAsync(id, ct);
        return result is null ? NotFound() : Ok(result);
    }


    [HttpPost]
    [ProducesResponseType(typeof(SourceSystemResponse), StatusCodes.Status201Created)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status409Conflict)]
    public async Task<ActionResult<SourceSystemResponse>> Create(CreateSourceSystemRequest request, CancellationToken ct = default)
    {
        var result = await source.CreateAsync(request, ct);
        return CreatedAtAction(nameof(GetById), new { result.Id }, result);

    }

    /// <summary>Send back the rowVersion you received. A stale one returns 409.</summary>
    [HttpPut("{id:int}")]
    [ProducesResponseType(typeof(SourceSystemResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status409Conflict)]
    public async Task<ActionResult<SourceSystemResponse>> Update(
        int id, UpdateSourceSystemRequest request, CancellationToken ct)
    {
        
        return Ok(await source.UpdateAsync(id, request, ct));
    }

    [HttpPost("{id:int}/deactivate")]
    [ProducesResponseType(typeof(SourceSystemResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
    public async Task<ActionResult<SourceSystemResponse>> Deactivate (int id , CancellationToken ct)
    {
       return Ok(await source.ActivateAndDeactivateAsync(id, false, ct));

    }

    [HttpPost("{id:int}/activate")]
    [ProducesResponseType(typeof(SourceSystemResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
    public async Task<ActionResult<SourceSystemResponse>> Activate(int id, CancellationToken ct)
    {
        return Ok(await source.ActivateAndDeactivateAsync(id, true, ct));
    }

}

