namespace FoodDelivery.Services.Shared.Orders.Orders.Events.v1;

public record PreparationFailed(long OrderId, string Reason);