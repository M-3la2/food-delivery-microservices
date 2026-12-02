using FoodDelivery.Services.Orders.Shared.Data;
using NSubstitute;
using Tests.Shared.XunitCategories;
using Xunit;

namespace FoodDelivery.Services.Orders.TestShared.Common;

[CollectionDefinition(nameof(QueryTestCollection))]
public class QueryTestCollection : ICollectionFixture<OrderServiceUnitTestBase>;

[CategoryTrait(TestCategory.Unit)]
public class OrderServiceUnitTestBase : IAsyncDisposable
{
    public OrdersDbContext OrdersDbContext { get; } = DbContextFactory.Create();

    public async ValueTask DisposeAsync()
    {
        await DbContextFactory.Destroy(OrdersDbContext);
    }
}