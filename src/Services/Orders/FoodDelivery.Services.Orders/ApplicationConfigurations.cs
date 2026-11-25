using FoodDelivery.Services.Orders.Orders.Sagas;
using FoodDelivery.Services.Orders.Shared.Extensions.HostApplicationBuilderExtensions;
using Wolverine;

namespace FoodDelivery.Services.Orders;

public static class ApplicationConfigurations
{
    public const string OrderModulePrefixUri = "api/v{version:apiVersion}/orders";

    public static WebApplicationBuilder AddApplicationServices(this WebApplicationBuilder builder)
    {
        // Orders Configurations
        builder.AddStorage();
        
        builder.Host.UseWolverine(opts =>
        {
            var connectionString = builder.Configuration.GetConnectionString("OrdersDb")!;
            opts.ConfigureOrderSaga(connectionString);
        });

        // Modules

        return builder;
    }

    public static IEndpointRouteBuilder MapApplicationEndpoints(this IEndpointRouteBuilder endpoints)
    {
        // Modules
        return endpoints;
    }
}
