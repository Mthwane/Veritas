using System;
using System.Collections.Generic;
using System.Text;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Microsoft.Extensions.Configuration;
using Veritas.Domain.Entities;

namespace Veritas.Infrastructure.Persistence.Configurations;

public  class CleaningRuleConfiguration:IEntityTypeConfiguration<CleaningRule>
{
   public void Configure(EntityTypeBuilder<CleaningRule> builder)
    {
        builder.ToTable(nameof(CleaningRule));
        builder.HasKey(x => x.Id);
        builder.HasAlternateKey(x => new { x.Id, x.RuleSetVersionId });
        builder.Property(x => x.TargetField).HasMaxLength(100).IsRequired();
        builder.Property(x => x.RuleType).HasMaxLength(20).IsRequired();
        builder.Property(x => x.Pattern).HasMaxLength(500);
        builder.Property(x => x.Replacement).HasMaxLength(500);
        builder.Property(x => x.Severity).HasMaxLength(20).IsRequired();
        builder.Property(x => x.ExecutionOrder).IsRequired();
        builder.Property(x => x.IsEnabled).IsRequired();

        builder.HasIndex(x => new { x.RuleSetVersionId, x.ExecutionOrder }).IsUnique();
        builder.HasIndex(x => new { x.RuleSetVersionId, x.TargetField, x.RuleType, x.Pattern }).IsUnique();

        builder.HasOne(x => x.RuleSetVersion)
            .WithMany(v => v.CleaningRules)
            .HasForeignKey(x => x.RuleSetVersionId);
    }
}
