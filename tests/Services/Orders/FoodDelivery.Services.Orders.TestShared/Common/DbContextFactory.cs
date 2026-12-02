using FoodDelivery.Services.Orders.Shared.Data;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Storage.ValueConversion;
using Squirrel.Core.Persistence.EfCore;
using Squirrel.Core.Persistence.EfCore.Interceptors;

namespace FoodDelivery.Services.Orders.TestShared.Common;

public static class DbContextFactory
{
    public static OrdersDbContext Create()
    {
        var options = new DbContextOptionsBuilder<OrdersDbContext>()
            .UseInMemoryDatabase(databaseName: Guid.NewGuid().ToString())
            .ReplaceService<IValueConverterSelector, StronglyTypedIdValueConverterSelector<long>>()
            .AddInterceptors(new AuditInterceptor(), new SoftDeleteInterceptor(), new ConcurrencyInterceptor())
            .Options;

        var context = new OrdersDbContext(options);
        context.Database.EnsureCreated();

        return context;
    }

    public static async Task Destroy(OrdersDbContext context)
    {
        await context.Database.EnsureDeletedAsync();
        await context.DisposeAsync();
    }
}