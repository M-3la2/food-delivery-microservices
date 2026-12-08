namespace FoodDelivery.Services.Shared.Orders.Orders.Commands.v1;

public record AuthorizePayment(long OrderId, decimal Amount);