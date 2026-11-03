using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;
using Veritas.Application.Dtos.LoadBatchs;
using Veritas.Application.Repository;

namespace Veritas.Application.Dtos.Handlers;

public sealed class  GetLoadBatchByIdHandler(ILoadBatchRepository loadBatchRepository)
{
    public async Task<LoadBatchResponse?> HandleAsync (long id , CancellationToken ct =default)
    {
        if (id <= 0)
        {
            return null;
            
        }
        var batch = await loadBatchRepository.GetByIdAsync(id, ct);
        return batch is null ? null : LoadBatchResponse.FromEntityBatch(batch);
    }
}
