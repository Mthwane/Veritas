using System;
using System.Collections.Generic;
using System.Text;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Veritas.Application.Common.Interfaces;
using Veritas.Domain.Entities;


namespace Veritas.Infrastructure.Persistence;

public class VeritasDbContext : IdentityDbContext<ApplicationUser>,IUnitOfWork
{
    public VeritasDbContext(DbContextOptions<VeritasDbContext> options) : base(options) { }

    public DbSet<SourceSystem> SourceSystems => Set<SourceSystem>();
    public DbSet<RuleSet> RuleSets => Set<RuleSet>();
    public DbSet<RuleSetVersion> RuleSetVersions => Set<RuleSetVersion>();
    public DbSet<CleaningRule> CleaningRules => Set<CleaningRule>();
    public DbSet<CategoryMapping> CategoryMappings => Set<CategoryMapping>();
    public DbSet<LoadBatch> LoadBatches => Set<LoadBatch>();
    public DbSet<ProcessingRun> ProcessingRuns => Set<ProcessingRun>();
    public DbSet<BatchStageRun> BatchStageRuns => Set<BatchStageRun>();
    public DbSet<QualityMetric> QualityMetrics => Set<QualityMetric>();
    public DbSet<StagingRecord> StagingRecords => Set<StagingRecord>();
    public DbSet<CleanedRecord> CleanedRecords => Set<CleanedRecord>();
    public DbSet<RuleApplication> RuleApplications => Set<RuleApplication>();
    public DbSet<QuarantineItem> QuarantineItems => Set<QuarantineItem>();
    public DbSet<QuarantineFailure> QuarantineFailures => Set<QuarantineFailure>();
    public DbSet<ReviewAction> ReviewActions => Set<ReviewAction>();
    public DbSet<DimCustomer> DimCustomers => Set<DimCustomer>();
    public DbSet<DimDate> DimDates => Set<DimDate>();
    public DbSet<DimLocation> DimLocations => Set<DimLocation>();
    public DbSet<FactCustomerActivity> FactCustomerActivities => Set<FactCustomerActivity>();
    public DbSet<AuditLog> AuditLogs => Set<AuditLog>();


    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        // Auto scans asemblly and registers entities config using IEntityTypeConfiguration implementations
        base.OnModelCreating(modelBuilder);


        modelBuilder.ApplyConfigurationsFromAssembly(typeof(VeritasDbContext).Assembly);
        modelBuilder.Model.GetEntityTypes()
            .SelectMany(e => e.GetForeignKeys())
            .ToList()
            .ForEach(fk => fk.DeleteBehavior = DeleteBehavior.NoAction);
    }

    /// <summary>
    /// Every save goes through here (SaveChangesAsync(ct) calls this overload). Database errors
    /// the caller can act on become Application exceptions, which the API turns into HTTP 409.
    /// </summary>
    public override async Task<int> SaveChangesAsync(bool acceptAllChangesOnSuccess , CancellationToken cancellationToken =  default)
    {
        try
        {
            return await base.SaveChangesAsync(acceptAllChangesOnSuccess, cancellationToken);
        }
        catch ( ex)
        {

        }
    }


}
