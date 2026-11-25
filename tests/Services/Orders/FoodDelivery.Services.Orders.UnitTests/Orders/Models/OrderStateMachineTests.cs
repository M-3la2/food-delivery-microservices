using FoodDelivery.Services.Orders.Orders.Models;
using FoodDelivery.Services.Orders.Orders.ValueObjects;

namespace FoodDelivery.Services.Orders.UnitTests.Orders.Models;

public class OrderStateMachineTests
{
    private readonly CustomerInfo _customer = CustomerInfo.Of("John Doe", 1);
    private readonly ProductInfo _product = ProductInfo.Of("Pizza", 1, 25.00m);

    [Fact]
    public void Create_ShouldInitializeOrderWithCreatedStatus()
    {
        var order = Order.Create(_customer, _product);

        order.Status.Should().Be(OrderStatus.Created);
        order.Customer.Should().Be(_customer);
        order.Product.Should().Be(_product);
    }

    [Fact]
    public void MarkAsPaymentPending_FromCreated_ShouldTransitionToPaymentPending()
    {
        var order = Order.Create(_customer, _product);

        order.MarkAsPaymentPending();

        order.Status.Should().Be(OrderStatus.PaymentPending);
    }

    [Fact]
    public void MarkAsPaymentPending_FromNonCreated_ShouldThrow()
    {
        var order = Order.Create(_customer, _product);
        order.MarkAsPaymentPending();

        var action = () => order.MarkAsPaymentPending();

        action.Should().Throw<InvalidOperationException>()
            .WithMessage("Cannot transition from PaymentPending to PaymentPending");
    }

    [Fact]
    public void MarkAsPaid_FromPaymentPending_ShouldTransitionToPaid()
    {
        var order = Order.Create(_customer, _product);
        order.MarkAsPaymentPending();

        order.MarkAsPaid();

        order.Status.Should().Be(OrderStatus.Paid);
    }

    [Fact]
    public void MarkAsPaid_FromNonPaymentPending_ShouldThrow()
    {
        var order = Order.Create(_customer, _product);

        var action = () => order.MarkAsPaid();

        action.Should().Throw<InvalidOperationException>()
            .WithMessage("Cannot transition from Created to Paid");
    }

    [Fact]
    public void MarkAsPreparing_FromPaid_ShouldTransitionToPreparing()
    {
        var order = Order.Create(_customer, _product);
        order.MarkAsPaymentPending();
        order.MarkAsPaid();

        order.MarkAsPreparing();

        order.Status.Should().Be(OrderStatus.Preparing);
    }

    [Fact]
    public void MarkAsPreparing_FromNonPaid_ShouldThrow()
    {
        var order = Order.Create(_customer, _product);
        order.MarkAsPaymentPending();

        var action = () => order.MarkAsPreparing();

        action.Should().Throw<InvalidOperationException>()
            .WithMessage("Cannot transition from PaymentPending to Preparing");
    }

    [Fact]
    public void MarkAsOutForDelivery_FromPreparing_ShouldTransitionToOutForDelivery()
    {
        var order = Order.Create(_customer, _product);
        order.MarkAsPaymentPending();
        order.MarkAsPaid();
        order.MarkAsPreparing();

        order.MarkAsOutForDelivery();

        order.Status.Should().Be(OrderStatus.OutForDelivery);
    }

    [Fact]
    public void MarkAsOutForDelivery_FromNonPreparing_ShouldThrow()
    {
        var order = Order.Create(_customer, _product);
        order.MarkAsPaymentPending();
        order.MarkAsPaid();

        var action = () => order.MarkAsOutForDelivery();

        action.Should().Throw<InvalidOperationException>()
            .WithMessage("Cannot transition from Paid to OutForDelivery");
    }

    [Fact]
    public void MarkAsDelivered_FromOutForDelivery_ShouldTransitionToDelivered()
    {
        var order = Order.Create(_customer, _product);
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
        var order = Order.Create(_customer, _product);
        order.MarkAsPaymentPending();
        order.MarkAsPaid();
        order.MarkAsPreparing();

        var action = () => order.MarkAsDelivered();

        action.Should().Throw<InvalidOperationException>()
            .WithMessage("Cannot transition from Preparing to Delivered");
    }

    [Fact]
    public void Cancel_FromCreated_ShouldTransitionToCancelled()
    {
        var order = Order.Create(_customer, _product);

        order.Cancel();

        order.Status.Should().Be(OrderStatus.Cancelled);
    }

    [Fact]
    public void Cancel_FromPaymentPending_ShouldTransitionToCancelled()
    {
        var order = Order.Create(_customer, _product);
        order.MarkAsPaymentPending();

        order.Cancel();

        order.Status.Should().Be(OrderStatus.Cancelled);
    }

    [Fact]
    public void Cancel_FromPaid_ShouldTransitionToCancelled()
    {
        var order = Order.Create(_customer, _product);
        order.MarkAsPaymentPending();
        order.MarkAsPaid();

        order.Cancel();

        order.Status.Should().Be(OrderStatus.Cancelled);
    }

    [Fact]
    public void Cancel_FromPreparing_ShouldTransitionToCancelled()
    {
        var order = Order.Create(_customer, _product);
        order.MarkAsPaymentPending();
        order.MarkAsPaid();
        order.MarkAsPreparing();

        order.Cancel();

        order.Status.Should().Be(OrderStatus.Cancelled);
    }

    [Fact]
    public void Cancel_FromOutForDelivery_ShouldTransitionToCancelled()
    {
        var order = Order.Create(_customer, _product);
        order.MarkAsPaymentPending();
        order.MarkAsPaid();
        order.MarkAsPreparing();
        order.MarkAsOutForDelivery();

        order.Cancel();

        order.Status.Should().Be(OrderStatus.Cancelled);
    }

    [Fact]
    public void Cancel_FromDelivered_ShouldThrow()
    {
        var order = Order.Create(_customer, _product);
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
    public void Refund_FromCancelled_ShouldTransitionToRefunded()
    {
        var order = Order.Create(_customer, _product);
        order.Cancel();

        order.Refund();

        order.Status.Should().Be(OrderStatus.Refunded);
    }

    [Fact]
    public void Refund_FromPaid_ShouldTransitionToRefunded()
    {
        var order = Order.Create(_customer, _product);
        order.MarkAsPaymentPending();
        order.MarkAsPaid();

        order.Refund();

        order.Status.Should().Be(OrderStatus.Refunded);
    }

    [Fact]
    public void Refund_FromCreated_ShouldThrow()
    {
        var order = Order.Create(_customer, _product);

        var action = () => order.Refund();

        action.Should().Throw<InvalidOperationException>()
            .WithMessage("Cannot refund order in status Created");
    }

    [Fact]
    public void Refund_FromPaymentPending_ShouldThrow()
    {
        var order = Order.Create(_customer, _product);
        order.MarkAsPaymentPending();

        var action = () => order.Refund();

        action.Should().Throw<InvalidOperationException>()
            .WithMessage("Cannot refund order in status PaymentPending");
    }

    [Fact]
    public void Refund_FromPreparing_ShouldThrow()
    {
        var order = Order.Create(_customer, _product);
        order.MarkAsPaymentPending();
        order.MarkAsPaid();
        order.MarkAsPreparing();

        var action = () => order.Refund();

        action.Should().Throw<InvalidOperationException>()
            .WithMessage("Cannot refund order in status Preparing");
    }

    [Fact]
    public void Refund_FromOutForDelivery_ShouldThrow()
    {
        var order = Order.Create(_customer, _product);
        order.MarkAsPaymentPending();
        order.MarkAsPaid();
        order.MarkAsPreparing();
        order.MarkAsOutForDelivery();

        var action = () => order.Refund();

        action.Should().Throw<InvalidOperationException>()
            .WithMessage("Cannot refund order in status OutForDelivery");
    }

    [Fact]
    public void Refund_FromDelivered_ShouldThrow()
    {
        var order = Order.Create(_customer, _product);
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
        var order = Order.Create(_customer, _product);
        order.Cancel();
        order.Refund();

        var action = () => order.Refund();

        action.Should().Throw<InvalidOperationException>()
            .WithMessage("Cannot refund order in status Refunded");
    }
}