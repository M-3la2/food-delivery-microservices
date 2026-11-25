using Wolverine;
using Wolverine.EntityFrameworkCore;
using Wolverine.Postgresql;

namespace FoodDelivery.Services.Orders.Orders.Sagas;

public static class SagaConfiguration
{
    // Configure Wolverine saga persistence with EF Core
    public static void ConfigureOrderSaga(this WolverineOptions opts, string connectionString)
    {
        // For Wolverine 6.x, persistence is configured via the options
        opts.PersistMessagesWithPostgresql(connectionString);
        opts.UseEntityFrameworkCoreTransactions();
    }
}