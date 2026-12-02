using FoodDelivery.Services.Orders.Orders.Features.CreatingOrder.v1.Events.Domain;

namespace FoodDelivery.Services.Orders.Orders.Sagas;

// --- Commands ---
public record AuthorizePayment(long OrderId, decimal Amount);
public record PrepareOrder(long OrderId);
public record DeliverOrder(long OrderId);
public record RefundPayment(long OrderId);
public record ReleaseStock(long OrderId, string Reason);

// --- Events ---
// OrderCreated domain event is defined in Domain/OrderCreated.cs
// The saga will handle the domain event OrderCreated from there
public record PaymentAuthorized(long OrderId);
public record PaymentFailed(long OrderId, string Reason);
public record PreparationFinished(long OrderId);
public record PreparationFailed(long OrderId, string Reason);
public record OrderDelivered(long OrderId);
