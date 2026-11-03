using System;
using System.Collections.Generic;
using System.Text;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Veritas.Domain.Entities;

namespace Veritas.Infrastructure.Persistence.Configurations;

public class RuleApplicationConfiguration : IEntityTypeConfiguration<RuleApplication>
{
    public void Configure(EntityTypeBuilder<RuleApplication> builder)
    {
        builder.ToTable(nameof(RuleApplication));
        builder.HasKey(x => x.Id);

        builder.Property(x => x.FieldName).HasMaxLength(100).IsRequired();
        builder.Property(x => x.OldValue).HasMaxLength(1000);
        builder.Property(x => x.NewValue).HasMaxLength(1000);
        builder.Property(x => x.AppliedAt).HasPrecision(3).IsRequired();

        builder.HasIndex(x => new { x.CleanedRecordId, x.RuleSetVersionId });
        builder.HasIndex(x => new { x.CleaningRuleId, x.RuleSetVersionId });

        builder.HasOne(x => x.CleanedRecord)
            .WithMany(c => c.RuleApplications)
            .HasForeignKey(x => new { x.CleanedRecordId, x.RuleSetVersionId })
            .HasPrincipalKey(c => new { c.Id, c.RuleSetVersionId });

        builder.HasOne(x => x.CleaningRule)
            .WithMany(r => r.RuleApplications)
            .HasForeignKey(x => new { x.CleaningRuleId, x.RuleSetVersionId })
            .HasPrincipalKey(r => new { r.Id, r.RuleSetVersionId });
    }
}
