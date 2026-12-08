namespace FoodDelivery.Services.Shared.Orders.Orders.Commands.v1;

public record ReleaseStock(long OrderId, string Reason);