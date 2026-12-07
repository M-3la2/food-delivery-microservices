using FoodDelivery.Services.Orders.Orders.Features.CreatingOrder.v1.Events.Domain;
using FoodDelivery.Services.Shared.Orders.Orders.Events.Integration.v1;
using Squirrel.Abstractions.Events;
using Squirrel.Abstractions.Messages;

namespace FoodDelivery.Services.Orders.Orders;

public class OrdersEventMapper : IIntegrationEventMapper
{
    public IReadOnlyList<IIntegrationEvent?> MapToIntegrationEvents(IReadOnlyList<IDomainEvent> domainEvents)
    {
        return domainEvents.Select(MapToIntegrationEvent).ToList();
    }

    public IIntegrationEvent? MapToIntegrationEvent(IDomainEvent domainEvent)
    {
        return domainEvent switch
        {
            OrderCreated orderCreated => OrderCreatedV1.Of(
                orderCreated.OrderId,
                orderCreated.CustomerId,
                orderCreated.Items.Select(item => new OrderItemV1(
                    item.ProductId,
                    item.Name,
                    item.Price,
                    item.Quantity
                )).ToList(),
                orderCreated.TotalAmount
            ),
            _ => null,
        };
    }
}