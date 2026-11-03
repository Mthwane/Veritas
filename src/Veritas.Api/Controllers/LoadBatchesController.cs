using Microsoft.AspNetCore.Mvc;
using Renci.SshNet.Sftp;
using Veritas.Application.Dtos.Handlers;
using Veritas.Application.Dtos.LoadBatchs;

namespace Veritas.Api.Controllers;










[ApiController]
[Route("/api-loadbatches")]
public class LoadBatchesController(CreateLoadBatchHandler createloadhandler , GetLoadBatchByIdHandler getLoadBatchById ) : Controller
{

    [HttpGet("{id:long}")]
    [ProducesResponseType(typeof(LoadBatchResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<LoadBatchResponse>> GetById(long id, CancellationToken ct)
    {
        var response = await getLoadBatchById.HandleAsync(id, ct);
        return response is null ? NotFound() : Ok(response);
    }

    [HttpPost]
    [ProducesResponseType(typeof(LoadBatchResponse),StatusCodes.Status201Created)]
    [ProducesResponseType(typeof(ValidationProblemDetails),StatusCodes.Status400BadRequest)]
    public async Task<ActionResult<LoadBatchResponse>> Create([FromBody]
    CreateLoadBatchRequest request , CancellationToken ct)
    {
        var response = await createloadhandler.HandleAsync(request, ct);

        return CreatedAtAction(nameof(GetById), new { id = response.Id },
        response);
                                      
    }
}
