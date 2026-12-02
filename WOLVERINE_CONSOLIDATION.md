# Wolverine Configuration Consolidation

## Background
Two separate Wolverine registrations were consolidated into a single call to `AddWolverineEventBus()` in `InfrastructureExtensions.cs`. The old pattern used:
1. `builder.Host.UseWolverine()` in `ApplicationConfigurations.cs` (saga-specific config)
2. `AddWolverineEventBus()` in `InfrastructureExtensions.cs` (general messaging)

Now everything is configured in `InfrastructureExtensions.cs` → `AddWolverineEventBus()`.

---

## Removed Settings from `UseWolverine` (ApplicationConfigurations.cs)

| Setting | Old Location | New Location |
|---------|-------------|--------------|
| `opts.ConfigureOrderSaga(connectionString)` | `ApplicationConfigurations.cs` → `builder.Host.UseWolverine()` | `InfrastructureExtensions.cs` → `AddWolverineEventBus(configureBusRegistration: opts => { opts.PersistMessagesWithPostgresql(connectionString); opts.UseEntityFrameworkCoreTransactions(); })` |
| `opts.PersistMessagesWithPostgresql(connectionString)` | Inside `ConfigureOrderSaga` | Inside `configureBusRegistration` lambda in `AddWolverineEventBus` |
| `opts.UseEntityFrameworkCoreTransactions()` | Inside `ConfigureOrderSaga` | Inside `configureBusRegistration` lambda in `AddWolverineEventBus` |

---

## Current Consolidated Configuration (`InfrastructureExtensions.cs`)

```csharp
builder.AddWolverineEventBus(
    configureMessagesTopologies: options =>
    {
        options.AddCustomerEndpoints();
    },
    configureWolverineBusOptions: msgCfg =>
    {
        msgCfg.AutoConfigMessagesTopology = false;
        msgCfg.EnableDurability = true;
    },
    configureBusRegistration: opts =>
    {
        var connectionString = builder.Configuration.GetConnectionString("OrdersDb")!;
        opts.PersistMessagesWithPostgresql(connectionString);
        opts.UseEntityFrameworkCoreTransactions();
    },
    durabilityConnectionStringName: AspireApplicationResources.PostgresDatabase.Orders,
    assemblies: [typeof(OrdersMetadata).Assembly]
);
```

### Mapping of Each Setting

| Parameter | Value | Purpose |
|-----------|-------|---------|
| `configureMessagesTopologies` | `options.AddCustomerEndpoints()` | Register RabbitMQ endpoint topology for customer messages |
| `configureWolverineBusOptions` | `AutoConfigMessagesTopology = false`, `EnableDurability = true` | Disable auto-topology, enable durable messaging |
| `configureBusRegistration` | Saga persistence config (PersistMessagesWithPostgresql, UseEntityFrameworkCoreTransactions) | Configure saga persistence with EF Core |
| `durabilityConnectionStringName` | `AspireApplicationResources.PostgresDatabase.Orders` | Connection string for Wolverine's message persistence (outbox) |
| `assemblies` | `[typeof(OrdersMetadata).Assembly]` | Assembly to scan for message handlers/sagas |

---

## SagaConfiguration.cs (Now Unused but Kept for Reference)

```csharp
public static class SagaConfiguration
{
    public static void ConfigureOrderSaga(this WolverineOptions opts, string connectionString)
    {
        opts.PersistMessagesWithPostgresql(connectionString);
        opts.UseEntityFrameworkCoreTransactions();
    }
}
```

This extension method is no longer called since the logic moved inline in `AddWolverineEventBus`. It can be removed or kept for documentation.

---

## Runtime Verification Checklist

To confirm the saga persistence, outbox, and RabbitMQ work at runtime:

### 1. Start Orders Service with Testcontainers
```bash
# From the solution root
dotnet run --project src/Services/Orders/FoodDelivery.Services.Orders.Api
```

### 2. Verify Outbox Table Created
```sql
-- Connect to PostgreSQL (OrdersDb)
SELECT * FROM wolverine.outbox;
-- Should show message persistence table
```

### 3. Verify Saga State Table
```sql
SELECT * FROM wolverine.sagas;
-- Should show saga state storage
```

### 4. Verify RabbitMQ Topology
```bash
# Check queues exist
rabbitmqadmin list queues
# Should see queues for: AuthorizePayment, PrepareOrder, DeliverOrder, RefundPayment, ReleaseStock, etc.
```

### 5. Integration Test with Testcontainers
Create a test that:
1. Starts PostgreSQL, RabbitMQ, MongoDB via Testcontainers
2. Starts the Orders API
3. Calls CreateOrder endpoint
4. Verifies OrderCreated event published
5. Verifies saga transitions through: Created → PaymentPending → Paid → Preparing → OutForDelivery → Delivered
6. Verifies compensating actions on failure (RefundPayment, ReleaseStock)

---

## Key Points

1. **Single registration**: Only one `AddWolverine()` call now (inside `AddWolverineEventBus`)
2. **Saga persistence**: Moved from `UseWolverine` in ApplicationConfigurations to `configureBusRegistration` in AddWolverineEventBus
3. **Durability**: Uses `AspireApplicationResources.PostgresDatabase.Orders` for both EF Core and Wolverine outbox
4. **RabbitMQ**: Configured via `options.UseRabbitMq(connectionString)` with connection string from Aspire or config
5. **Assemblies**: Only `OrdersMetadata` assembly is scanned (was already the case)