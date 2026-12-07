using MerfitApi.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace MerfitApi.Infrastructure.Configurations;

/// <summary>
/// nutrition."FoodAnalysis" tablosunun admin tarafindaki salt-okunur eslemesi. Tablonun sahibi
/// MerfitCustomerApi'dir (migration 20261207091734_FoodPhotoAnalysis); burada yalnizca rapor icin
/// gereken kolonlar eslenir.
/// </summary>
public class FoodPhotoAnalysisConfiguration : IEntityTypeConfiguration<FoodPhotoAnalysis>
{
    public void Configure(EntityTypeBuilder<FoodPhotoAnalysis> builder)
    {
        builder.ToTable("FoodAnalysis", "nutrition");
        builder.HasKey(x => x.Id);

        builder.Property(x => x.Status).IsRequired().HasMaxLength(20);
        builder.Property(x => x.Provider).IsRequired().HasMaxLength(30);
        builder.Property(x => x.Model).IsRequired().HasMaxLength(80);
        builder.Property(x => x.EstimatedCostUsd).HasPrecision(12, 6);
        builder.Property(x => x.FailureReason).HasMaxLength(100);

        builder.HasIndex(x => new { x.UserId, x.CreatedAt });
        builder.HasIndex(x => x.CreatedAt);
    }
}
