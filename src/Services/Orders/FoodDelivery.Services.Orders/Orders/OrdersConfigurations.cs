using Asp.Versioning.Builder;

namespace FoodDelivery.Services.Orders.Orders;

internal static class OrdersConfigurations
{
    internal const string Tag = "Orders";
    internal const string OrdersPrefixUri =
        $"{FoodDelivery.Services.Orders.ApplicationConfigurations.OrderModulePrefixUri}";
    internal static ApiVersionSet VersionSet { get; private set; } = default!;

    internal static WebApplicationBuilder AddOrdersModuleServices(this WebApplicationBuilder builder)
    {
        return builder;
    }

    public static IEndpointRouteBuilder MapOrdersModuleEndpoints(IEndpointRouteBuilder endpoints)
    {
        VersionSet = endpoints.NewApiVersionSet(Tag).Build();

        // Here we can add endpoints manually but, if our endpoint inherits from `IMinimalEndpointDefinition`, they discover automatically.
        return endpoints;
    }
}