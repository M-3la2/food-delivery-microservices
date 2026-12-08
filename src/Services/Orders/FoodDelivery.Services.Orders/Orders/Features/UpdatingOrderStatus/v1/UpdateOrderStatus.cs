using FoodDelivery.Services.Orders.Orders.Models;
using FoodDelivery.Services.Orders.Orders.ValueObjects;
using FoodDelivery.Services.Orders.Shared.Data;
using FluentValidation;
using Squirrel.Abstractions.Commands;
using Squirrel.Core.Extensions;
using Squirrel.Validation.Extensions;

namespace FoodDelivery.Services.Orders.Orders.Features.UpdatingOrderStatus.v1;

public record UpdateOrderStatus(long OrderId, OrderStatus NewStatus) : ITxCommand<UpdateOrderStatusResult>
{
    public static UpdateOrderStatus Of(long orderId, OrderStatus newStatus)
    {
        return new UpdateOrderStatusValidator().HandleValidation(new UpdateOrderStatus(orderId, newStatus));
    }
}

public record UpdateOrderStatusResult(long OrderId, OrderStatus OldStatus, OrderStatus NewStatus);

public class UpdateOrderStatusValidator : AbstractValidator<UpdateOrderStatus>
{
    public UpdateOrderStatusValidator()
    {
        RuleFor(x => x.OrderId)
            .GreaterThan(0)
            .WithMessage("OrderId must be greater than 0");

        RuleFor(x => x.NewStatus)
            .IsInEnum()
            .WithMessage("NewStatus must be a valid order status");
    }
}

internal class UpdateOrderStatusHandler(OrdersDbContext ordersDbContext) : ICommandHandler<UpdateOrderStatus, UpdateOrderStatusResult>
{
    public async ValueTask<UpdateOrderStatusResult> Handle(UpdateOrderStatus command, CancellationToken cancellationToken)
    {
        command.NotBeNull();

        var order = await ordersDbContext.Orders.FindAsync([OrderId.Of(command.OrderId)], cancellationToken);
        if (order is null)
        {
            throw new ValidationException($"Order with Id {command.OrderId} not found");
        }

        var oldStatus = order.Status;
        order.UpdateStatus(command.NewStatus);

        await ordersDbContext.SaveChangesAsync(cancellationToken);

        return new UpdateOrderStatusResult(command.OrderId, oldStatus, command.NewStatus);
    }
}