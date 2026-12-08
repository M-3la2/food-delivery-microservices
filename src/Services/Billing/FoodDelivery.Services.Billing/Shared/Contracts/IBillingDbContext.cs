using Microsoft.EntityFrameworkCore;
using Squirrel.Abstractions.Persistence;

namespace FoodDelivery.Services.Billing.Shared.Contracts;

public interface IBillingDbContext : IDbFacadeResolver
{
    DbSet<Payment> Payments { get; }
}

public class Payment
{
    public int Id { get; set; }
    public int OrderId { get; set; }
    public decimal Amount { get; set; }
    public string Status { get; set; } = "Pending";
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public DateTime? UpdatedAt { get; set; }
}