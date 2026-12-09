using Microsoft.Extensions.Logging;
using Wolverine;

namespace FoodDelivery.Services.Restaurants.Orders.Features.ReleaseStock.v1;

/// <summary>
/// Handler for releasing stock in the Restaurants service (Saga compensation pattern).
/// Handles the ReleaseStock command for compensating failed workflows.
/// Uses Wolverine 6.x convention-based handler pattern.
/// </summary>
public class ReleaseStockHandler
{
    private readonly ILogger<ReleaseStockHandler> _logger;

    public ReleaseStockHandler(ILogger<ReleaseStockHandler> logger)
    {
        _logger = logger;
    }

    public async ValueTask Handle(FoodDelivery.Services.Shared.Orders.Orders.Commands.v1.ReleaseStock command, IMessageContext context)
    {
        _logger.LogInformation("Releasing stock for OrderId: {OrderId}, Reason: {Reason}", command.OrderId, command.Reason);

        // Validate order ID
        if (command.OrderId <= 0)
        {
            _logger.LogWarning("Stock release failed - Invalid order ID: {OrderId}", command.OrderId);
            return;
        }

        // Process stock release
        // In a real implementation, this would:
        // - Retrieve reserved items for the order
        // - Return them to available stock
        // - Log the compensation action
        await Task.Delay(5); // Simulate database update
        
        _logger.LogInformation("Stock released successfully for OrderId: {OrderId}", command.OrderId);
    }
}