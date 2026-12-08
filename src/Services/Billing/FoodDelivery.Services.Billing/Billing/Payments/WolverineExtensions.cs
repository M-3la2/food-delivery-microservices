using Wolverine;

namespace FoodDelivery.Services.Billing.Billing.Payments;

internal static class WolverineExtensions
{
    internal static void ConfigurePaymentsMessageTopology(this WolverineOptions options)
    {
        // Wolverine 6.x convention-based handler registration:
        // - AuthorizePaymentHandler handles AuthorizePayment commands and publishes events
        // - RefundPaymentHandler handles RefundPayment commands for saga compensation
        // Wolverine automatically discovers handlers with Handle(message, IMessageContext) methods
        
        // No explicit registration needed - Wolverine uses convention-based discovery
        // Handlers are automatically found through assembly scanning
    }
}