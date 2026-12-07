using Squirrel.Core.Extensions;
using Squirrel.Core.Messages;

namespace FoodDelivery.Services.Shared.Orders.Orders.Events.Integration.v1;

public record OrderItemV1(long ProductId, string Name, decimal Price, int Quantity);

public record OrderCreatedV1(
    long OrderId,
    long CustomerId,
    IReadOnlyList<OrderItemV1> Items,
    decimal TotalAmount
) : IntegrationEvent
{
    /// <summary>
    /// OrderCreatedV1 with in-line validation.
    /// </summary>
    /// <param name="orderId"></param>
    /// <param name="customerId"></param>
    /// <param name="items"></param>
    /// <param name="totalAmount"></param>
    /// <returns></returns>
    public static OrderCreatedV1 Of(
        long orderId,
        long customerId,
        IReadOnlyList<OrderItemV1> items,
        decimal totalAmount
    )
    {
        orderId.NotBeNegativeOrZero();
        customerId.NotBeNegativeOrZero();
        items.NotBeNull();
        totalAmount.NotBeNegativeOrZero();

        return new OrderCreatedV1(orderId, customerId, items, totalAmount);
    }
}
