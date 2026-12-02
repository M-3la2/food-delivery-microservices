# OrderSaga Audit Table

**Generated:** 2025-06-25  
**Saga:** `FoodDelivery.Services.Orders.Orders.Sagas.OrderSaga`  
**Purpose:** Track order flow from creation through delivery with compensating actions

---

## State Machine Overview

| State | Description | Terminal? |
|-------|-------------|-----------|
| `Created` | Order created, not yet processed | No |
| `PaymentPending` | Payment authorization in progress | No |
| `Paid` | Payment authorized, awaiting preparation | No |
| `Preparing` | Kitchen preparing order | No |
| `OutForDelivery` | Order dispatched for delivery | No |
| `Delivered` | Order delivered successfully | **Yes** |
| `Cancelled` | Order cancelled (payment failed or preparation failed) | **Yes** |
| `Refunded` | Payment refunded after cancellation | **Yes** |

---

## Saga Method Audit

### 1. `Start(OrderCreated message)` → Returns `(AuthorizePayment, PrepareOrder)`

| Aspect | Detail |
|--------|--------|
| **Incoming Message** | `OrderCreated` (OrderId) |
| **Triggered By** | Order creation endpoint (not yet implemented) |
| **State Change** | `Created` → `PaymentPending` |
| **Outgoing Messages** | 1. `AuthorizePayment(OrderId, 100.0m)`<br>2. `PrepareOrder(OrderId)` |
| **Actually Sent?** | **YES** - Returned as tuple from `Start` method (Wolverine sends automatically) |
| **MarkCompleted()?** | NO |
| **Compensating Actions** | N/A (start of saga) |
| **Timeout?** | None configured |

---

### 2. `Handle(PaymentAuthorized message)` → `void`

| Aspect | Detail |
|--------|--------|
| **Incoming Message** | `PaymentAuthorized` (OrderId) |
| **Triggered By** | Payment service (handler not yet implemented) |
| **State Change** | `PaymentPending` → `Paid` |
| **Outgoing Messages** | **NONE** |
| **Actually Sent?** | N/A |
| **MarkCompleted()?** | NO |
| **Compensating Actions** | If preparation fails → `RefundPayment` should be sent |
| **Timeout?** | None configured |

**ISSUE:** No cascading message to trigger delivery preparation. Should probably send `PrepareOrder` or `DeliverOrder` here, but `PrepareOrder` was already sent in `Start`. Current flow has `PrepareOrder` sent in parallel with `AuthorizePayment`.

---

### 3. `Handle(PreparationFinished message)` → `void`

| Aspect | Detail |
|--------|--------|
| **Incoming Message** | `PreparationFinished` (OrderId) |
| **Triggered By** | Kitchen service (handler not yet implemented) |
| **State Change** | `Paid` → `Preparing` |
| **Outgoing Messages** | **NONE** |
| **Actually Sent?** | N/A |
| **MarkCompleted()?** | NO |
| **Compensating Actions** | If delivery fails → need compensation |
| **Timeout?** | None configured |

**ISSUE:** State transitions from `Paid` to `Preparing` but `PrepareOrder` was already sent at saga start. The state name "Preparing" matches the command "PrepareOrder" which is confusing. Should state be `Prepared` or `ReadyForDelivery`?

---

### 4. `Handle(PaymentFailed message)` → `void`

| Aspect | Detail |
|--------|--------|
| **Incoming Message** | `PaymentFailed` (OrderId, Reason) |
| **Triggered By** | Payment service (handler not yet implemented) |
| **State Change** | `PaymentPending` → `Cancelled` |
| **Outgoing Messages** | **NONE** (comment says "might trigger Refund if payment was partially processed") |
| **Actually Sent?** | NO - `RefundPayment` is NOT sent |
| **MarkCompleted()?** | **YES** |
| **Compensating Actions** | **MISSING** - Should send `RefundPayment(OrderId)` if payment was authorized |
| **Timeout?** | None configured |

**CRITICAL ISSUE:** Saga completes but no compensating action for potential partial payment.

---

### 5. `Handle(PreparationFailed message)` → `void`

| Aspect | Detail |
|--------|--------|
| **Incoming Message** | `PreparationFailed` (OrderId, Reason) |
| **Triggered By** | Kitchen service (handler not yet implemented) |
| **State Change** | `Paid` → `Cancelled` |
| **Outgoing Messages** | **NONE** (comment says "Compensate payment if it was authorized") |
| **Actually Sent?** | NO - `RefundPayment` is NOT sent |
| **MarkCompleted()?** | **YES** |
| **Compensating Actions** | **MISSING** - Should send `RefundPayment(OrderId)` since payment was authorized |
| **Timeout?** | None configured |

**CRITICAL ISSUE:** Saga completes but no compensating action for authorized payment.

---

### 6. `Handle(OrderDelivered message)` → `void`

| Aspect | Detail |
|--------|--------|
| **Incoming Message** | `OrderDelivered` (OrderId) |
| **Triggered By** | Delivery service (handler not yet implemented) |
| **State Change** | `OutForDelivery` → `Delivered` |
| **Outgoing Messages** | **NONE** |
| **Actually Sent?** | N/A |
| **MarkCompleted()?** | **YES** |
| **Compensating Actions** | N/A (successful terminal state) |
| **Timeout?** | None configured |

**ISSUE:** There's no handler for transitioning from `Preparing` to `OutForDelivery`. The `DeliverOrder` command exists in contracts but no handler in saga.

---

## Missing Messages/Handlers

| Missing | Description |
|---------|-------------|
| `ReleaseStock` | Stock release compensation for failed orders (defined in `OrderStatus` enum but no message contract) |
| `DeliverOrder` handler | Transition `Preparing` → `OutForDelivery` |
| `RefundPayment` emission | In `PaymentFailed` and `PreparationFailed` handlers |
| Timeout handling | No saga timeouts configured for stuck states |

---

## Summary of Required Fixes

| Priority | Fix |
|----------|-----|
| **P0** | Add `RefundPayment` emission in `PaymentFailed` and `PreparationFailed` handlers |
| **P0** | Add `ReleaseStock` message contract and emission in failure paths |
| **P0** | Add `Handle(DeliverOrder)` or auto-transition `Preparing` → `OutForDelivery` |
| **P1** | Add saga timeouts for stuck states (`PaymentPending`, `Paid`, `Preparing`, `OutForDelivery`) |
| **P1** | Clarify state naming: `Preparing` vs `Prepared` vs `ReadyForDelivery` |
| **P2** | Add `PaymentAuthorized` → send `PrepareOrder` (or verify parallel send in Start is correct) |
| **P2** | Ensure `MarkCompleted()` only in terminal states (Delivered, Cancelled, Refunded) |

---

## Wolverine Saga Configuration

Currently configured in two places (CONFLICT):

1. **ApplicationConfigurations.cs** (line 16-20):
   ```csharp
   builder.Host.UseWolverine(opts => {
       opts.PersistMessagesWithPostgresql(connectionString);
       opts.UseEntityFrameworkCoreTransactions();
   });
   ```

2. **InfrastructureExtensions.cs** (line 43-55) via `AddWolverineEventBus`:
   ```csharp
   builder.AddWolverineEventBus(..., durabilityConnectionStringName: ..., assemblies: [...]);
   ```
   Which internally calls `ConfigureDurability` → `PersistMessagesWithPostgresql` + `UseEntityFrameworkCoreTransactions`

**Need to consolidate into single Wolverine configuration.**