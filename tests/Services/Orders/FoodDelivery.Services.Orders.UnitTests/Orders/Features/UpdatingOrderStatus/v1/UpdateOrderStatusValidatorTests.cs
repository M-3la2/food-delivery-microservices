using FluentAssertions;
using FoodDelivery.Services.Orders.Orders.Features.UpdatingOrderStatus.v1;
using FluentValidation.TestHelper;
using Tests.Shared.XunitCategories;

namespace FoodDelivery.Services.Orders.UnitTests.Orders.Features.UpdatingOrderStatus.v1;

[CategoryTrait(TestCategory.Unit)]
public class UpdateOrderStatusValidatorTests
{
    private readonly UpdateOrderStatusValidator _validator = new();

    [Fact]
    public void should_pass_validation_with_valid_command()
    {
        // Arrange
        var command = new UpdateOrderStatus(
            OrderId: 123,
            NewStatus: OrderStatus.Paid);

        // Act
        var result = _validator.TestValidate(command);

        // Assert
        result.ShouldNotHaveAnyValidationErrors();
    }

    [Fact]
    public void should_fail_validation_when_order_id_is_zero()
    {
        // Arrange
        var command = new UpdateOrderStatus(
            OrderId: 0,
            NewStatus: OrderStatus.Paid);

        // Act
        var result = _validator.TestValidate(command);

        // Assert
        result.ShouldHaveValidationErrorFor(x => x.OrderId)
            .WithErrorMessage("OrderId must be greater than 0");
    }

    [Fact]
    public void should_fail_validation_when_order_id_is_negative()
    {
        // Arrange
        var command = new UpdateOrderStatus(
            OrderId: -1,
            NewStatus: OrderStatus.Paid);

        // Act
        var result = _validator.TestValidate(command);

        // Assert
        result.ShouldHaveValidationErrorFor(x => x.OrderId)
            .WithErrorMessage("OrderId must be greater than 0");
    }

    [Fact]
    public void should_fail_validation_when_new_status_is_invalid()
    {
        // Arrange
        var command = new UpdateOrderStatus(
            OrderId: 123,
            NewStatus: (OrderStatus)999);

        // Act
        var result = _validator.TestValidate(command);

        // Assert
        result.ShouldHaveValidationErrorFor(x => x.NewStatus)
            .WithErrorMessage("NewStatus must be a valid order status");
    }

    [Theory]
    [InlineData(123, OrderStatus.Created)]
    [InlineData(123, OrderStatus.PaymentPending)]
    [InlineData(123, OrderStatus.Paid)]
    [InlineData(123, OrderStatus.Preparing)]
    [InlineData(123, OrderStatus.OutForDelivery)]
    [InlineData(123, OrderStatus.Delivered)]
    [InlineData(123, OrderStatus.Cancelled)]
    [InlineData(123, OrderStatus.Refunded)]
    public void should_pass_validation_for_all_valid_statuses(long orderId, OrderStatus status)
    {
        // Arrange
        var command = new UpdateOrderStatus(
            OrderId: orderId,
            NewStatus: status);

        // Act
        var result = _validator.TestValidate(command);

        // Assert
        result.ShouldNotHaveAnyValidationErrors();
    }
}