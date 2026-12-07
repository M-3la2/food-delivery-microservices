using FoodDelivery.Services.Orders.Orders.Features.CreatingOrder.v1.Events.Domain;
using Squirrel.Integration.Wolverine;
using Wolverine;

namespace FoodDelivery.Services.Orders.Orders;

internal static class WolverineExtensions
{
    internal static void AddOrderEndpoints(this WolverineOptions options)
    {
        // Configure saga message handling
        // Wolverine sagas use auto-discovery via the Saga base class
        // Register the saga with the message type that triggers it
        options.ListenToPrimaryExchange<OrderCreated>();
    }
}