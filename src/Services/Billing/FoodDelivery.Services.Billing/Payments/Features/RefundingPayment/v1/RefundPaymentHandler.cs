using FoodDelivery.Services.Shared.Orders.Orders.Commands.v1;
using Microsoft.Extensions.Logging;
using Wolverine;

namespace FoodDelivery.Services.Billing.Payments.Features.RefundingPayment.v1;

/// <summary>
/// Handler for refunding payment in the Billing service (Saga compensation pattern).
/// Handles the RefundPayment command for compensating failed workflows.
/// Uses Wolverine 6.x convention-based handler pattern.
/// </summary>
public class RefundPaymentHandler
{
    private readonly ILogger<RefundPaymentHandler> _logger;

    public RefundPaymentHandler(ILogger<RefundPaymentHandler> logger)
    {
        _logger = logger;
    }

    public async ValueTask Handle(RefundPayment command, IMessageContext context)
    {
        _logger.LogInformation("Processing refund for OrderId: {OrderId}", command.OrderId);

        // Validate order ID
        if (command.OrderId <= 0)
        {
            _logger.LogWarning("Refund failed - Invalid order ID: {OrderId}", command.OrderId);
            return;
        }

        // Process the refund
        // In a real implementation, this would call a payment gateway refund API
        await Task.Delay(10); // Simulate async refund processing
        
        _logger.LogInformation("Refund processed successfully for OrderId: {OrderId}", command.OrderId);
    }
}