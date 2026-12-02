using FoodDelivery.Services.Orders.Orders;
using FoodDelivery.Services.Orders.Shared.Extensions.HostApplicationBuilderExtensions;

namespace FoodDelivery.Services.Orders;

public static class ApplicationConfigurations
{
    public const string OrderModulePrefixUri = "api/v{version:apiVersion}/orders";

    public static WebApplicationBuilder AddApplicationServices(this WebApplicationBuilder builder)
    {
        // Orders Configurations
        builder.AddStorage();

        // Modules
        builder.AddOrdersModuleServices();

        return builder;
    }

    public static IEndpointRouteBuilder MapApplicationEndpoints(this IEndpointRouteBuilder endpoints)
    {
        // Endpoints are auto-discovered via Scrutor scanning for IMinimalEndpoint implementations
        return endpoints;
    }
}
