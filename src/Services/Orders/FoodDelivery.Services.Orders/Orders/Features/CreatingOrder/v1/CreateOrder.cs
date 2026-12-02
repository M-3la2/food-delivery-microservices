using FoodDelivery.Services.Orders.Orders.Models;
using FoodDelivery.Services.Orders.Orders.ValueObjects;
using FoodDelivery.Services.Orders.Shared.Data;
using FluentValidation;
using Squirrel.Abstractions.Commands;
using Squirrel.Core.Extensions;
using Squirrel.Core.IdsGenerator;
using Squirrel.Core.Persistence.EfCore;
using Squirrel.Validation.Extensions;

namespace FoodDelivery.Services.Orders.Orders.Features.CreatingOrder.v1;

public record CreateOrderProductDto(long ProductId, string Name, decimal Price, int Quantity);

public record CreateOrder(long CustomerId, List<CreateOrderProductDto> Products) : ITxCommand<CreateOrderResult>
{
    public long OrderId { get; } = SnowFlakIdGenerator.NewId();

    /// <summary>
    /// Create a new order with inline validation.
    /// </summary>
    /// <param name="customerId"></param>
    /// <param name="products"></param>
    /// <returns></returns>
    public static CreateOrder Of(long customerId, List<CreateOrderProductDto> products)
    {
        return new CreateOrderValidator().HandleValidation(new CreateOrder(customerId, products));
    }
}

public record CreateOrderResult(long OrderId);

public class CreateOrderValidator : AbstractValidator<CreateOrder>
{
    public CreateOrderValidator()
    {
        RuleFor(x => x.CustomerId)
            .GreaterThan(0)
            .WithMessage("CustomerId must be greater than 0");

        RuleFor(x => x.Products)
            .NotEmpty()
            .WithMessage("At least one product is required");

        RuleForEach(x => x.Products).ChildRules(product =>
        {
            product.RuleFor(x => x.ProductId)
                .GreaterThan(0)
                .WithMessage("ProductId must be greater than 0");

            product.RuleFor(x => x.Name)
                .NotEmpty()
                .WithMessage("Product name is required");

            product.RuleFor(x => x.Price)
                .GreaterThan(0)
                .WithMessage("Price must be greater than 0");

            product.RuleFor(x => x.Quantity)
                .GreaterThan(0)
                .WithMessage("Quantity must be greater than 0");
        });
    }
}

internal class CreateOrderHandler(OrdersDbContext ordersDbContext) : ICommandHandler<CreateOrder, CreateOrderResult>
{
    public async ValueTask<CreateOrderResult> Handle(CreateOrder command, CancellationToken cancellationToken)
    {
        command.NotBeNull();

        var customerInfo = CustomerInfo.Of("Customer", command.CustomerId);

        var orderItems = command.Products
            .Select(p => OrderItem.Of(p.Name, p.ProductId, p.Price, p.Quantity))
            .ToList();

        var order = Order.Create(
            OrderId.Of(command.OrderId),
            customerInfo,
            orderItems);

        await ordersDbContext.Orders.AddAsync(order, cancellationToken);
        await ordersDbContext.SaveChangesAsync(cancellationToken);

        return new CreateOrderResult(order.Id.Value);
    }
}