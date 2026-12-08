using System;
using System.Collections.Generic;
using System.Text;

namespace Veritas.Application.Dtos.LoadBatchs;

public sealed record CreateLoadBatchRequest(
    int SourceSystemId, 
    string FileName,
    string FileChecksumHex,
    int? RowsReceived);
// uploadby removed for security reasons 
