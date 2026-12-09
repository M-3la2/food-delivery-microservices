using FoodDelivery.Services.Shared.Orders.Orders.Commands.v1;
using FoodDelivery.Services.Shared.Orders.Orders.Events.v1;
using Microsoft.Extensions.Logging;
using Squirrel.Integration.Wolverine.Extensions;
using Wolverine;

namespace FoodDelivery.Services.Billing.Payments.Features.AuthorizingPayment.v1;

/// <summary>
/// Handler for authorizing payment in the Billing service (Saga pattern).
/// Validates payment details and publishes PaymentAuthorized or PaymentFailed events.
/// Uses Wolverine 6.x convention-based handler pattern.
/// </summary>
public class AuthorizePaymentHandler
{
    private readonly ILogger<AuthorizePaymentHandler> _logger;

    public AuthorizePaymentHandler(ILogger<AuthorizePaymentHandler> logger)
    {
        _logger = logger;
    }

    public async ValueTask Handle(AuthorizePayment command, IMessageContext context)
    {
        _logger.LogInformation("Authorizing payment for OrderId: {OrderId}, Amount: {Amount}", command.OrderId, command.Amount);

        // Validate payment amount
        if (command.Amount <= 0)
        {
            _logger.LogWarning("Payment failed for OrderId: {OrderId} - Invalid amount: {Amount}", command.OrderId, command.Amount);
            
            await context.PublishAsync(new PaymentFailed(command.OrderId, "Payment amount must be greater than zero"));
            return;
        }

        // Validate order ID
        if (command.OrderId <= 0)
        {
            _logger.LogWarning("Payment failed for OrderId: {OrderId} - Invalid order ID", command.OrderId);
            
            await context.PublishAsync(new PaymentFailed(command.OrderId, "Invalid order ID"));
            return;
        }

        // Simulate successful payment authorization
        // In a real implementation, this would call a payment gateway
        _logger.LogInformation("Payment authorized successfully for OrderId: {OrderId}", command.OrderId);

        // Publish PaymentAuthorized event
        await context.PublishAsync(new PaymentAuthorized(command.OrderId));
    }
}