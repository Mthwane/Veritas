using Veritas.Application.Common.Interfaces;
using Veritas.Application.Repository;
using Veritas.Domain.Enums;

namespace Veritas.Application.Dtos.Handlers.LoadBatchSlice;

public class LoadBatchService(ILoadBatchRepository loadBatchRepo, IUnitOfWork unitOfWork, ICurrentUser currentUser, ISourceSystemRepository sourceSystemRepo)
{
    public sealed record CreateLoadBatchRequest(
    int SourceSystemId,
    string FileName,
    string FileChecksumHex,
    int? RowsReceived);
    public sealed record class LoadBatchResponse
(
    long Id,
    int SourceSystemId,
    string UploadedBy,
    string FileName,
    string FileChecksumHex,
    string Status,
    int? RowsReceived,
    DateTime UploadedAt)

    { // removes duplication in hex
        public static LoadBatchResponse FromEntity(LoadBatch batch) => new(
            batch.Id,
            batch.SourceSystemId,
            batch.UploadedBy,
            batch.FileName,
            Convert.ToHexString(batch.FileChecksum),
            batch.Status.ToString(),
            batch.RowsReceived,
            batch.UploadedAt);
    }
    public async Task<LoadBatchResponse?> GetByIdAsync(long id, CancellationToken ct = default)
    {
        if (id <= 0)
        {
            return null;

        }
        var batch = await loadBatchRepo.GetByIdAsync(id, ct);
        return batch is null ? null : LoadBatchResponse.FromEntity(batch);
    }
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
    public async Task<LoadBatchResponse> CreateAsync(
        CreateLoadBatchRequest request,
        CancellationToken ct = default)
    {
        byte[] checksumBytes = _ValidateAndParseChecksum(request);
        var userId = currentUser.UserId ?? throw new UnauthorizedAccessException("No Anuthanticated user");
        var source = await sourceSystemRepo.GetByIdAsync(request.SourceSystemId,ct);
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
         loadBatchRepo.Add(batch);
        await unitOfWork.SaveChangesAsync(ct);
        return LoadBatchResponse.FromEntity(batch);
    }

}
