using FoodDelivery.Services.Billing.Billing;
using FoodDelivery.Services.Billing.Shared.Extensions.HostApplicationBuilderExtensions;

namespace FoodDelivery.Services.Billing;

public static class ApplicationConfigurations
{
    public const string BillingModulePrefixUri = "api/v{version:apiVersion}/billing";

    public static WebApplicationBuilder AddApplicationServices(this WebApplicationBuilder builder)
    {
        // Billing Configurations
        builder.AddStorage();

        // Modules
        builder.AddBillingModuleServices();

        return builder;
    }

    public static IEndpointRouteBuilder MapApplicationEndpoints(this IEndpointRouteBuilder endpoints)
    {
        return endpoints;
    }
}