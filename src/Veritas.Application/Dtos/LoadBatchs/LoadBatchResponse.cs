using System;
using System.Collections.Generic;
using System.Text;

namespace Veritas.Application.Dtos.LoadBatchs;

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
    public static LoadBatchResponse FromEntityBatch(LoadBatch batch) => new(
        batch.Id,
        batch.SourceSystemId,
        batch.UploadedBy,
        batch.FileName,
        Convert.ToHexString(batch.FileChecksum),
        batch.Status.ToString(),
        batch.RowsReceived,
        batch.UploadedAt);
}

