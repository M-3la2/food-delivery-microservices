using FluentAssertions;
using FoodDelivery.Services.Orders.Orders.Features.CreatingOrder.v1;
using FoodDelivery.Services.Orders.Orders.Models;
using FoodDelivery.Services.Orders.Orders.ValueObjects;
using FoodDelivery.Services.Orders.TestShared.Common;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Logging.Abstractions;
using NSubstitute;
using Squirrel.Core.Exception;
using Tests.Shared.XunitCategories;

namespace FoodDelivery.Services.Orders.UnitTests.Orders.Features.CreatingOrder.v1;

[CategoryTrait(TestCategory.Unit)]
public class CreateOrderHandlerTests : OrderServiceUnitTestBase
{
    private readonly ILogger<CreateOrderHandler> _logger = new NullLogger<CreateOrderHandler>();

    [Fact]
    public async Task can_create_order_with_valid_inputs()
    {
        // Arrange
        var command = new CreateOrder(
            CustomerId: 123,
            Products: new List<CreateOrderProductDto>
            {
                new(1, "Pizza", 25.00m, 2),
                new(2, "Burger", 15.00m, 1)
            });

        var handler = new CreateOrderHandler(OrdersDbContext);

        // Act
        var result = await handler.Handle(command, CancellationToken.None);

        // Assert
        result.Should().NotBeNull();
        result.OrderId.Should().BeGreaterThan(0);

        var order = await OrdersDbContext.Orders.FindAsync(OrderId.Of(result.OrderId));
        order.Should().NotBeNull();
        order!.Customer.CustomerId.Should().Be(123);
        order.Items.Should().HaveCount(2);
        order.Items.First().ProductId.Should().Be(1);
        order.Items.First().Name.Should().Be("Pizza");
        order.Items.First().Price.Should().Be(25.00m);
        order.Items.First().Quantity.Should().Be(2);
    }

    [Fact]
    public async Task can_create_order_with_single_product()
    {
        // Arrange
        var command = new CreateOrder(
            CustomerId: 456,
            Products: new List<CreateOrderProductDto>
            {
                new(10, "Salad", 12.50m, 3)
            });

        var handler = new CreateOrderHandler(OrdersDbContext);

        // Act
        var result = await handler.Handle(command, CancellationToken.None);

        // Assert
        result.Should().NotBeNull();
        result.OrderId.Should().BeGreaterThan(0);

        var order = await OrdersDbContext.Orders.FindAsync(OrderId.Of(result.OrderId));
        order.Should().NotBeNull();
        order!.Customer.CustomerId.Should().Be(456);
        order.Items.Should().HaveCount(1);
        order.Items.First().ProductId.Should().Be(10);
        order.Items.First().Name.Should().Be("Salad");
        order.Items.First().Price.Should().Be(12.50m);
        order.Items.First().Quantity.Should().Be(3);
    }

    [Fact]
    public async Task must_throw_argument_exception_with_null_command()
    {
        // Arrange
        var handler = new CreateOrderHandler(OrdersDbContext);

        // Act
        Func<Task> act = async () =>
        {
            await handler.Handle(null!, CancellationToken.None);
        };

        // Assert
        await act.Should().ThrowAsync<ValidationException>();
    }

    [Fact]
    public async Task order_should_have_created_status_after_creation()
    {
        // Arrange
        var command = new CreateOrder(
            CustomerId: 789,
            Products: new List<CreateOrderProductDto>
            {
                new(5, "Pasta", 18.00m, 1)
            });

        var handler = new CreateOrderHandler(OrdersDbContext);

        // Act
        var result = await handler.Handle(command, CancellationToken.None);

        // Assert
        var order = await OrdersDbContext.Orders.FindAsync(OrderId.Of(result.OrderId));
        order.Should().NotBeNull();
        order!.Status.Should().Be(OrderStatus.Created);
    }

    [Fact]
    public async Task order_should_have_correct_total_amount()
    {
        // Arrange
        var command = new CreateOrder(
            CustomerId: 999,
            Products: new List<CreateOrderProductDto>
            {
                new(1, "Item1", 10.00m, 2),  // 20.00
                new(2, "Item2", 5.00m, 3),   // 15.00
                new(3, "Item3", 7.50m, 1)    // 7.50
            });

        var handler = new CreateOrderHandler(OrdersDbContext);

        // Act
        var result = await handler.Handle(command, CancellationToken.None);

        // Assert
        var order = await OrdersDbContext.Orders.FindAsync(OrderId.Of(result.OrderId));
        order.Should().NotBeNull();
        order!.TotalAmount.Should().Be(42.50m); // 20 + 15 + 7.50
    }
}