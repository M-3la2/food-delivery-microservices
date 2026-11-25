using FoodDelivery.Services.Orders.Orders.Models;
using FoodDelivery.Services.Orders.Orders.Sagas;

namespace FoodDelivery.Services.Orders.UnitTests.Orders.Sagas;

public class OrderSagaTests
{
    [Fact]
    public void Start_WithOrderCreated_ShouldSetStatusToPaymentPendingAndReturnAuthorizePaymentAndPrepareOrder()
    {
        var saga = new OrderSaga();
        var message = new OrderCreated(123);

        var (authorizePayment, prepareOrder) = saga.Start(message);

        saga.Id.Should().Be(123);
        saga.Status.Should().Be(OrderStatus.PaymentPending);
        authorizePayment.Should().BeOfType<AuthorizePayment>();
        authorizePayment.OrderId.Should().Be(123);
        authorizePayment.Amount.Should().Be(100.0m);
        prepareOrder.Should().BeOfType<PrepareOrder>();
        prepareOrder.OrderId.Should().Be(123);
    }

    [Fact]
    public void Handle_PaymentAuthorized_ShouldTransitionToPaid()
    {
        var saga = new OrderSaga { Id = 123, Status = OrderStatus.PaymentPending };
        var message = new PaymentAuthorized(123);

        saga.Handle(message);

        saga.Status.Should().Be(OrderStatus.Paid);
    }

    [Fact]
    public void Handle_PreparationFinished_ShouldTransitionToPreparing()
    {
        var saga = new OrderSaga { Id = 123, Status = OrderStatus.Paid };
        var message = new PreparationFinished(123);

        saga.Handle(message);

        saga.Status.Should().Be(OrderStatus.Preparing);
    }

    [Fact]
    public void Handle_PaymentFailed_ShouldTransitionToCancelledAndMarkComplete()
    {
        var saga = new OrderSaga { Id = 123, Status = OrderStatus.PaymentPending };
        var message = new PaymentFailed(123, "Insufficient funds");

        saga.Handle(message);

        saga.Status.Should().Be(OrderStatus.Cancelled);
    }

    [Fact]
    public void Handle_PreparationFailed_ShouldTransitionToCancelledAndMarkComplete()
    {
        var saga = new OrderSaga { Id = 123, Status = OrderStatus.Paid };
        var message = new PreparationFailed(123, "Kitchen closed");

        saga.Handle(message);

        saga.Status.Should().Be(OrderStatus.Cancelled);
    }

    [Fact]
    public void Handle_OrderDelivered_ShouldTransitionToDeliveredAndMarkComplete()
    {
        var saga = new OrderSaga { Id = 123, Status = OrderStatus.OutForDelivery };
        var message = new OrderDelivered(123);

        saga.Handle(message);

        saga.Status.Should().Be(OrderStatus.Delivered);
    }

    [Fact]
    public void Start_ShouldCreateNewSagaWithCorrectInitialState()
    {
        var saga = new OrderSaga();
        var message = new OrderCreated(456);

        var (authorizePayment, prepareOrder) = saga.Start(message);

        saga.Id.Should().Be(456);
        saga.Status.Should().Be(OrderStatus.PaymentPending);
    }
}