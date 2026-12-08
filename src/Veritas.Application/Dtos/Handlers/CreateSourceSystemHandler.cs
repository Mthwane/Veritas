using System;
using System.Collections.Generic;
using System.Text;
using Veritas.Application.Common.Interfaces;
using Veritas.Application.Repository;

namespace Veritas.Application.Dtos.Handlers;


public sealed record CreareSourceSystemRequest(
        string Name,
        string? Description,
        string ExpectedFormat);
public sealed record SourceSystemResponse(
    int Id,
    string Name,
    string? Description,
    string ExpectedFormat,
    bool IsActive)
{
    public static SourceSystemResponse FromEntity(SourceSystem source) => new SourceSystemResponse(
        source.Id,
        source.Name,
        source.Description,
        source.ExpectedFormat,
        source.IsActive);

        
};
/// separate records request and andler
public sealed class CreateSourceSystemHandler (ISourceSystemRepository repository,IUnitOfWork unitOfWork)

{
    //Validation logic
    
    public async Task<SourceSystemResponse> HandleAsync(CreareSourceSystemRequest request,CancellationToken ct = default)
    {
        if (string.IsNullOrWhiteSpace(request.Name))
        {
            throw new ArgumentException("SourceSystemName is required and cannot be null");
        }
        if (string.IsNullOrWhiteSpace(request.ExpectedFormat))
        {
            throw new ArgumentException("ExpectedFormmat is required and cannot be null");
        }
        var sourcesystem = new SourceSystem
        {
            Name = request.Name.Trim(),
            Description = request.Description.Trim(),
            ExpectedFormat = request.ExpectedFormat.Trim(),
            IsActive = true,
            CreatedAt = DateTime.UtcNow
        };
         repository.Add(sourcesystem);
        await unitOfWork.SaveChangesAsync(ct);
        return SourceSystemResponse.FromEntity(sourcesystem);

        
    }
    

}
