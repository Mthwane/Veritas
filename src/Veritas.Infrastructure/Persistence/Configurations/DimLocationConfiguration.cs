using System;
using System.Collections.Generic;
using System.Text;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Veritas.Domain.Entities;

namespace Veritas.Infrastructure.Persistence.Configurations;

public class DimLocationConfiguration:IEntityTypeConfiguration<DimLocation>
{
    public void Configure(EntityTypeBuilder<DimLocation> builder)
    {
        builder.ToTable(nameof(DimLocation));
        builder.HasKey(x => x.LocationKey);

        builder.Property(x => x.Province).HasMaxLength(50).IsRequired();
        builder.Property(x => x.City).HasMaxLength(100).IsRequired();
        builder.Property(x => x.Suburb).HasMaxLength(100);
        builder.Property(x => x.PostalCode).HasMaxLength(4).IsUnicode(false).IsFixedLength();

        builder.HasIndex(x => new { x.Province, x.City, x.Suburb, x.PostalCode }).IsUnique();
    }

}
