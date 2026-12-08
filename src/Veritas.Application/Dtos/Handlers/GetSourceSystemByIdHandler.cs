using System;
using System.Collections.Generic;
using System.Text;
using Veritas.Application.Repository;

namespace Veritas.Application.Dtos.Handlers;

public sealed class GetSourceSystemByIdHandler (ISourceSystemRepository repository)
{
    public async Task <SourceSystemResponse> HandleAsync (int  id,CancellationToken ct)
    {
        if (id <= 0)
        {
            return null;
        }
        var source = await repository.GetByIdAsync(id , ct) ;
        return source is null ? null : SourceSystemResponse.FromEntity(source);
    }
}
