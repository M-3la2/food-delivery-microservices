using FoodDelivery.Services.Orders.Orders.Models;
using FoodDelivery.Services.Orders.Orders.ValueObjects;
using FoodDelivery.Services.Orders.Shared.Data;
using Humanizer;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FoodDelivery.Services.Orders.Orders.Data.EntityConfigurations;

public class OrderEntityTypeConfiguration : IEntityTypeConfiguration<Order>
{
    public void Configure(EntityTypeBuilder<Order> builder)
    {
        builder.ToTable(nameof(Order).Pluralize().Underscore(), OrdersDbContext.DefaultSchema);

        // ids will use strongly typed-id value converter selector globally
        builder.Property(x => x.Id).ValueGeneratedNever();
        builder.HasKey(x => x.Id);
        builder.HasIndex(x => x.Id).IsUnique();

        builder.OwnsOne(x => x.Customer);

        builder.OwnsMany(x => x.Items, itemBuilder =>
        {
            itemBuilder.ToTable("order_items", OrdersDbContext.DefaultSchema);
            itemBuilder.WithOwner().HasForeignKey("OrderId");
            itemBuilder.Property<long>("Id").ValueGeneratedOnAdd();
            itemBuilder.HasKey("Id");

            itemBuilder.Property(x => x.ProductId)
                .HasColumnName("product_id")
                .HasColumnType("bigint")
                .IsRequired();

            itemBuilder.Property(x => x.Name)
                .HasColumnName("name")
                .HasColumnType("text")
                .IsRequired();

            itemBuilder.Property(x => x.Price)
                .HasColumnName("price")
                .HasColumnType("numeric")
                .IsRequired();

            itemBuilder.Property(x => x.Quantity)
                .HasColumnName("quantity")
                .HasColumnType("integer")
                .IsRequired();
        });

        // Map OrderStatus enum to integer column for saga persistence
        builder.Property(x => x.Status)
            .HasConversion<int>()
            .HasColumnName("status")
            .HasColumnType("integer");
    }
}
