using System;
using System.Collections.Generic;
using System.Text;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Veritas.Domain.Entities;

namespace Veritas.Infrastructure.Persistence.Configurations;

public  class DimDateConfiguration : IEntityTypeConfiguration<DimDate>
{
    public void Configure(EntityTypeBuilder<DimDate> builder)
    {
        builder.ToTable(nameof(DimDate));
        builder.HasKey(x => x.DateKey);

        builder.Property(x => x.DateKey).ValueGeneratedNever();
        builder.Property(x => x.FullDate).IsRequired();
        builder.Property(x => x.DayName).HasMaxLength(10).IsRequired();
        builder.Property(x => x.Month).IsRequired();
        builder.Property(x => x.Quarter).IsRequired();
        builder.Property(x => x.Year).IsRequired();

        builder.HasIndex(x => x.FullDate).IsUnique();
    }
}
