using FoodDelivery.Services.Billing;
using FoodDelivery.Services.Billing.Billing;
using FoodDelivery.Services.Billing.Billing.Payments;
using FoodDelivery.Services.Billing.Shared.Contracts;
using FoodDelivery.Services.Billing.Shared.Data;
using FoodDelivery.Services.Shared.Constants;
using Mediator;
using Microsoft.EntityFrameworkCore;
using Squirrel.Caching.Behaviors;
using Squirrel.Caching.Extensions;
using Squirrel.Core.Constants;
using Squirrel.Core.Extensions;
using Squirrel.Core.Persistence.EfCore;
using Squirrel.Core.Pipelines;
using Squirrel.Integration.Wolverine.Extensions;
using Squirrel.OpenApi.AspnetOpenApi.Extensions;
using Squirrel.Security.Jwt;
using Squirrel.Validation;
using Squirrel.Validation.Extensions;
using Squirrel.Web.Cors;
using Squirrel.Web.Extensions;
using Squirrel.Web.Minimal.Extensions;
using Squirrel.Web.RateLimit;
using Wolverine;

namespace FoodDelivery.Services.Billing.Shared.Extensions.HostApplicationBuilderExtensions;

public static partial class HostApplicationBuilderExtensions
{
    public static IHostApplicationBuilder AddInfrastructure(this IHostApplicationBuilder builder)
    {
        // https://github.com/martinothamar/Mediator
        // if we have mediator we should register it before AddCoreServices; otherwise it uses NullMediator
        builder.Services.AddMediator(options =>
        {
            options.ServiceLifetime = ServiceLifetime.Scoped;
            options.Namespace = "FoodDelivery.Services.Billing";
        });

        builder.AddCoreServices();

        builder.AddCustomVersioning();
        builder.AddAspnetOpenApi(["v1", "v2"]);

        builder.AddDefaultCors();

        builder.AddCustomAuthentication();
        builder.AddCustomAuthorization();

        builder.AddWolverineEventBus(
            configureMessagesTopologies: options =>
            {
                options.ConfigurePaymentsMessageTopology();
            },
            configureWolverineBusOptions: msgCfg =>
            {
                msgCfg.AutoConfigMessagesTopology = false;
                msgCfg.EnableDurability = true;
            },
            durabilityConnectionStringName: AspireApplicationResources.PostgresDatabase.Billing,
            assemblies: [typeof(BillingMetadata).Assembly]
        );

        // register endpoints
        builder.AddMinimalEndpoints(typeof(BillingMetadata).Assembly);

        // https://blog.maartenballiauw.be/post/2022/09/26/aspnet-core-rate-limiting-middleware.html
        builder.AddCustomRateLimit();

        builder.AddCustomCaching(redisConnectionStringName: AspireResources.Redis);

        // https://github.com/tonerdo/dotnet-env
        DotNetEnv.Env.TraversePath().Load();

        builder.Services.AddTransient(typeof(IPipelineBehavior<,>), typeof(StreamLoggingBehavior<,>));
        builder.Services.AddTransient(typeof(IPipelineBehavior<,>), typeof(RequestValidationBehavior<,>));
        builder.Services.AddTransient(typeof(IPipelineBehavior<,>), typeof(StreamRequestValidationBehavior<,>));
        builder.Services.AddTransient(typeof(IPipelineBehavior<,>), typeof(EfTxBehavior<,>));
        builder.Services.AddTransient(typeof(IPipelineBehavior<,>), typeof(DiagnosticsPipelineBehavior<,>));
        builder.Services.AddTransient(typeof(IPipelineBehavior<,>), typeof(CachingBehavior<,>));
        builder.Services.AddTransient(typeof(IPipelineBehavior<,>), typeof(StreamCachingBehavior<,>));
        builder.Services.AddTransient(typeof(IPipelineBehavior<,>), typeof(InvalidateCachingBehavior<,>));

        builder.Services.AddCustomValidators(typeof(BillingMetadata).Assembly);

        return builder;
    }
}