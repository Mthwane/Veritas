using System;
using System.Collections.Generic;
using System.Text;

namespace Veritas.Application.Dtos.LoadBatchs;

public sealed record CreateLoadBatchRequest(
    int SourceSystemId,
    string UploadedBy,
    string FileName,
    string FileChecksumHex,
    int? RowsReceived);
