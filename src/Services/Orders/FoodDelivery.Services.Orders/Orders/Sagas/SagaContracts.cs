namespace FoodDelivery.Services.Orders.Orders.Sagas;

// --- Commands ---
public record AuthorizePayment(long OrderId, decimal Amount);
public record PrepareOrder(long OrderId);
public record DeliverOrder(long OrderId);
public record RefundPayment(long OrderId);

// --- Events ---
public record OrderCreated(long OrderId);
public record PaymentAuthorized(long OrderId);
public record PaymentFailed(long OrderId, string Reason);
public record PreparationFinished(long OrderId);
public record PreparationFailed(long OrderId, string Reason);
public record OrderDelivered(long OrderId);
