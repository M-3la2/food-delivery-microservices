using FoodDelivery.Services.Billing.Shared.Extensions.HostApplicationBuilderExtensions;
using Asp.Versioning.Builder;
using Microsoft.AspNetCore.Builder;
using Microsoft.Extensions.DependencyInjection;
using Wolverine;

namespace FoodDelivery.Services.Billing.Billing;

internal static class BillingConfigurations
{
    internal const string Tag = "Billing";
    internal const string BillingPrefixUri =
        $"{FoodDelivery.Services.Billing.ApplicationConfigurations.BillingModulePrefixUri}";
    
    internal static ApiVersionSet VersionSet { get; private set; } = default!;

    internal static WebApplicationBuilder AddBillingModuleServices(this WebApplicationBuilder builder)
    {
        return builder;
    }

    public static IEndpointRouteBuilder MapBillingModuleEndpoints(IEndpointRouteBuilder endpoints)
    {
        VersionSet = endpoints.NewApiVersionSet(Tag).Build();

        // Here we can add endpoints manually but, if our endpoint inherits from `IMinimalEndpointDefinition`, they discover automatically.
        return endpoints;
    }
}