using FoodDelivery.Services.Billing.Shared.Contracts;
using FoodDelivery.Services.Billing.Shared.Data;
using FoodDelivery.Services.Shared.Constants;
using Microsoft.EntityFrameworkCore;
using Squirrel.Core.Extensions;
using Squirrel.Core.Web.Extensions;
using Squirrel.Persistence.EfCore.Postgres;

namespace FoodDelivery.Services.Billing.Shared.Extensions.HostApplicationBuilderExtensions;

public static partial class HostApplicationBuilderExtensions
{
    public static IHostApplicationBuilder AddStorage(this IHostApplicationBuilder builder)
    {
        AddBillingDbContext(builder);

        return builder;
    }

    private static void AddBillingDbContext(IHostApplicationBuilder builder)
    {
        builder.AddPostgresDbContext<BillingDbContext>(
            connectionStringName: AspireApplicationResources.PostgresDatabase.Billing,
            action: app =>
            {
                if (app.Environment.IsDevelopment() || app.Environment.IsAspireRun())
                {
                    // apply migration for dev environment
                    app.AddMigration<BillingDbContext>();
                }
                else
                {
                    // just apply migration for production without seeding
                    app.AddMigration<BillingDbContext>();
                }
            }
        );

        builder.Services.AddScoped<IBillingDbContext>(provider => provider.GetRequiredService<BillingDbContext>());
    }
}