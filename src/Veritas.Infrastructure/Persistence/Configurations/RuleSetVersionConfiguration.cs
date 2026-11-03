using System;
using System.Collections.Generic;
using System.Text;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Veritas.Domain.Entities;

namespace Veritas.Infrastructurbuilder.Persistencbuilder.Configurations;

public class RuleSetVersionConfiguration : IEntityTypeConfiguration<RuleSetVersion>
{
    public void Configure(EntityTypeBuilder<RuleSetVersion> builder)
    {
        builder.ToTable(nameof(RuleSetVersion));
        builder.HasKey(x => x.Id);
        builder.HasAlternateKey(x => new { x.Id, x.SourceSystemId });

        builder.Property(x => x.VersionNumber).IsRequired();
        builder.Property(x => x.Status).HasMaxLength(20).IsRequired();
        builder.Property(x => x.CreatedBy).HasMaxLength(450).IsRequired();
        builder.Property(x => x.ActivatedBy).HasMaxLength(450);
        builder.Property(x => x.CreatedAt).HasPrecision(3).IsRequired();
        builder.Property(x => x.ActivatedAt).HasPrecision(3);
        builder.Property(x => x.RetiredAt).HasPrecision(3);
        builder.Property(x => x.ContentHash).HasMaxLength(32).IsFixedLength();
        builder.HasIndex(x => new { x.RuleSetId, x.VersionNumber }).IsUnique();
        builder.HasIndex(x => x.RuleSetId);

        builder.HasOne(x => x.RuleSet)
            .WithMany(r => r.Versions)
            .HasForeignKey(x => new { x.RuleSetId, x.SourceSystemId })
            .HasPrincipalKey(r => new { r.Id, r.SourceSystemId });

        builder.HasOne(x => x.CreatedByUser)
            .WithMany(u => u.CreatedRuleSetVersions)
            .HasForeignKey(x => x.CreatedBy);

        builder.HasOne(x => x.ActivatedByUser)
            .WithMany(u => u.ActivatedRuleSetVersions)
            .HasForeignKey(x => x.ActivatedBy);
    }


}
