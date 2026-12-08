using FoodDelivery.Services.Billing.Shared.Contracts;
using Microsoft.EntityFrameworkCore;
using Squirrel.Core.Persistence.EfCore;

namespace FoodDelivery.Services.Billing.Shared.Data;

public class BillingDbContext : EfDbContextBase, IBillingDbContext
{
    public const string DefaultSchema = "billing";

    public DbSet<Payment> Payments => Set<Payment>();

    public BillingDbContext(DbContextOptions<BillingDbContext> options)
        : base(options) { }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.HasPostgresExtension(EfConstants.UuidGenerator);
        modelBuilder.ApplyConfigurationsFromAssembly(Assembly.GetExecutingAssembly());
    }
}