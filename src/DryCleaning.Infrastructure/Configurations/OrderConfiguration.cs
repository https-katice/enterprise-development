using DryCleaning.Domain.Data;
using DryCleaning.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace DryCleaning.Infrastructure.Configurations;

/// <summary>Конфигурация таблицы заказов на чистку</summary>
public sealed class OrderConfiguration : IEntityTypeConfiguration<Order>
{
    /// <inheritdoc />
    public void Configure(EntityTypeBuilder<Order> builder)
    {
        builder.ToTable("orders");

        builder.HasKey(o => o.Id);
        builder.Property(o => o.Id).HasColumnName("id").ValueGeneratedOnAdd();

        builder.Property(o => o.ReceivedOn)
            .HasColumnName("received_on")
            .IsRequired();

        builder.Property(o => o.ProcessingDays)
            .HasColumnName("processing_days")
            .IsRequired();

        builder.Property(o => o.Status)
            .HasColumnName("status")
            .HasConversion<int>()
            .IsRequired();

        builder.HasOne(o => o.Customer)
            .WithMany()
            .HasForeignKey("customer_id")
            .OnDelete(DeleteBehavior.Restrict)
            .IsRequired();

        builder.HasOne(o => o.Item)
            .WithMany()
            .HasForeignKey("item_id")
            .OnDelete(DeleteBehavior.Restrict)
            .IsRequired();

        var seeder = new DataSeeder();
        builder.HasData(seeder.Orders.Select(o => new
        {
            o.Id,
            o.ReceivedOn,
            o.ProcessingDays,
            o.Status,
            customer_id = o.Customer.Id,
            item_id = o.Item.Id
        }));

    }
}