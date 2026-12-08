using Microsoft.AspNetCore.Mvc;
using NSubstitute.Exceptions;
using Veritas.Application.Dtos.Handlers;
using Veritas.Application.Dtos.LoadBatchs;

namespace Veritas.Api.Controllers;

[ApiController]
[Route("/api/sourcesystems")]

public class SourceSystemsController(CreateSourceSystemHandler handler,GetSourceSystemByIdHandler getById) : ControllerBase
{
    [HttpGet("{id:int}")]
    [ProducesResponseType(typeof(SourceSystemResponse), StatusCodes.Status201Created)]
    [ProducesResponseType( StatusCodes.Status404NotFound)]
    public async Task<ActionResult<SourceSystemResponse>> GetById (int id,CancellationToken ct)
    {
        var result = await getById.HandleAsync(id, ct);
        return result is null ? NotFound() : Ok(result);
    }


    [HttpPost]
    [ProducesResponseType(typeof(SourceSystemResponse), StatusCodes.Status201Created)]
    [ProducesResponseType(typeof(ValidationProblemDetails), StatusCodes.Status400BadRequest)]
    public async Task<ActionResult<SourceSystemResponse>> Create(CreareSourceSystemRequest request, CancellationToken ct = default)
    {
        var result = await handler.HandleAsync(request, ct);
        return CreatedAtAction(nameof(GetById), new { id = result.Id }, result);
        
    }
}
