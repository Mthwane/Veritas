using System;
using System.Collections.Generic;
using System.Text;
using Veritas.Application.Common.Interfaces;
using Veritas.Application.Repository;

namespace Veritas.Application.Dtos.Handlers.SourceSystemSlice;

public class SourceSystemService(ISourceSystemRepository repo, IUnitOfWork unitOfWork)
{
    /// <summary>Deactivates or reactivates a source system. Nothing is ever deleted.</summary>
    public async Task <SourceSystemResponse> HandleAsync(int id,bool isActive,CancellationToken ct = default)
    {
        if (id< 0)
        {
            throw new ArgumentException("Id must be greater than 0");
        }
        var source = await repo.GetByIdAsync(id, ct);
        //?? throw new NotFoundExeption($"SourceSystem {id} was not found");

        if (source.IsActive != isActive)
        {
            source.IsActive = isActive;
            await unitOfWork.SaveChangesAsync(ct);
        }
        return SourceSystemResponse.FromEntity(source);
    }
}
