using System;
using System.Collections.Generic;
using System.Text;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Veritas.Domain.Entities;

namespace Veritas.Infrastructure.Persistence.Configurations;

public class RuleSetConfiguration : IEntityTypeConfiguration<RuleSet>
{
    public void Configure(EntityTypeBuilder <RuleSet> builder)
    {
        builder.ToTable(nameof(RuleSet));
        builder.HasKey(x => x.Id);
        builder.HasAlternateKey(x => new { x.Id, x.SourceSystemId });

        builder.Property(x => x.Name).HasMaxLength(100).IsRequired();
        builder.Property(x => x.CreatedAt).HasPrecision(3).IsRequired();

        builder.HasIndex(x => new { x.SourceSystemId, x.Name }).IsUnique();

        builder.HasOne(x => x.SourceSystem)
            .WithMany(s => s.RuleSets)
            .HasForeignKey(x => x.SourceSystemId);
    
    }

}
