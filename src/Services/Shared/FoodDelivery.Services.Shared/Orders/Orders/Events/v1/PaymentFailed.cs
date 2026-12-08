namespace FoodDelivery.Services.Shared.Orders.Orders.Events.v1;

public record PaymentFailed(long OrderId, string Reason);