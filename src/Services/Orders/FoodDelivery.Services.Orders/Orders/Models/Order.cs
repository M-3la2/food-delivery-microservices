using FoodDelivery.Services.Orders.Orders.ValueObjects;
using Squirrel.Core.Domain;

namespace FoodDelivery.Services.Orders.Orders.Models;

// https://learn.microsoft.com/en-us/ef/core/modeling/constructors
// https://github.com/dotnet/efcore/issues/29940
public enum OrderStatus
{
    Created,
    PaymentPending,
    Paid,
    Preparing,
    OutForDelivery,
    Delivered,
    Cancelled,
    Refunded
}

public class Order : Aggregate<OrderId>
{
    // EF
    private Order() { }

    public CustomerInfo Customer { get; private set; } = default!;
    public ProductInfo Product { get; private set; } = default!;
    public OrderStatus Status { get; private set; } = OrderStatus.Created;

    public static Order Create(CustomerInfo customerInfo, ProductInfo productInfo)
    {
        return new Order { Customer = customerInfo, Product = productInfo, Status = OrderStatus.Created };
    }

    public void MarkAsPaymentPending()
    {
        if (Status != OrderStatus.Created)
            throw new InvalidOperationException($"Cannot transition from {Status} to PaymentPending");
        Status = OrderStatus.PaymentPending;
    }

    public void MarkAsPaid()
    {
        if (Status != OrderStatus.PaymentPending)
            throw new InvalidOperationException($"Cannot transition from {Status} to Paid");
        Status = OrderStatus.Paid;
    }

    public void MarkAsPreparing()
    {
        if (Status != OrderStatus.Paid)
            throw new InvalidOperationException($"Cannot transition from {Status} to Preparing");
        Status = OrderStatus.Preparing;
    }

    public void MarkAsOutForDelivery()
    {
        if (Status != OrderStatus.Preparing)
            throw new InvalidOperationException($"Cannot transition from {Status} to OutForDelivery");
        Status = OrderStatus.OutForDelivery;
    }

    public void MarkAsDelivered()
    {
        if (Status != OrderStatus.OutForDelivery)
            throw new InvalidOperationException($"Cannot transition from {Status} to Delivered");
        Status = OrderStatus.Delivered;
    }

    public void Cancel()
    {
        if (Status == OrderStatus.Delivered)
            throw new InvalidOperationException("Cannot cancel a delivered order");
        Status = OrderStatus.Cancelled;
    }

    public void Refund()
    {
        if (Status != OrderStatus.Cancelled && Status != OrderStatus.Paid)
            throw new InvalidOperationException($"Cannot refund order in status {Status}");
        Status = OrderStatus.Refunded;
    }
}
