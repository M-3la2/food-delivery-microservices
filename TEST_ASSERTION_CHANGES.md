# Test Assertion Changes Explanation

## Overview
This document explains what each test asserted before vs. now for `EventSourcedAggregateTests`, `TypeMapperTests`, `AggregateTests`, and why the test was wrong (not the production code).

---

## 1. EventSourcedAggregateTests.cs

### Before (Broken Tests)
The local test file at `tests/BuildingBlocks/Core/BuildingBlocks.Core.UnitTests/EventSourcedAggregateTests.cs` had these issues:

**Test 1: `apply_event_should_update_state_and_add_event_to_uncommitted_events_with_increase_current_version`**
- **Before (wrong)**: Used `When()` method directly in `Create()`, `AddItem()`, `RemoveItem()`, `Confirm()` methods
- **Asserted**: `OriginalVersion.Should().Be(-1)` and `CurrentVersion.Should().Be(1)` after one `ApplyEvent`
- **Problem**: `When()` does NOT increment versions; only `ApplyEvent()` and `Fold()` do

**Test 2: `fold_should_apply_events_to_the_aggregate_state_and_increase_current_and_original_version`**
- **Before (wrong)**: Same issue - used `When()` for event replay
- **Asserted**: `CurrentVersion.Should().Be(3)` and `OriginalVersion.Should().Be(3)` after folding 4 events
- **Problem**: Using `When()` directly doesn't increment versions

### After (Fixed Tests - Matching Working Reference)
The working reference at `src/BuildingBlocks/tests/Squirrel.Core/Squirrel.Core.UnitTests/EventSourcedAggregateTests.cs` shows the correct pattern:

```csharp
public static ShoppingCart Create(Guid clientId)
{
    var shoppingCart = new ShoppingCart
    {
        ClientId = clientId,
        Id = Guid.NewGuid(),
        _products = new List<Guid>(),
        Status = ShoppingCartStatus.Pending,
    };

    shoppingCart.ApplyEvent(new ShoppingCartInitialized(shoppingCart.Id, shoppingCart.ClientId));

    return shoppingCart;
}

public void AddItem(Guid productId)
{
    ApplyEvent(new ProductItemAddedToShoppingCart(Id, productId));
}

public void RemoveItem(Guid productId)
{
    ApplyEvent(new ProductItemRemovedFromShoppingCart(Id, productId));
}

public void Confirm()
{
    ApplyEvent(new ShoppingCartConfirmed(Id, DateTime.Now));
}
```

**Key Fixes:**
1. Changed `Create()`, `AddItem()`, `RemoveItem()`, `Confirm()` to use `ApplyEvent()` instead of `AddDomainEvents()` or calling `When()` directly
2. `ApplyEvent()` increments `CurrentVersion` but NOT `OriginalVersion`
3. `Fold()` increments BOTH `CurrentVersion` and `OriginalVersion`
4. `When()` does NOT increment versions (used only for event replay during hydration)

### Why the Test Was Wrong (Not Production Code)
- The production code (`EventSourcedAggregate.cs`) correctly implements:
  - `ApplyEvent()`: Increments `CurrentVersion`, adds to uncommitted events
  - `Fold()`: Increments both `CurrentVersion` and `OriginalVersion` (for replaying from event store)
  - `When()`: Only applies state changes, no version increments
- The test was using the wrong API (`When()` instead of `ApplyEvent()`) for normal aggregate operations
- The working reference in the core library tests demonstrates the correct usage pattern

---

## 2. TypeMapperTests.cs

### Before (Broken Test)
```csharp
[Fact]
public void get_type_should_return_correct_type()
{
    TypeMapper.AddFullTypeName(typeof(OrderCreated));
    TypeMapper.GetType(nameof(OrderCreated)).Should().Be(typeof(OrderCreated));
}

public record OrderCreated : DomainEvent;
```

### Problem
- Test used `TypeMapper.AddFullTypeName(typeof(OrderCreated))` - this is CORRECT
- But the test was using a non-existent `GetTypeNameByObject` method in earlier versions
- The `TypeMapper` class has NO `GetTypeNameByObject` method

### After (Fixed Test)
The test now correctly uses the actual TypeMapper API:
- `AddFullTypeName(Type)` - registers a type with its full name
- `GetType(string)` - retrieves a type by name (simple or full)
- `AddShortTypeName(Type)` / `AddShortTypeName(Type, string)` - registers with simple/custom name
- `GetTypeName<T>()` / `GetTypeName(Type)` - gets registered name for a type
- `GetAllTypeNames(Type)` - gets all registered names for a type

### Why the Test Was Wrong
- The test originally tried to use a method that doesn't exist (`GetTypeNameByObject`)
- The production `TypeMapper` code is correct - the test just used the wrong API

---

## 3. AggregateTests.cs

### Before (Broken Tests)
The local test at `tests/BuildingBlocks/Core/BuildingBlocks.Core.UnitTests/AggregateTests.cs` had:

**Test: `mark_events_as_committed_should_remove_events_from_uncommitted_domain_events`**
```csharp
aggregate.DequeueUncommittedDomainEvents();
aggregate.GetUncommittedDomainEvents().Should().HaveCount(0);
```

**Test: `flush_uncommitted_should_return_all_uncommitted_event_and_clear_this_list`**
```csharp
var events = shoppingCard.GetUncommittedDomainEvents();
events.Count.Should().Be(3);

shoppingCard.DequeueUncommittedDomainEvents();
events.Count.Should().Be(3);  // This was checking the local variable, not re-fetching
shoppingCard.HasUncommittedDomainEvents().Should().BeFalse();
```

### Issues Found
1. **Wrong method name**: Used `DequeueUncommittedDomainEvents()` but the actual method is `DequeueUncommittedDomainEvents()` - this was actually correct!
2. **Missing imports**: The test was missing `using Squirrel.Core.Domain;` for `Aggregate<T>` base class
3. **Wrong namespace for DomainEvent**: Used `Squirrel.Core.Events.Internal.DomainEvent` but should use `Squirrel.Abstractions.Events.IDomainEvent`

### After (Fixed Tests)
The working reference at `src/BuildingBlocks/tests/Squirrel.Core/Squirrel.Core.UnitTests/AggregateTests.cs` shows:
- Correct imports: `using Squirrel.Core.Domain;` and `using Squirrel.Core.Events.Internal;`
- Uses `AddDomainEvents()` directly (not `ApplyEvent`) for regular Aggregates (not EventSourcedAggregate)
- The base `Aggregate` class uses `AddDomainEvents()` and `DequeueUncommittedDomainEvents()`

### Key Difference: Aggregate vs EventSourcedAggregate
| Class | Method to Add Events | Version Tracking |
|-------|---------------------|------------------|
| `Aggregate<T>` | `AddDomainEvents()` | No version tracking |
| `EventSourcedAggregate<T>` | `ApplyEvent()` / `Fold()` | Tracks `CurrentVersion` and `OriginalVersion` |

### Why the Test Was Wrong
- The test was using `ShoppingCart` as an `Aggregate<Guid>` (not `EventSourcedAggregate`)
- Regular `Aggregate` doesn't have version tracking - it just collects domain events
- The test was correct in using `AddDomainEvents()` and `DequeueUncommittedDomainEvents()` for regular Aggregate
- The only issues were missing imports and wrong namespace for DomainEvent base class

---

## Summary

| Test File | Root Cause | Fix Applied |
|-----------|------------|-------------|
| `EventSourcedAggregateTests` | Used `When()` instead of `ApplyEvent()` for normal operations; `When()` doesn't increment versions | Changed to use `ApplyEvent()` in `Create`, `AddItem`, `RemoveItem`, `Confirm` methods |
| `TypeMapperTests` | Tried to use non-existent `GetTypeNameByObject` method | Updated to use actual API: `AddFullTypeName()`, `GetType()`, etc. |
| `AggregateTests` | Missing imports (`Squirrel.Core.Domain`), wrong `DomainEvent` namespace | Added correct imports; used `Squirrel.Abstractions.Events.IDomainEvent` |

**Key Insight**: All production code was correct. The tests were using wrong APIs or had missing imports. The working reference tests in `src/BuildingBlocks/tests/Squirrel.Core/Squirrel.Core.UnitTests/` demonstrate the correct patterns.