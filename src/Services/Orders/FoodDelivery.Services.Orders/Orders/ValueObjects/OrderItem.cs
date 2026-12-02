using System.Diagnostics.CodeAnalysis;
using Squirrel.Core.Extensions;

namespace FoodDelivery.Services.Orders.Orders.ValueObjects;

// https://learn.microsoft.com/en-us/ef/core/modeling/constructors
// https://ardalis.com/working-with-value-objects/
public record OrderItem
{
    // EF
    private OrderItem() { }

    public long ProductId { get; private set; }
    public string Name { get; private set; } = default!;
    public decimal Price { get; private set; }
    public int Quantity { get; private set; }

    public static OrderItem Of([NotNull] string? name, long productId, decimal price, int quantity)
    {
        return new OrderItem
        {
            Name = name.NotBeEmptyOrNull(),
            ProductId = productId.NotBeNegativeOrZero(),
            Price = price.NotBeNegativeOrZero(),
            Quantity = quantity.NotBeNegativeOrZero(),
        };
    }

    public void Deconstruct(out long productId, out string name, out decimal price, out int quantity) =>
        (productId, name, price, quantity) = (ProductId, Name, Price, Quantity);
}