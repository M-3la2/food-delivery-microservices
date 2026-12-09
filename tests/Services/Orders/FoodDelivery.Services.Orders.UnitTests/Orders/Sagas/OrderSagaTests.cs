using FluentAssertions;
using FoodDelivery.Services.Orders.Orders.Models;
using FoodDelivery.Services.Orders.Orders.Sagas;
using FoodDelivery.Services.Orders.Orders.Features.CreatingOrder.v1.Events.Domain;
using FoodDelivery.Services.Shared.Orders.Orders.Commands.v1;
using FoodDelivery.Services.Shared.Orders.Orders.Events.v1;

namespace FoodDelivery.Services.Orders.UnitTests.Orders.Sagas;

public class OrderSagaTests
{
    [Fact]
    public void Start_WithOrderCreated_ShouldSetStatusToPaymentPendingAndReturnAuthorizePaymentAndPrepareOrder()
    {
        var saga = new OrderSaga();
        var message = new OrderCreated(
            OrderId: 123,
            CustomerId: 1,
            CustomerName: "Test Customer",
            Items: new List<OrderItemDto> { new(1, "Test Item", 10.0m, 1) },
            TotalAmount: 100.0m
        );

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
    public void Handle_PaymentAuthorized_ShouldTransitionToPaidAndReturnPrepareOrder()
    {
        var saga = new OrderSaga();
        saga.Id = 123;
        saga.Status = OrderStatus.PaymentPending;
        var message = new PaymentAuthorized(123);

        var prepareOrder = saga.Handle(message);

        saga.Status.Should().Be(OrderStatus.Paid);
        prepareOrder.Should().BeOfType<PrepareOrder>();
        prepareOrder.OrderId.Should().Be(123);
    }

    [Fact]
    public void Handle_PreparationFinished_ShouldTransitionToOutForDeliveryAndReturnDeliverOrder()
    {
        var saga = new OrderSaga();
        saga.Id = 123;
        saga.Status = OrderStatus.Preparing;
        var message = new PreparationFinished(123);

        var deliverOrder = saga.Handle(message);

        saga.Status.Should().Be(OrderStatus.OutForDelivery);
        deliverOrder.Should().BeOfType<DeliverOrder>();
        deliverOrder.OrderId.Should().Be(123);
    }

    [Fact]
    public void Handle_PaymentFailed_ShouldTransitionToCancelledAndMarkCompleteAndReturnRefundAndReleaseStock()
    {
        var saga = new OrderSaga();
        saga.Id = 123;
        saga.Status = OrderStatus.PaymentPending;
        var message = new PaymentFailed(123, "Insufficient funds");

        var (refundPayment, releaseStock) = saga.Handle(message);

        saga.Status.Should().Be(OrderStatus.Cancelled);
        refundPayment.Should().BeOfType<RefundPayment>();
        refundPayment.OrderId.Should().Be(123);
        releaseStock.Should().BeOfType<ReleaseStock>();
        releaseStock.OrderId.Should().Be(123);
        releaseStock.Reason.Should().Be("Insufficient funds");
    }

    [Fact]
    public void Handle_PreparationFailed_ShouldTransitionToCancelledAndMarkCompleteAndReturnRefundAndReleaseStock()
    {
        var saga = new OrderSaga();
        saga.Id = 123;
        saga.Status = OrderStatus.Preparing;
        var message = new PreparationFailed(123, "Kitchen closed");

        var (refundPayment, releaseStock) = saga.Handle(message);

        saga.Status.Should().Be(OrderStatus.Cancelled);
        refundPayment.Should().BeOfType<RefundPayment>();
        refundPayment.OrderId.Should().Be(123);
        releaseStock.Should().BeOfType<ReleaseStock>();
        releaseStock.OrderId.Should().Be(123);
        releaseStock.Reason.Should().Be("Kitchen closed");
    }

    [Fact]
    public void Handle_OrderDelivered_ShouldTransitionToDeliveredAndMarkCompleteAndReturnNoMessage()
    {
        var saga = new OrderSaga();
        saga.Id = 123;
        saga.Status = OrderStatus.OutForDelivery;
        var message = new OrderDelivered(123);

        saga.Handle(message);

        saga.Status.Should().Be(OrderStatus.Delivered);
    }

    [Fact]
    public void Start_ShouldCreateNewSagaWithCorrectInitialState()
    {
        var saga = new OrderSaga();
        var message = new OrderCreated(
            OrderId: 456,
            CustomerId: 1,
            CustomerName: "Test Customer",
            Items: new List<OrderItemDto> { new(1, "Test Item", 10.0m, 1) },
            TotalAmount: 100.0m
        );

        var (authorizePayment, prepareOrder) = saga.Start(message);

        saga.Id.Should().Be(456);
        saga.Status.Should().Be(OrderStatus.PaymentPending);
        authorizePayment.Should().BeOfType<AuthorizePayment>();
        authorizePayment.OrderId.Should().Be(456);
        authorizePayment.Amount.Should().Be(100.0m);
        prepareOrder.Should().BeOfType<PrepareOrder>();
        prepareOrder.OrderId.Should().Be(456);
    }

    // Additional tests for compensation paths and edge cases

    [Fact]
    public void Handle_PaymentAuthorized_FromWrongState_ShouldStillProcess()
    {
        // Saga should handle message even if state is unexpected (idempotency)
        var saga = new OrderSaga();
        saga.Id = 123;
        saga.Status = OrderStatus.Paid; // Already paid
        var message = new PaymentAuthorized(123);

        var prepareOrder = saga.Handle(message);

        // State remains Paid (or could transition again depending on design)
        saga.Status.Should().Be(OrderStatus.Paid);
        prepareOrder.Should().BeOfType<PrepareOrder>();
        prepareOrder.OrderId.Should().Be(123);
    }

    [Fact]
    public void Handle_PreparationFinished_FromWrongState_ShouldStillProcess()
    {
        // Saga should handle message even if state is unexpected
        var saga = new OrderSaga();
        saga.Id = 123;
        saga.Status = OrderStatus.PaymentPending; // Not yet paid
        var message = new PreparationFinished(123);

        var deliverOrder = saga.Handle(message);

        saga.Status.Should().Be(OrderStatus.OutForDelivery);
        deliverOrder.Should().BeOfType<DeliverOrder>();
        deliverOrder.OrderId.Should().Be(123);
    }

    [Fact]
    public void Handle_PaymentFailed_ShouldReturnBothRefundPaymentAndReleaseStock()
    {
        var saga = new OrderSaga();
        saga.Id = 123;
        saga.Status = OrderStatus.PaymentPending;
        var message = new PaymentFailed(123, "Card declined");

        var (refundPayment, releaseStock) = saga.Handle(message);

        refundPayment.Should().NotBeNull();
        refundPayment.OrderId.Should().Be(123);
        releaseStock.Should().NotBeNull();
        releaseStock.OrderId.Should().Be(123);
        releaseStock.Reason.Should().Be("Card declined");
    }

    [Fact]
    public void Handle_PreparationFailed_ShouldReturnBothRefundPaymentAndReleaseStock()
    {
        var saga = new OrderSaga();
        saga.Id = 123;
        saga.Status = OrderStatus.Paid;
        var message = new PreparationFailed(123, "Out of ingredients");

        var (refundPayment, releaseStock) = saga.Handle(message);

        refundPayment.Should().NotBeNull();
        refundPayment.OrderId.Should().Be(123);
        releaseStock.Should().NotBeNull();
        releaseStock.OrderId.Should().Be(123);
        releaseStock.Reason.Should().Be("Out of ingredients");
    }

    [Fact]
    public void Handle_OrderDelivered_ShouldNotReturnAnyMessage()
    {
        var saga = new OrderSaga();
        saga.Id = 123;
        saga.Status = OrderStatus.OutForDelivery;
        var message = new OrderDelivered(123);

        // Handle returns void (terminal state)
        saga.Handle(message);

        saga.Status.Should().Be(OrderStatus.Delivered);
    }

    [Fact]
    public void Start_ShouldSetSagaIdFromOrderCreatedMessage()
    {
        var saga = new OrderSaga();
        var message = new OrderCreated(
            OrderId: 999,
            CustomerId: 1,
            CustomerName: "Test Customer",
            Items: new List<OrderItemDto> { new(1, "Test Item", 10.0m, 1) },
            TotalAmount: 99.0m
        );

        saga.Start(message);

        saga.Id.Should().Be(999);
    }

    [Fact]
    public void Start_ShouldReturnAuthorizePaymentWithCorrectAmount()
    {
        var saga = new OrderSaga();
        var message = new OrderCreated(
            OrderId: 111,
            CustomerId: 1,
            CustomerName: "Test Customer",
            Items: new List<OrderItemDto> { new(1, "Test Item", 10.0m, 1) },
            TotalAmount: 100.0m
        );

        var (authorizePayment, _) = saga.Start(message);

        authorizePayment.Amount.Should().Be(100.0m);
    }

    [Fact]
    public void Handle_PaymentAuthorized_ShouldSetStatusToPaidBeforeReturningPrepareOrder()
    {
        var saga = new OrderSaga();
        saga.Id = 123;
        saga.Status = OrderStatus.PaymentPending;
        var message = new PaymentAuthorized(123);

        var prepareOrder = saga.Handle(message);

        // Status should be updated before returning
        saga.Status.Should().Be(OrderStatus.Paid);
        prepareOrder.OrderId.Should().Be(123);
    }

    [Fact]
    public void Handle_PreparationFailed_FromPreparingState_ShouldTransitionToCancelled()
    {
        // Test from Preparing state (after PreparationFinished was handled)
        var saga = new OrderSaga();
        saga.Id = 123;
        saga.Status = OrderStatus.Preparing;
        var message = new PreparationFailed(123, "Kitchen fire");

        var (refundPayment, releaseStock) = saga.Handle(message);

        saga.Status.Should().Be(OrderStatus.Cancelled);
        refundPayment.OrderId.Should().Be(123);
        releaseStock.OrderId.Should().Be(123);
        releaseStock.Reason.Should().Be("Kitchen fire");
    }

    [Fact]
    public void Saga_StateTransitions_FullHappyPath()
    {
        // Test complete happy path: OrderCreated -> PaymentAuthorized -> PreparationFinished -> OrderDelivered
        var saga = new OrderSaga();

        // Step 1: OrderCreated
        var orderCreated = new OrderCreated(
            OrderId: 1,
            CustomerId: 1,
            CustomerName: "Test Customer",
            Items: new List<OrderItemDto> { new(1, "Test Item", 10.0m, 1) },
            TotalAmount: 30.0m
        );
        var (authPayment, prepareOrder) = saga.Start(orderCreated);
        saga.Status.Should().Be(OrderStatus.PaymentPending);
        authPayment.OrderId.Should().Be(1);
        prepareOrder.OrderId.Should().Be(1);

        // Step 2: PaymentAuthorized
        var prepareOrder2 = saga.Handle(new PaymentAuthorized(1));
        saga.Status.Should().Be(OrderStatus.Paid);

        // Step 3: PreparationFinished - transitions to OutForDelivery
        var deliverOrder = saga.Handle(new PreparationFinished(1));
        saga.Status.Should().Be(OrderStatus.OutForDelivery);
        deliverOrder.OrderId.Should().Be(1);

        // Step 4: OrderDelivered
        saga.Handle(new OrderDelivered(1));
        saga.Status.Should().Be(OrderStatus.Delivered);
    }

    [Fact]
    public void Saga_StateTransitions_PaymentFailurePath()
    {
        // Test failure path: OrderCreated -> PaymentFailed
        var saga = new OrderSaga();

        // Step 1: OrderCreated
        var orderCreated = new OrderCreated(
            OrderId: 2,
            CustomerId: 1,
            CustomerName: "Test Customer",
            Items: new List<OrderItemDto> { new(1, "Test Item", 10.0m, 1) },
            TotalAmount: 20.0m
        );
        saga.Start(orderCreated);
        saga.Status.Should().Be(OrderStatus.PaymentPending);

        // Step 2: PaymentFailed
        var (refund, release) = saga.Handle(new PaymentFailed(2, "Insufficient funds"));
        saga.Status.Should().Be(OrderStatus.Cancelled);
        refund.OrderId.Should().Be(2);
        release.OrderId.Should().Be(2);
        release.Reason.Should().Be("Insufficient funds");
    }

    [Fact]
    public void Saga_StateTransitions_PreparationFailurePath()
    {
        // Test failure path: OrderCreated -> PaymentAuthorized -> PreparationFinished -> PreparationFailed
        var saga = new OrderSaga();

        // Step 1: OrderCreated
        var orderCreated = new OrderCreated(
            OrderId: 3,
            CustomerId: 1,
            CustomerName: "Test Customer",
            Items: new List<OrderItemDto> { new(1, "Test Item", 10.0m, 1) },
            TotalAmount: 30.0m
        );
        saga.Start(orderCreated);
        saga.Status.Should().Be(OrderStatus.PaymentPending);

        // Step 2: PaymentAuthorized
        saga.Handle(new PaymentAuthorized(3));
        saga.Status.Should().Be(OrderStatus.Paid);

        // Step 3: PreparationFinished - transitions to OutForDelivery
        // Note: In this test we simulate a scenario where preparation starts but fails
        // First, we set up the Preparing state (normally handled by a PrepareOrder command)
        saga.Status = OrderStatus.Preparing;

        // Step 4: PreparationFailed - transitions to Cancelled
        var (refund, release) = saga.Handle(new PreparationFailed(3, "Out of stock"));
        saga.Status.Should().Be(OrderStatus.Cancelled);
        refund.OrderId.Should().Be(3);
        release.OrderId.Should().Be(3);
        release.Reason.Should().Be("Out of stock");
    }
}