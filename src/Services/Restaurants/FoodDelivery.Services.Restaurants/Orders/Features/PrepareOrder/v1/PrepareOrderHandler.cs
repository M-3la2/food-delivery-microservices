using FoodDelivery.Services.Shared.Orders.Orders.Events.v1;
using Microsoft.Extensions.Logging;
using Wolverine;

namespace FoodDelivery.Services.Restaurants.Orders.Features.PrepareOrder.v1;

/// <summary>
/// Handler for preparing order in the Restaurants service (Saga pattern).
/// Validates order items and publishes PreparationFinished or PreparationFailed events.
/// Uses Wolverine 6.x convention-based handler pattern.
/// </summary>
public class PrepareOrderHandler
{
    private readonly ILogger<PrepareOrderHandler> _logger;

    public PrepareOrderHandler(ILogger<PrepareOrderHandler> logger)
    {
        _logger = logger;
    }

    public async ValueTask Handle(FoodDelivery.Services.Shared.Orders.Orders.Commands.v1.PrepareOrder command, IMessageContext context)
    {
        _logger.LogInformation("Preparing order items for OrderId: {OrderId}", command.OrderId);

        // Simulate validation of order items
        // In a real implementation, this would:
        // - Retrieve order from database
        // - Validate all order items exist and are valid
        // - Check if all items are in stock
        // - Mark items as reserved in inventory

        // For this implementation, we validate the order ID
        if (command.OrderId <= 0)
        {
            _logger.LogWarning("Preparation failed for OrderId: {OrderId} - Invalid order ID", command.OrderId);
            
            await context.PublishAsync(new PreparationFailed(command.OrderId, "Invalid order ID"));
            return;
        }

        // Simulate successful preparation
        // In a real implementation, this would check stock availability
        var hasStock = await ValidateStockAsync(command.OrderId);
        
        if (!hasStock)
        {
            _logger.LogWarning("Preparation failed for OrderId: {OrderId} - Items out of stock", command.OrderId);
            await context.PublishAsync(new PreparationFailed(command.OrderId, "Order items out of stock"));
            return;
        }

        _logger.LogInformation("Order preparation completed successfully for OrderId: {OrderId}", command.OrderId);

        // Publish PreparationFinished event
        await context.PublishAsync(new PreparationFinished(command.OrderId));
    }

    private async Task<bool> ValidateStockAsync(long orderId)
    {
        // Simulate stock validation
        // In a real implementation, this would query the stock database
        await Task.Delay(5); // Simulate database query
        return true; // Assume items are in stock for demo purposes
    }
}