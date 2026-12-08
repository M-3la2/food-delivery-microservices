using FoodDelivery.Services.Orders.Orders.Models;
using FoodDelivery.Services.Orders.Orders.Features.CreatingOrder.v1.Events.Domain;
using FoodDelivery.Services.Shared.Orders.Orders.Commands.v1;
using FoodDelivery.Services.Shared.Orders.Orders.Events.v1;
using Wolverine;

namespace FoodDelivery.Services.Orders.Orders.Sagas;

public class OrderSaga : Saga
{
    public long Id { get; set; }
    public OrderStatus Status { get; set; }
    public long CustomerId { get; set; }
    public decimal TotalAmount { get; set; }

    public (AuthorizePayment, PrepareOrder) Start(OrderCreated message)
    {
        Id = message.OrderId;
        CustomerId = message.CustomerId;
        TotalAmount = message.TotalAmount;
        Status = OrderStatus.PaymentPending;

        return (
            new AuthorizePayment(message.OrderId, message.TotalAmount),
            new PrepareOrder(message.OrderId)
        );
    }

    public DeliverOrder Handle(PaymentAuthorized message)
    {
        Status = OrderStatus.Paid;
        return new DeliverOrder(Id);
    }

    public DeliverOrder Handle(PreparationFinished message)
    {
        Status = OrderStatus.Preparing;
        return new DeliverOrder(Id);
    }

    public (RefundPayment, ReleaseStock) Handle(PaymentFailed message)
    {
        Status = OrderStatus.Cancelled;
        MarkCompleted();
        return (
            new RefundPayment(Id),
            new ReleaseStock(Id, message.Reason)
        );
    }

    public (RefundPayment, ReleaseStock) Handle(PreparationFailed message)
    {
        Status = OrderStatus.Cancelled;
        MarkCompleted();
        return (
            new RefundPayment(Id),
            new ReleaseStock(Id, message.Reason)
        );
    }

    public void Handle(OrderDelivered message)
    {
        Status = OrderStatus.Delivered;
        MarkCompleted();
    }
}
