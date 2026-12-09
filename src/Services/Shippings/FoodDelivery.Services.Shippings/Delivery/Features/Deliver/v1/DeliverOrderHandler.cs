using FoodDelivery.Services.Shared.Orders.Orders.Commands.v1;
using FoodDelivery.Services.Shared.Orders.Orders.Events.v1;
using Microsoft.Extensions.Logging;
using Wolverine;

namespace FoodDelivery.Services.Shippings.Delivery.Features.Deliver.v1;

/// <summary>
/// Handler for delivering order in the Shippings service (Saga pattern).
/// Consumes DeliverOrder command and publishes OrderDelivered event.
/// Uses Wolverine 6.x convention-based handler pattern.
/// </summary>
public class DeliverOrderHandler
{
    private readonly ILogger<DeliverOrderHandler> _logger;

    public DeliverOrderHandler(ILogger<DeliverOrderHandler> logger)
    {
        _logger = logger;
    }

    public async ValueTask Handle(DeliverOrder command, IMessageContext context)
    {
        _logger.LogInformation("Processing delivery for OrderId: {OrderId}", command.OrderId);

        // Validate order ID
        if (command.OrderId <= 0)
        {
            _logger.LogWarning("Delivery failed for OrderId: {OrderId} - Invalid order ID", command.OrderId);
            return;
        }

        // Process delivery
        // In a real implementation, this would:
        // - Retrieve delivery information from database
        // - Update delivery status
        // - Notify customer
        // - Complete the delivery process
        await Task.Delay(5); // Simulate database update
        
        _logger.LogInformation("Delivery completed successfully for OrderId: {OrderId}", command.OrderId);

        // Publish OrderDelivered event
        await context.PublishAsync(new OrderDelivered(command.OrderId));
    }
}