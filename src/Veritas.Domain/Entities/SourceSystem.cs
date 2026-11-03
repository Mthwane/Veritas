
using Veritas.Domain.Entities;


public class SourceSystem
{
    public int Id { get; set; }
    public string Name { get; set; } = null!;
    public string? Description { get; set; }
    public string ExpectedFormat { get; set; } = null!;
    public bool IsActive { get; set; }
    public DateTime CreatedAt { get; set; }
    public byte[] RowVersion { get; set; } = null!;

    // Navigation Properties
    public ICollection<RuleSet> RuleSets { get; set; } = new List<RuleSet>();
    public ICollection<LoadBatch> LoadBatches { get; set; } = new List<LoadBatch>();
    public ICollection<DimCustomer> Customers { get; set; } = new List<DimCustomer>();
}
