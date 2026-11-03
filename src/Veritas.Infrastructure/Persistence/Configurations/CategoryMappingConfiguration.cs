using System;
using System.Collections.Generic;
using System.Text;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Veritas.Domain.Entities;

namespace Veritas.Infrastructure.Persistence.Configurations;

public class CategoryMappingConfiguration : IEntityTypeConfiguration<CategoryMapping>
{
    public void Configure(EntityTypeBuilder<CategoryMapping> builder)
    {
        builder.ToTable(nameof(CategoryMapping));
        builder.HasKey(x => x.Id);

        builder.Property(x => x.FieldName).HasMaxLength(100).IsRequired();
        builder.Property(x => x.RawValue).HasMaxLength(200).IsRequired();
        builder.Property(x => x.CanonicalValue).HasMaxLength(200).IsRequired();

        builder.HasIndex(x => new { x.RuleSetVersionId, x.FieldName, x.RawValue }).IsUnique();

        builder.HasOne(x => x.RuleSetVersion)
                    .WithMany(v => v.CategoryMappings)
                    .HasForeignKey(x => x.RuleSetVersionId);
    }
}
