using FoodDelivery.Services.Orders.Orders.Features.CreatingOrder.v1.Events.Domain;
using FoodDelivery.Services.Orders.Orders.ValueObjects;
using Squirrel.Core.Domain;
using Squirrel.Core.Exception;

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

    private readonly List<OrderItem> _items = [];
    public IReadOnlyList<OrderItem> Items => _items.AsReadOnly();

    public CustomerInfo Customer { get; private set; } = default!;
    public decimal TotalAmount { get; private set; }
    public OrderStatus Status { get; private set; } = OrderStatus.Created;

    public static Order Create(OrderId orderId, CustomerInfo customerInfo, IEnumerable<OrderItem> items)
    {
        var orderItems = items
            .Select(i => new OrderItemDto(i.ProductId, i.Name, i.Price, i.Quantity))
            .ToList();
        var totalAmount = orderItems.Sum(i => i.Price * i.Quantity);

        var order = new Order { Id = orderId, Customer = customerInfo, Status = OrderStatus.Created, TotalAmount = totalAmount };
        order._items.AddRange(items);

        order.AddDomainEvents(
            OrderCreated.Of(
                orderId.Value,
                customerInfo.CustomerId,
                customerInfo.Name,
                orderItems,
                totalAmount
            )
        );

        return order;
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

    public void UpdateStatus(OrderStatus newStatus)
    {
        // Validate the status transition is valid
        switch (newStatus)
        {
            case OrderStatus.Created:
                // Created is initial status, can transition from various states
                break;
            case OrderStatus.PaymentPending:
                if (Status != OrderStatus.Created)
                    throw new DomainException($"Cannot transition from {Status} to PaymentPending");
                break;
            case OrderStatus.Paid:
                if (Status != OrderStatus.PaymentPending)
                    throw new DomainException($"Cannot transition from {Status} to Paid");
                break;
            case OrderStatus.Preparing:
                if (Status != OrderStatus.Paid)
                    throw new DomainException($"Cannot transition from {Status} to Preparing");
                break;
            case OrderStatus.OutForDelivery:
                if (Status != OrderStatus.Preparing)
                    throw new DomainException($"Cannot transition from {Status} to OutForDelivery");
                break;
            case OrderStatus.Delivered:
                if (Status != OrderStatus.OutForDelivery)
                    throw new DomainException($"Cannot transition from {Status} to Delivered");
                break;
            case OrderStatus.Cancelled:
                if (Status == OrderStatus.Delivered)
                    throw new DomainException("Cannot cancel a delivered order");
                break;
            case OrderStatus.Refunded:
                if (Status != OrderStatus.Cancelled && Status != OrderStatus.Paid)
                    throw new DomainException($"Cannot refund order in status {Status}");
                break;
        }

        Status = newStatus;
    }
}
