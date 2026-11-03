using Veritas.Domain.Entities;


   public class LoadBatch
 {
    public long Id { get; set; }
    public int SourceSystemId { get; set; }
    public string UploadedBy { get; set; } = null!;
    public string FileName { get; set; } = null!;
    public byte[] FileChecksum { get; set; } = null!;
    public string Status { get; set; } = null!;
    public int? RowsReceived { get; set; }
    public DateTime UploadedAt { get; set; }
    public byte[] RowVersion { get; set; } = null!;

    // Navigation Properties
    public SourceSystem SourceSystem { get; set; } = null!;
    public ApplicationUser UploadedByUser { get; set; } = null!;
    public ICollection<ProcessingRun> ProcessingRuns { get; set; } = new List<ProcessingRun>();
    public ICollection<StagingRecord> StagingRecords { get; set; } = new List<StagingRecord>();
  }



