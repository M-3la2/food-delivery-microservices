using Squirrel.Abstractions.Persistence;

namespace FoodDelivery.Services.Customers.Shared.Data;

public class CustomersDataSeeder : IDataSeeder<CustomersDbContext>
{
    public Task SeedAsync(CustomersDbContext context, CancellationToken cancellationToken = default)
    {
        return Task.CompletedTask;
    }
}
