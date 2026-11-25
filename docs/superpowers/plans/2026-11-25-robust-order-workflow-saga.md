# Robust Order Workflow & Saga Implementation Plan

> **For agentic workers:** REQUIRED SUB-SKILL: Use subagent-driven-development (recommended) or executing-plans to implement this plan task-by-task. Steps use checkbox (`- [ ]`) syntax for tracking.

**Goal:** Implement a robust order workflow with state transitions (`Created → PaymentPending → Paid → Preparing → OutForDelivery → Delivered`), Saga coordination for payment and inventory reservation, idempotency keys, and inbox/outbox safety using Wolverine.

**Architecture:** We will enhance the `Orders` service and integration layers by incorporating saga orchestration rules, idempotent command handlers, outbox durability, and robust error handling/compensating transactions.

**Tech Stack:** C# .NET 10, ASP.NET Core, Wolverine, EF Core, PostgreSQL, FluentValidation.

**Spec:** User proposal for robust order workflow and saga pattern.

## Global Constraints

- Preserve existing CQRS / Vertical Slice structure.
- Use Wolverine for messaging and Saga orchestration.
- Ensure idempotent message consumption and API requests.

## Review Focus

- Saga compensation correctness (e.g., inventory rollback on payment failure).
- Idempotency guarantees on order creation and payment processing.
- Error handling and outbox configuration.

---

## Tasks

### Task 1: Define Order State Machine & Saga State in Orders Service
- [ ] Create domain state transition enums and methods on `Order` aggregate root.
- [ ] Implement Saga state and orchestration handlers using Wolverine sagas.
- [ ] Add unit tests for state transitions and saga flow.

### Task 2: Implement Idempotency & Inbox/Outbox Durability
- [ ] Add idempotency behavior/middleware for API commands.
- [ ] Configure Wolverine persistent inbox/outbox for reliable messaging.
- [ ] Add tests for duplicate message handling.

### Task 3: End-to-End Integration Tests for Order Journey
- [ ] Create integration test scenarios covering success path and payment failure compensation (saga rollback).
- [ ] Verify database state and message broker interactions using Testcontainers.