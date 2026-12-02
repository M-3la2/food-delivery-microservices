# Saga Audit Table - OrderSaga

This table documents all saga message flows (Start/Handle), state transitions, next messages, compensating actions, `MarkCompleted()` locations, and whether each message is actually sent by the code today.

| Trigger | Handler | Pre-State | Post-State | Next Message(s) Sent | Compensating Action | MarkCompleted() | Actually Sent by Code Today |
|---------|---------|-----------|------------|----------------------|---------------------|-----------------|----------------------------|
| **OrderCreated** | `Start` | (new saga) | PaymentPending | `AuthorizePayment`, `PrepareOrder` | None | No | **Yes** |
| **PaymentAuthorized** | `Handle` | PaymentPending | Paid | `DeliverOrder` | None | No | **Yes** |
| **PreparationFinished** | `Handle` | Paid | Preparing | `DeliverOrder` | None | No | **Yes** |
| **PaymentFailed** | `Handle` | PaymentPending | Cancelled | `RefundPayment`, `ReleaseStock` | Refund payment, release stock | **Yes** | **Yes** |
| **PreparationFailed** | `Handle` | Paid | Cancelled | `RefundPayment`, `ReleaseStock` | Refund payment, release stock | **Yes** | **Yes** |
| **OrderDelivered** | `Handle` | OutForDelivery | Delivered | None | None | **Yes** | **Yes** |

## Notes

- **Start method**: Returns tuple `(AuthorizePayment, PrepareOrder)` - both messages are cascaded by Wolverine automatically.
- **Handle methods returning messages**: Return single message (`DeliverOrder`) or tuple `(RefundPayment, ReleaseStock)` - cascaded by Wolverine.
- **Terminal states**: `Cancelled` (after PaymentFailed/PreparationFailed) and `Delivered` call `MarkCompleted()`.
- **Non-terminal states**: `PaymentPending`, `Paid`, `Preparing` do NOT call `MarkCompleted()`.
- **ReleaseStock**: Added as new compensation command for stock release on failures.
- All handlers that must send a next message or compensation actually do so by returning the message(s).

## Wolverine 6.2.0 Cascading Message Mechanism

In Wolverine 6.2.0, saga handlers can return messages that will be automatically sent (cascaded):
- `Start` can return a single message or tuple of messages
- `Handle` methods can return `void`, a single message, or tuple of messages
- Returned messages are enqueued and sent after the handler completes successfully
- This is the recommended pattern over explicitly calling `IMessageBus.SendAsync()`