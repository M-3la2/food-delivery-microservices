using FoodDelivery.Services.Orders.Orders.Models;
using FoodDelivery.Services.Orders.Orders.ValueObjects;
using FluentAssertions;
using Squirrel.Core.IdsGenerator;
using Tests.Shared.XunitCategories;

namespace FoodDelivery.Services.Orders.UnitTests.Orders.Models;

[CategoryTrait(TestCategory.Unit)]
public class OrderStateMachineTests
{
    private readonly CustomerInfo _customer = CustomerInfo.Of("John Doe", 1);
    private readonly OrderId _orderId = OrderId.Of(SnowFlakIdGenerator.NewId());

    private OrderItem CreateOrderItem(long productId, string name, decimal price, int quantity)
    {
        return OrderItem.Of(name, productId, price, quantity);
    }

    [Fact]
    public void Create_ShouldInitializeOrderWithCreatedStatus()
    {
        var item = CreateOrderItem(1, "Pizza", 25.00m, 1);
        var order = Order.Create(_orderId, _customer, [item]);

        order.Status.Should().Be(OrderStatus.Created);
        order.Customer.Should().Be(_customer);
        order.Items.Should().HaveCount(1);
        order.Items.First().ProductId.Should().Be(1);
        order.TotalAmount.Should().Be(25.00m);
    }

    [Fact]
    public void MarkAsPaymentPending_FromCreated_ShouldTransitionToPaymentPending()
    {
        var item = CreateOrderItem(1, "Pizza", 25.00m, 1);
        var order = Order.Create(_orderId, _customer, [item]);

        order.MarkAsPaymentPending();

        order.Status.Should().Be(OrderStatus.PaymentPending);
    }

    [Fact]
    public void MarkAsPaymentPending_FromNonCreated_ShouldThrow()
    {
        var item = CreateOrderItem(1, "Pizza", 25.00m, 1);
        var order = Order.Create(_orderId, _customer, [item]);
        order.MarkAsPaymentPending();

        var action = () => order.MarkAsPaymentPending();

        action.Should().Throw<InvalidOperationException>()
            .WithMessage("Cannot transition from PaymentPending to PaymentPending");
    }

    [Fact]
    public void MarkAsPaid_FromPaymentPending_ShouldTransitionToPaid()
    {
        var item = CreateOrderItem(1, "Pizza", 25.00m, 1);
        var order = Order.Create(_orderId, _customer, [item]);
        order.MarkAsPaymentPending();

        order.MarkAsPaid();

        order.Status.Should().Be(OrderStatus.Paid);
    }

    [Fact]
    public void MarkAsPaid_FromNonPaymentPending_ShouldThrow()
    {
        var item = CreateOrderItem(1, "Pizza", 25.00m, 1);
        var order = Order.Create(_orderId, _customer, [item]);

        var action = () => order.MarkAsPaid();

        action.Should().Throw<InvalidOperationException>()
            .WithMessage("Cannot transition from Created to Paid");
    }

    [Fact]
    public void MarkAsPreparing_FromPaid_ShouldTransitionToPreparing()
    {
        var item = CreateOrderItem(1, "Pizza", 25.00m, 1);
        var order = Order.Create(_orderId, _customer, [item]);
        order.MarkAsPaymentPending();
        order.MarkAsPaid();

        order.MarkAsPreparing();

        order.Status.Should().Be(OrderStatus.Preparing);
    }

    [Fact]
    public void MarkAsPreparing_FromNonPaid_ShouldThrow()
    {
        var item = CreateOrderItem(1, "Pizza", 25.00m, 1);
        var order = Order.Create(_orderId, _customer, [item]);
        order.MarkAsPaymentPending();

        var action = () => order.MarkAsPreparing();

        action.Should().Throw<InvalidOperationException>()
            .WithMessage("Cannot transition from PaymentPending to Preparing");
    }

    [Fact]
    public void MarkAsOutForDelivery_FromPreparing_ShouldTransitionToOutForDelivery()
    {
        var item = CreateOrderItem(1, "Pizza", 25.00m, 1);
        var order = Order.Create(_orderId, _customer, [item]);
        order.MarkAsPaymentPending();
        order.MarkAsPaid();
        order.MarkAsPreparing();

        order.MarkAsOutForDelivery();

        order.Status.Should().Be(OrderStatus.OutForDelivery);
    }

    [Fact]
    public void MarkAsOutForDelivery_FromNonPreparing_ShouldThrow()
    {
        var item = CreateOrderItem(1, "Pizza", 25.00m, 1);
        var order = Order.Create(_orderId, _customer, [item]);
        order.MarkAsPaymentPending();
        order.MarkAsPaid();

        var action = () => order.MarkAsOutForDelivery();

        action.Should().Throw<InvalidOperationException>()
            .WithMessage("Cannot transition from Paid to OutForDelivery");
    }

    [Fact]
    public void MarkAsDelivered_FromOutForDelivery_ShouldTransitionToDelivered()
    {
        var item = CreateOrderItem(1, "Pizza", 25.00m, 1);
        var order = Order.Create(_orderId, _customer, [item]);
        order.MarkAsPaymentPending();
        order.MarkAsPaid();
        order.MarkAsPreparing();
        order.MarkAsOutForDelivery();

        order.MarkAsDelivered();

        order.Status.Should().Be(OrderStatus.Delivered);
    }

    [Fact]
    public void MarkAsDelivered_FromNonOutForDelivery_ShouldThrow()
    {
        var item = CreateOrderItem(1, "Pizza", 25.00m, 1);
        var order = Order.Create(_orderId, _customer, [item]);

        var action = () => order.MarkAsDelivered();

        action.Should().Throw<InvalidOperationException>()
            .WithMessage("Cannot transition from Created to Delivered");
    }

    [Fact]
    public void Cancel_FromCreated_ShouldTransitionToCancelled()
    {
        var item = CreateOrderItem(1, "Pizza", 25.00m, 1);
        var order = Order.Create(_orderId, _customer, [item]);

        order.Cancel();

        order.Status.Should().Be(OrderStatus.Cancelled);
    }

    [Fact]
    public void Cancel_FromDelivered_ShouldThrow()
    {
        var item = CreateOrderItem(1, "Pizza", 25.00m, 1);
        var order = Order.Create(_orderId, _customer, [item]);
        order.MarkAsPaymentPending();
        order.MarkAsPaid();
        order.MarkAsPreparing();
        order.MarkAsOutForDelivery();
        order.MarkAsDelivered();

        var action = () => order.Cancel();

        action.Should().Throw<InvalidOperationException>()
            .WithMessage("Cannot cancel a delivered order");
    }

    [Fact]
    public void Cancel_FromCancelled_ShouldNotThrow()
    {
        var item = CreateOrderItem(1, "Pizza", 25.00m, 1);
        var order = Order.Create(_orderId, _customer, [item]);
        order.Cancel();

        var action = () => order.Cancel();

        action.Should().NotThrow();
        order.Status.Should().Be(OrderStatus.Cancelled);
    }

    [Fact]
    public void Refund_FromCancelled_ShouldTransitionToRefunded()
    {
        var item = CreateOrderItem(1, "Pizza", 25.00m, 1);
        var order = Order.Create(_orderId, _customer, [item]);
        order.Cancel();

        order.Refund();

        order.Status.Should().Be(OrderStatus.Refunded);
    }

    [Fact]
    public void Refund_FromPaid_ShouldTransitionToRefunded()
    {
        var item = CreateOrderItem(1, "Pizza", 25.00m, 1);
        var order = Order.Create(_orderId, _customer, [item]);
        order.MarkAsPaymentPending();
        order.MarkAsPaid();

        order.Refund();

        order.Status.Should().Be(OrderStatus.Refunded);
    }

    [Fact]
    public void Refund_FromNonRefundable_ShouldThrow()
    {
        var item = CreateOrderItem(1, "Pizza", 25.00m, 1);
        var order = Order.Create(_orderId, _customer, [item]);

        var action = () => order.Refund();

        action.Should().Throw<InvalidOperationException>()
            .WithMessage("Cannot refund order in status Created");
    }

    [Fact]
    public void Refund_FromDelivered_ShouldThrow()
    {
        var item = CreateOrderItem(1, "Pizza", 25.00m, 1);
        var order = Order.Create(_orderId, _customer, [item]);
        order.MarkAsPaymentPending();
        order.MarkAsPaid();
        order.MarkAsPreparing();
        order.MarkAsOutForDelivery();
        order.MarkAsDelivered();

        var action = () => order.Refund();

        action.Should().Throw<InvalidOperationException>()
            .WithMessage("Cannot refund order in status Delivered");
    }

    [Fact]
    public void Refund_FromRefunded_ShouldThrow()
    {
        var item = CreateOrderItem(1, "Pizza", 25.00m, 1);
        var order = Order.Create(_orderId, _customer, [item]);
        order.Cancel();
        order.Refund();

        var action = () => order.Refund();

        action.Should().Throw<InvalidOperationException>()
            .WithMessage("Cannot refund order in status Refunded");
    }

    [Fact]
    public void Order_ShouldCalculateTotalAmountCorrectly_WithMultipleItems()
    {
        var items = new[]
        {
            CreateOrderItem(1, "Pizza", 10.00m, 2),    // 20.00
            CreateOrderItem(2, "Burger", 15.00m, 1),   // 15.00
            CreateOrderItem(3, "Salad", 5.00m, 3)     // 15.00
        };

        var order = Order.Create(_orderId, _customer, items);

        order.TotalAmount.Should().Be(50.00m); // 20 + 15 + 15
        order.Items.Should().HaveCount(3);
    }
}