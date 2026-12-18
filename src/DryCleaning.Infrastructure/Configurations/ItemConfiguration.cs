using DryCleaning.Domain.Entities;
using DryCleaning.Domain.Data;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace DryCleaning.Infrastructure.Configurations;

/// <summary>Конфигурация таблицы принятых изделий</summary>
public sealed class ItemConfiguration : IEntityTypeConfiguration<Item>
{
    /// <inheritdoc />
    public void Configure(EntityTypeBuilder<Item> builder)
    {
        builder.ToTable("items");

        builder.HasKey(i => i.Id);
        builder.Property(i => i.Id).HasColumnName("id").ValueGeneratedOnAdd();

        builder.Property(i => i.Name)
            .HasColumnName("name")
            .HasMaxLength(150)
            .IsRequired();

        builder.Property(i => i.Material)
            .HasColumnName("material")
            .HasMaxLength(100)
            .IsRequired();

        builder.HasOne(i => i.Category)
            .WithMany()
            .HasForeignKey("category_id")
            .OnDelete(DeleteBehavior.Restrict)
            .IsRequired();

        var seeder = new DataSeeder();
        builder.HasData(seeder.Items.Select(i => new
        {
            i.Id,
            i.Name,
            i.Material,
            category_id = i.Category.Id
        }));
    }
}