using FluentValidation;
using Squirrel.Abstractions.Commands;
using Squirrel.Abstractions.Events;
using Squirrel.Core.Events.Internal;
using Squirrel.Core.Extensions;
using Squirrel.Validation.Extensions;

namespace FoodDelivery.Services.Orders.Orders.Features.CreatingOrder.v1.Events.Domain;

// Order item DTO for events
public record OrderItemDto(long ProductId, string Name, decimal Price, int Quantity);

public record OrderCreated(
    long OrderId,
    long CustomerId,
    string CustomerName,
    List<OrderItemDto> Items,
    decimal TotalAmount
) : DomainEvent
{
    public static OrderCreated Of(
        long orderId,
        long customerId,
        string customerName,
        List<OrderItemDto> items,
        decimal totalAmount
    )
    {
        return new OrderCreatedValidator().HandleValidation(
            new OrderCreated(orderId, customerId, customerName, items, totalAmount)
        );
    }
}

public class OrderCreatedValidator : AbstractValidator<OrderCreated>
{
    public OrderCreatedValidator()
    {
        RuleFor(x => x.OrderId).GreaterThan(0);
        RuleFor(x => x.CustomerId).GreaterThan(0);
        RuleFor(x => x.CustomerName).NotEmpty();
        RuleFor(x => x.Items).NotEmpty();
        RuleForEach(x => x.Items).ChildRules(item =>
        {
            item.RuleFor(x => x.ProductId).GreaterThan(0);
            item.RuleFor(x => x.Name).NotEmpty();
            item.RuleFor(x => x.Price).GreaterThan(0);
            item.RuleFor(x => x.Quantity).GreaterThan(0);
        });
        RuleFor(x => x.TotalAmount).GreaterThan(0);
    }
}

public class OrderCreatedHandler(ICommandBus commandBus) : IDomainEventHandler<OrderCreated>
{
    public async ValueTask Handle(OrderCreated notification, CancellationToken cancellationToken)
    {
        notification.NotBeNull();
        
        // Schedule read model updates or other downstream processing here
        // var readCommand = notification.ToCreateOrderRead();
        // await commandBus.ScheduleAsync(readCommand, cancellationToken);
    }
}