using System;
using System.Collections.Generic;
using System.IO.Compression;
using System.Text;
using Veritas.Application.Common.Interfaces;
using Veritas.Application.Repository;

namespace Veritas.Application.Dtos.Handlers.SourceSystemSlice;

public sealed record CreateSourceSystemRequest(
    string Name,
    string? Description,
    string ExpectedFormat);
public sealed record UpdateSourceSystemRequest(
    string Name,
    string? Description,
    string ExpectedFormat,
    string RowVersion);
public sealed record SourceSystemResponse(
    int Id,
    string Name,
    string? Description,
    string ExpectedFormat,
    bool IsActive,
    string RowVersion)

{
    public static SourceSystemResponse FromEntity(SourceSystem source) => new SourceSystemResponse(
        source.Id,
        source.Name,
        source.Description,
        source.ExpectedFormat,
        source.IsActive,
        source.RowVersion is null ? string.Empty:Convert.ToBase64String(source.RowVersion));


};
public class SourceSystemService(ISourceSystemRepository repo, IUnitOfWork unitOfWork)
{
    private const int MaxName = 100;
    private const int MaxDescription = 500;
    private const int MaxFormat = 20;
    private const int RowVersionBytes = 8;

    /// <summary>Deactivates or reactivates a source system.</summary>
    public async Task<SourceSystemResponse> ActivateAndDeactivateAsync(int id, bool isActive, CancellationToken ct = default)
    {
        if (id < 0)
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


    /// <summary>
    /// Retrurns Id Of SourceSystem
    /// </summary>
    public async Task<SourceSystemResponse> GetByIdAsync(int id, CancellationToken ct)
    {
        if (id <= 0)
        {
            return null;
        }
        var source = await repo.GetByIdAsync(id, ct);
        return source is null ? null : SourceSystemResponse.FromEntity(source);
    }

    public async Task<SourceSystemResponse> CreateAsync(CreateSourceSystemRequest request, CancellationToken ct = default)
    {
        ArgumentNullException.ThrowIfNull(request, nameof(request));

        var sourcesystem = new SourceSystem
        {
            Name = request.Name,
            Description = request.Description,
            ExpectedFormat = request.ExpectedFormat,
            IsActive = true,
            CreatedAt = DateTime.UtcNow
        };
        repo.Add(sourcesystem);
        await unitOfWork.SaveChangesAsync(ct);
        return SourceSystemResponse.FromEntity(sourcesystem);


    }
    /// <summary>Active source systems only, unless includeInactive is true. Ordered by name.</summary>
    public async Task<IReadOnlyList<SourceSystemResponse>> ListAsync(bool includeInactive, CancellationToken ct = default)
    {
       var items = await repo.ListAsync(includeInactive, ct);
        return items.Select(SourceSystemResponse.FromEntity).ToList();

    }

    /// <summary>Validation shared by the create and update source system handlers.</summary>

    public static (string Name, string? Description, string ExpectedFormat) Clean(string ?name, string? description, string? expectedFormat)
    {
        if (string.IsNullOrEmpty(name))
        {
            throw new ArgumentNullException("Name is required");
        }
        if (name.Trim().Length > MaxName)
        {
            throw new ArgumentException($"Name must be {MaxName} characters long or less");
        }

        var cleanedDescription = string.IsNullOrWhiteSpace(description) ? null : description.Trim();
        if (cleanedDescription is { Length: > MaxDescription })
        {
            throw new ArgumentException($"Description must be {MaxDescription} characters or fewer.");
        }
        if (string.IsNullOrWhiteSpace(expectedFormat))
        {
            throw new ArgumentException("Expected Format is required");
        }
        if (expectedFormat.Trim().Length > MaxFormat)
        {
            throw new ArgumentException($"Expected Format must be {MaxFormat} characters long or less");

        }

        return (name.Trim(), cleanedDescription, expectedFormat.Trim());
    }

    public static byte[] ParseRowReversion(string? rowReversion)
    {
        byte[] bytes;

        if (string.IsNullOrWhiteSpace(rowReversion))
        {
            throw new ArgumentException("RowVersion is required. Send the value you received when you read the record.");
        }
        try
        {
            bytes = Convert.FromBase64String(rowReversion.Trim());
        }
        catch (FormatException)
        {
            throw new ArgumentException("RowVersion is not valid base64. Send it back exactly as you received it.");
        }

        if (bytes.Length  != RowVersionBytes)
        {
            throw new ArgumentException("RowVersion is not a valid row version. Send it back exactly as you received it.");
        }
        return bytes;
    }

    public async Task<SourceSystemResponse> UpdateAsync(int id,UpdateSourceSystemRequest request, CancellationToken ct = default)
    {
        ArgumentNullException.ThrowIfNull(request);
        if (id <= 0)
        {
            throw new ArgumentException("Id must be greater than 0");
        }
        var input = SourceSystemService.Clean(request.Name, request.Description, request.ExpectedFormat);
        var rowVersion = SourceSystemService.ParseRowReversion(request.RowVersion);
        var source =await repo.GetByIdAsync(id,ct)
            ?? throw new NotFoundExeption($"Source system {id} was not found.");
        source.Name = request.Name;
        source.Description = request.Description;
        source.ExpectedFormat = request.ExpectedFormat;
        // very important line: compare against the version the CLIENT saw, not the one just loaded.
        // If the row has changed since, the UPDATE matches no rows and the save becomes a 409.
        repo.SetExpectedRowVersion(source, rowVersion);
        await unitOfWork.SaveChangesAsync(ct);
        return SourceSystemResponse.FromEntity(source);



    }


        
        



    
    
}









