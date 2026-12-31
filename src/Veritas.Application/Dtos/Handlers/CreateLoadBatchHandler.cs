using System;
using System.Collections.Generic;
using System.Text;
using Veritas.Application.Common.Interfaces;
using Veritas.Application.Dtos.LoadBatchs;
using Veritas.Application.Repository;
using Veritas.Domain.Entities;
using Veritas.Domain.Enums;


namespace Veritas.Application.Dtos.Handlers;

public sealed class CreateLoadBatchHandler(ILoadBatchRepository loadBatchRepository, IUnitOfWork unitOfWork,ICurrentUser currentUser)
{
    
    //Validation Logic
    private static byte[] _ValidateAndParseChecksum(CreateLoadBatchRequest request)
    {


       
        if (request is null)
        {
            throw new ArgumentNullException(nameof(request));
        }
        if (request.SourceSystemId <= 0)
        {
            throw new ArgumentException("SourceSystemId must is required and must be grater than 0.", nameof(request));
        }
        

        
        if (string.IsNullOrWhiteSpace(request.FileName) || request.FileName.Trim().Length > 260)
        {
            throw new ArgumentException("FileName is required and must be less than 260 characters ", nameof(request));
        }
        if (request.RowsReceived is < 0)
        {
            throw new ArgumentException("RowsReceived cannot be negative.", nameof(request));
        }

        var trimmedHex = request.FileChecksumHex?.Trim();
        if (string.IsNullOrEmpty(trimmedHex) || trimmedHex.Length != 64)
        {
            throw new ArgumentException("FileChecksumHex must be a 64-character SHA-256 hex string.", nameof(request));
        }

        try
        {
            return Convert.FromHexString(trimmedHex);
        }
        catch (FormatException)
        {
            throw new ArgumentException("FileChecksumHex contains non-hexadecimal characters", nameof(request));
        }

    }


    public async Task<LoadBatchResponse> HandleAsync(
        CreateLoadBatchRequest request,
        CancellationToken ct = default)
    {
         byte[] checksumBytes = _ValidateAndParseChecksum(request);
         var userId = currentUser.UserId ?? throw new UnauthorizedAccessException("No Anuthanticated user");

        var batch = new LoadBatch
        {
            
            SourceSystemId = request.SourceSystemId,
            UploadedBy = userId.Trim(),
            FileName = request.FileName.Trim(),
            FileChecksum = checksumBytes,
            Status = nameof(BatchStatus.Pending),
            RowsReceived = request.RowsReceived,
            UploadedAt = DateTime.UtcNow
        };
        loadBatchRepository.Add(batch);
        await unitOfWork.SaveChangesAsync(ct);
        return LoadBatchResponse.FromEntity(batch);
    }
}

