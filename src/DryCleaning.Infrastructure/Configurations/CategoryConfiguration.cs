using DryCleaning.Domain.Entities;
using DryCleaning.Domain.Data;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace DryCleaning.Infrastructure.Configurations;

/// <summary>Конфигурация таблицы категорий изделий</summary>
public sealed class CategoryConfiguration : IEntityTypeConfiguration<ItemCategory>
{
    /// <inheritdoc />
    public void Configure(EntityTypeBuilder<ItemCategory> builder)
    {
        builder.ToTable("item_categories");

        builder.HasKey(c => c.Id);
        builder.Property(c => c.Id).HasColumnName("id").ValueGeneratedOnAdd();

        builder.Property(c => c.Name)
            .HasColumnName("name")
            .HasMaxLength(100)
            .IsRequired();

        builder.Property(c => c.RecommendedCleaningMethod)
            .HasColumnName("recommended_cleaning_method")
            .HasMaxLength(300)
            .IsRequired();

        builder.Property(c => c.CleaningPrice)
            .HasColumnName("cleaning_price")
            .HasPrecision(10, 2)
            .IsRequired();

        var seeder = new DataSeeder();
        builder.HasData(seeder.Categories);
    }
}