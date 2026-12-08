using FluentAssertions;
using FoodDelivery.Services.Orders.Orders.Features.CreatingOrder.v1;
using FoodDelivery.Services.Orders.Orders.Features.UpdatingOrderStatus.v1;
using FoodDelivery.Services.Orders.Orders.Models;
using FoodDelivery.Services.Orders.Orders.ValueObjects;
using FoodDelivery.Services.Orders.TestShared.Common;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Logging.Abstractions;
using NSubstitute;
using Squirrel.Core.Exception;
using Tests.Shared.XunitCategories;

namespace FoodDelivery.Services.Orders.UnitTests.Orders.Features.UpdatingOrderStatus.v1;

[CategoryTrait(TestCategory.Unit)]
public class UpdateOrderStatusHandlerTests : OrderServiceUnitTestBase
{
    private readonly ILogger<UpdateOrderStatusHandler> _logger = new NullLogger<UpdateOrderStatusHandler>();

    [Fact]
    public async Task should_update_status_from_created_to_payment_pending()
    {
        // Arrange
        var createCommand = new CreateOrder(
            CustomerId: 123,
            Products: new List<CreateOrderProductDto>
            {
                new(1, "Pizza", 25.00m, 2)
            });

        var createHandler = new CreateOrderHandler(OrdersDbContext);
        var createResult = await createHandler.Handle(createCommand, CancellationToken.None);

        var updateCommand = new UpdateOrderStatus(
            OrderId: createResult.OrderId,
            NewStatus: OrderStatus.PaymentPending);

        var handler = new UpdateOrderStatusHandler(OrdersDbContext);

        // Act
        var result = await handler.Handle(updateCommand, CancellationToken.None);

        // Assert
        result.Should().NotBeNull();
        result.OrderId.Should().Be(createResult.OrderId);
        result.OldStatus.Should().Be(OrderStatus.Created);
        result.NewStatus.Should().Be(OrderStatus.PaymentPending);

        var order = await OrdersDbContext.Orders.FindAsync(OrderId.Of(result.OrderId));
        order.Should().NotBeNull();
        order!.Status.Should().Be(OrderStatus.PaymentPending);
    }

    [Fact]
    public async Task should_update_status_from_payment_pending_to_paid()
    {
        // Arrange
        var createCommand = new CreateOrder(
            CustomerId: 123,
            Products: new List<CreateOrderProductDto>
            {
                new(1, "Pizza", 25.00m, 2)
            });

        var createHandler = new CreateOrderHandler(OrdersDbContext);
        var createResult = await createHandler.Handle(createCommand, CancellationToken.None);

        // First update to PaymentPending
        var handler = new UpdateOrderStatusHandler(OrdersDbContext);
        await handler.Handle(
            new UpdateOrderStatus(createResult.OrderId, OrderStatus.PaymentPending),
            CancellationToken.None);

        // Act - update to Paid
        var result = await handler.Handle(
            new UpdateOrderStatus(createResult.OrderId, OrderStatus.Paid),
            CancellationToken.None);

        // Assert
        result.OldStatus.Should().Be(OrderStatus.PaymentPending);
        result.NewStatus.Should().Be(OrderStatus.Paid);

        var order = await OrdersDbContext.Orders.FindAsync(OrderId.Of(result.OrderId));
        order!.Status.Should().Be(OrderStatus.Paid);
    }

    [Fact]
    public async Task should_update_status_from_paid_to_preparing()
    {
        // Arrange
        var createCommand = new CreateOrder(
            CustomerId: 123,
            Products: new List<CreateOrderProductDto>
            {
                new(1, "Pizza", 25.00m, 2)
            });

        var createHandler = new CreateOrderHandler(OrdersDbContext);
        var createResult = await createHandler.Handle(createCommand, CancellationToken.None);

        var handler = new UpdateOrderStatusHandler(OrdersDbContext);

        // First update to PaymentPending, then to Paid
        await handler.Handle(
            new UpdateOrderStatus(createResult.OrderId, OrderStatus.PaymentPending),
            CancellationToken.None);

        await handler.Handle(
            new UpdateOrderStatus(createResult.OrderId, OrderStatus.Paid),
            CancellationToken.None);

        // Act - update to Preparing
        var result = await handler.Handle(
            new UpdateOrderStatus(createResult.OrderId, OrderStatus.Preparing),
            CancellationToken.None);

        // Assert
        result.OldStatus.Should().Be(OrderStatus.Paid);
        result.NewStatus.Should().Be(OrderStatus.Preparing);

        var order = await OrdersDbContext.Orders.FindAsync(OrderId.Of(result.OrderId));
        order!.Status.Should().Be(OrderStatus.Preparing);
    }

    [Fact]
    public async Task should_update_status_from_preparing_to_out_for_delivery()
    {
        // Arrange
        var createCommand = new CreateOrder(
            CustomerId: 123,
            Products: new List<CreateOrderProductDto>
            {
                new(1, "Pizza", 25.00m, 2)
            });

        var createHandler = new CreateOrderHandler(OrdersDbContext);
        var createResult = await createHandler.Handle(createCommand, CancellationToken.None);

        var handler = new UpdateOrderStatusHandler(OrdersDbContext);
        
        // Setup full flow to Preparing
        await handler.Handle(new UpdateOrderStatus(createResult.OrderId, OrderStatus.PaymentPending), CancellationToken.None);
        await handler.Handle(new UpdateOrderStatus(createResult.OrderId, OrderStatus.Paid), CancellationToken.None);
        await handler.Handle(new UpdateOrderStatus(createResult.OrderId, OrderStatus.Preparing), CancellationToken.None);

        // Act - update to OutForDelivery
        var result = await handler.Handle(
            new UpdateOrderStatus(createResult.OrderId, OrderStatus.OutForDelivery),
            CancellationToken.None);

        // Assert
        result.OldStatus.Should().Be(OrderStatus.Preparing);
        result.NewStatus.Should().Be(OrderStatus.OutForDelivery);

        var order = await OrdersDbContext.Orders.FindAsync(OrderId.Of(result.OrderId));
        order!.Status.Should().Be(OrderStatus.OutForDelivery);
    }

    [Fact]
    public async Task should_update_status_from_out_for_delivery_to_delivered()
    {
        // Arrange
        var createCommand = new CreateOrder(
            CustomerId: 123,
            Products: new List<CreateOrderProductDto>
            {
                new(1, "Pizza", 25.00m, 2)
            });

        var createHandler = new CreateOrderHandler(OrdersDbContext);
        var createResult = await createHandler.Handle(createCommand, CancellationToken.None);

        var handler = new UpdateOrderStatusHandler(OrdersDbContext);
        
        // Setup full flow to OutForDelivery
        await handler.Handle(new UpdateOrderStatus(createResult.OrderId, OrderStatus.PaymentPending), CancellationToken.None);
        await handler.Handle(new UpdateOrderStatus(createResult.OrderId, OrderStatus.Paid), CancellationToken.None);
        await handler.Handle(new UpdateOrderStatus(createResult.OrderId, OrderStatus.Preparing), CancellationToken.None);
        await handler.Handle(new UpdateOrderStatus(createResult.OrderId, OrderStatus.OutForDelivery), CancellationToken.None);

        // Act - update to Delivered
        var result = await handler.Handle(
            new UpdateOrderStatus(createResult.OrderId, OrderStatus.Delivered),
            CancellationToken.None);

        // Assert
        result.OldStatus.Should().Be(OrderStatus.OutForDelivery);
        result.NewStatus.Should().Be(OrderStatus.Delivered);

        var order = await OrdersDbContext.Orders.FindAsync(OrderId.Of(result.OrderId));
        order!.Status.Should().Be(OrderStatus.Delivered);
    }

    [Fact]
    public async Task should_cancel_order_from_created_status()
    {
        // Arrange
        var createCommand = new CreateOrder(
            CustomerId: 123,
            Products: new List<CreateOrderProductDto>
            {
                new(1, "Pizza", 25.00m, 2)
            });

        var createHandler = new CreateOrderHandler(OrdersDbContext);
        var createResult = await createHandler.Handle(createCommand, CancellationToken.None);

        var handler = new UpdateOrderStatusHandler(OrdersDbContext);

        // Act
        var result = await handler.Handle(
            new UpdateOrderStatus(createResult.OrderId, OrderStatus.Cancelled),
            CancellationToken.None);

        // Assert
        result.OldStatus.Should().Be(OrderStatus.Created);
        result.NewStatus.Should().Be(OrderStatus.Cancelled);

        var order = await OrdersDbContext.Orders.FindAsync(OrderId.Of(result.OrderId));
        order!.Status.Should().Be(OrderStatus.Cancelled);
    }

    [Fact]
    public async Task should_cancel_order_from_paid_status()
    {
        // Arrange
        var createCommand = new CreateOrder(
            CustomerId: 123,
            Products: new List<CreateOrderProductDto>
            {
                new(1, "Pizza", 25.00m, 2)
            });

        var createHandler = new CreateOrderHandler(OrdersDbContext);
        var createResult = await createHandler.Handle(createCommand, CancellationToken.None);

        var handler = new UpdateOrderStatusHandler(OrdersDbContext);
        
        // Setup flow to Paid
        await handler.Handle(new UpdateOrderStatus(createResult.OrderId, OrderStatus.PaymentPending), CancellationToken.None);
        await handler.Handle(new UpdateOrderStatus(createResult.OrderId, OrderStatus.Paid), CancellationToken.None);

        // Act - cancel order
        var result = await handler.Handle(
            new UpdateOrderStatus(createResult.OrderId, OrderStatus.Cancelled),
            CancellationToken.None);

        // Assert
        result.OldStatus.Should().Be(OrderStatus.Paid);
        result.NewStatus.Should().Be(OrderStatus.Cancelled);

        var order = await OrdersDbContext.Orders.FindAsync(OrderId.Of(result.OrderId));
        order!.Status.Should().Be(OrderStatus.Cancelled);
    }

    [Fact]
    public async Task should_refund_cancelled_order()
    {
        // Arrange
        var createCommand = new CreateOrder(
            CustomerId: 123,
            Products: new List<CreateOrderProductDto>
            {
                new(1, "Pizza", 25.00m, 2)
            });

        var createHandler = new CreateOrderHandler(OrdersDbContext);
        var createResult = await createHandler.Handle(createCommand, CancellationToken.None);

        var handler = new UpdateOrderStatusHandler(OrdersDbContext);
        
        // Setup flow to Cancelled
        await handler.Handle(new UpdateOrderStatus(createResult.OrderId, OrderStatus.Cancelled), CancellationToken.None);

        // Act - refund order
        var result = await handler.Handle(
            new UpdateOrderStatus(createResult.OrderId, OrderStatus.Refunded),
            CancellationToken.None);

        // Assert
        result.OldStatus.Should().Be(OrderStatus.Cancelled);
        result.NewStatus.Should().Be(OrderStatus.Refunded);

        var order = await OrdersDbContext.Orders.FindAsync(OrderId.Of(result.OrderId));
        order!.Status.Should().Be(OrderStatus.Refunded);
    }

    [Fact]
    public async Task should_throw_validation_exception_when_order_not_found()
    {
        // Arrange
        var command = new UpdateOrderStatus(
            OrderId: 99999,
            NewStatus: OrderStatus.Paid);

        var handler = new UpdateOrderStatusHandler(OrdersDbContext);

        // Act
        Func<Task> act = async () => await handler.Handle(command, CancellationToken.None);

        // Assert
        await act.Should().ThrowAsync<FluentValidation.ValidationException>()
            .WithMessage("Order with Id 99999 not found");
    }

    [Fact]
    public async Task should_throw_domain_exception_for_invalid_status_transition()
    {
        // Arrange
        var createCommand = new CreateOrder(
            CustomerId: 123,
            Products: new List<CreateOrderProductDto>
            {
                new(1, "Pizza", 25.00m, 2)
            });

        var createHandler = new CreateOrderHandler(OrdersDbContext);
        var createResult = await createHandler.Handle(createCommand, CancellationToken.None);

        var handler = new UpdateOrderStatusHandler(OrdersDbContext);
        
        // Setup order to be in Created status
        // Act - try to update directly to Preparing (invalid transition)
        Func<Task> act = async () => await handler.Handle(
            new UpdateOrderStatus(createResult.OrderId, OrderStatus.Preparing),
            CancellationToken.None);

        // Assert
        await act.Should().ThrowAsync<DomainException>()
            .WithMessage("Cannot transition from Created to Preparing");
    }

    [Fact]
    public async Task should_throw_domain_exception_when_cancelling_delivered_order()
    {
        // Arrange
        var createCommand = new CreateOrder(
            CustomerId: 123,
            Products: new List<CreateOrderProductDto>
            {
                new(1, "Pizza", 25.00m, 2)
            });

        var createHandler = new CreateOrderHandler(OrdersDbContext);
        var createResult = await createHandler.Handle(createCommand, CancellationToken.None);

        var handler = new UpdateOrderStatusHandler(OrdersDbContext);
        
        // Setup order to be in Delivered status
        await handler.Handle(new UpdateOrderStatus(createResult.OrderId, OrderStatus.PaymentPending), CancellationToken.None);
        await handler.Handle(new UpdateOrderStatus(createResult.OrderId, OrderStatus.Paid), CancellationToken.None);
        await handler.Handle(new UpdateOrderStatus(createResult.OrderId, OrderStatus.Preparing), CancellationToken.None);
        await handler.Handle(new UpdateOrderStatus(createResult.OrderId, OrderStatus.OutForDelivery), CancellationToken.None);
        await handler.Handle(new UpdateOrderStatus(createResult.OrderId, OrderStatus.Delivered), CancellationToken.None);

        // Act - try to cancel delivered order
        Func<Task> act = async () => await handler.Handle(
            new UpdateOrderStatus(createResult.OrderId, OrderStatus.Cancelled),
            CancellationToken.None);

        // Assert
        await act.Should().ThrowAsync<DomainException>()
            .WithMessage("Cannot cancel a delivered order");
    }

    [Fact]
    public async Task should_throw_domain_exception_when_refunding_created_order()
    {
        // Arrange
        var createCommand = new CreateOrder(
            CustomerId: 123,
            Products: new List<CreateOrderProductDto>
            {
                new(1, "Pizza", 25.00m, 2)
            });

        var createHandler = new CreateOrderHandler(OrdersDbContext);
        var createResult = await createHandler.Handle(createCommand, CancellationToken.None);

        var handler = new UpdateOrderStatusHandler(OrdersDbContext);

        // Act - try to refund a Created order
        Func<Task> act = async () => await handler.Handle(
            new UpdateOrderStatus(createResult.OrderId, OrderStatus.Refunded),
            CancellationToken.None);

        // Assert
        await act.Should().ThrowAsync<DomainException>()
            .WithMessage("Cannot refund order in status Created");
    }

    [Fact]
    public async Task should_throw_exception_when_null_command()
    {
        // Arrange
        var handler = new UpdateOrderStatusHandler(OrdersDbContext);

        // Act
        Func<Task> act = async () => await handler.Handle(null!, CancellationToken.None);

        // Assert
        await act.Should().ThrowAsync<ValidationException>();
    }

    [Fact]
    public async Task should_refund_paid_order()
    {
        // Arrange
        var createCommand = new CreateOrder(
            CustomerId: 123,
            Products: new List<CreateOrderProductDto>
            {
                new(1, "Pizza", 25.00m, 2)
            });

        var createHandler = new CreateOrderHandler(OrdersDbContext);
        var createResult = await createHandler.Handle(createCommand, CancellationToken.None);

        var handler = new UpdateOrderStatusHandler(OrdersDbContext);
        
        // Setup flow to Paid
        await handler.Handle(new UpdateOrderStatus(createResult.OrderId, OrderStatus.PaymentPending), CancellationToken.None);
        await handler.Handle(new UpdateOrderStatus(createResult.OrderId, OrderStatus.Paid), CancellationToken.None);

        // Act - refund paid order
        var result = await handler.Handle(
            new UpdateOrderStatus(createResult.OrderId, OrderStatus.Refunded),
            CancellationToken.None);

        // Assert
        result.OldStatus.Should().Be(OrderStatus.Paid);
        result.NewStatus.Should().Be(OrderStatus.Refunded);

        var order = await OrdersDbContext.Orders.FindAsync(OrderId.Of(result.OrderId));
        order!.Status.Should().Be(OrderStatus.Refunded);
    }
}