using System;
using System.Collections.Generic;
using System.Text;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Veritas.Domain.Entities;

namespace Veritas.Infrastructure.Persistence.Configurations;

public class QuarantineFailureConfiguration : IEntityTypeConfiguration<QuarantineFailure>
{
    public void Configure(EntityTypeBuilder<QuarantineFailure> builder)
    {
        builder.ToTable(nameof(QuarantineFailure));
        builder.HasKey(x => x.Id);
        builder.HasAlternateKey(x => new { x.Id, x.QuarantineItemId });

        builder.Property(x => x.FieldName).HasMaxLength(100);
        builder.Property(x => x.Reason).HasMaxLength(500).IsRequired();
        builder.Property(x => x.FailedAt).HasPrecision(3).IsRequired();

        builder.HasIndex(x => new { x.QuarantineItemId, x.RuleSetVersionId });

        builder.HasOne(x => x.QuarantineItem)
            .WithMany(q => q.Failures)
            .HasForeignKey(x => new { x.QuarantineItemId, x.RuleSetVersionId })
            .HasPrincipalKey(q => new { q.Id, q.RuleSetVersionId });

        builder.HasOne(x => x.CleaningRule)
            .WithMany(r => r.QuarantineFailures)
            .HasForeignKey(x => new { x.CleaningRuleId, x.RuleSetVersionId })
            .HasPrincipalKey(r => new { r.Id, r.RuleSetVersionId });

        builder.HasOne(x => x.StageRun)
            .WithMany(s => s.QuarantineFailures)
            .HasForeignKey(x => x.StageRunId);
    }
}
