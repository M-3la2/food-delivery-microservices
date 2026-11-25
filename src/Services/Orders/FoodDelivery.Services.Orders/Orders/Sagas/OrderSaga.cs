using FoodDelivery.Services.Orders.Orders.Models;
using Wolverine;

namespace FoodDelivery.Services.Orders.Orders.Sagas;

public class OrderSaga : Saga
{
    public long Id { get; set; }
    public OrderStatus Status { get; set; }

    public (AuthorizePayment, PrepareOrder) Start(OrderCreated message)
    {
        Id = message.OrderId;
        Status = OrderStatus.PaymentPending;

        // Automatically trigger payment authorization and order preparation workflow
        // Amount should ideally come from the order record in a real scenario
        return (
            new AuthorizePayment(message.OrderId, 100.0m),
            new PrepareOrder(message.OrderId)
        );
    }

    public void Handle(PaymentAuthorized message)
    {
        Status = OrderStatus.Paid;
    }

    public void Handle(PreparationFinished message)
    {
        Status = OrderStatus.Preparing;
    }

    public void Handle(PaymentFailed message)
    {
        Status = OrderStatus.Cancelled;
        // In a real scenario, we might trigger a Refund if payment was partially processed
        MarkCompleted();
    }

    public void Handle(PreparationFailed message)
    {
        Status = OrderStatus.Cancelled;
        // Compensate payment if it was authorized
        MarkCompleted();
    }

    public void Handle(OrderDelivered message)
    {
        Status = OrderStatus.Delivered;
        MarkCompleted();
    }
}
