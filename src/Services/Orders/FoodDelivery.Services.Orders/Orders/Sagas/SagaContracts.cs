// Saga contracts are now defined in FoodDelivery.Services.Shared.Orders.Orders.Commands.v1 and Events.v1
// This file is kept for backward compatibility - consumers should use the shared contracts directly

using FoodDelivery.Services.Shared.Orders.Orders.Commands.v1;
using FoodDelivery.Services.Shared.Orders.Orders.Events.v1;

namespace FoodDelivery.Services.Orders.Orders.Sagas;

// Type aliases for backward compatibility with existing code
// These reference the shared saga contracts
using AuthorizePayment = FoodDelivery.Services.Shared.Orders.Orders.Commands.v1.AuthorizePayment;
using PrepareOrder = FoodDelivery.Services.Shared.Orders.Orders.Commands.v1.PrepareOrder;
using DeliverOrder = FoodDelivery.Services.Shared.Orders.Orders.Commands.v1.DeliverOrder;
using RefundPayment = FoodDelivery.Services.Shared.Orders.Orders.Commands.v1.RefundPayment;
using ReleaseStock = FoodDelivery.Services.Shared.Orders.Orders.Commands.v1.ReleaseStock;
using PaymentAuthorized = FoodDelivery.Services.Shared.Orders.Orders.Events.v1.PaymentAuthorized;
using PaymentFailed = FoodDelivery.Services.Shared.Orders.Orders.Events.v1.PaymentFailed;
using PreparationFinished = FoodDelivery.Services.Shared.Orders.Orders.Events.v1.PreparationFinished;
using PreparationFailed = FoodDelivery.Services.Shared.Orders.Orders.Events.v1.PreparationFailed;
using OrderDelivered = FoodDelivery.Services.Shared.Orders.Orders.Events.v1.OrderDelivered;