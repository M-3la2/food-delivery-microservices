using FluentAssertions;
using FoodDelivery.Services.Orders.Orders.Features.CreatingOrder.v1;
using FluentValidation.TestHelper;
using Tests.Shared.XunitCategories;

namespace FoodDelivery.Services.Orders.UnitTests.Orders.Features.CreatingOrder.v1;

[CategoryTrait(TestCategory.Unit)]
public class CreateOrderValidatorTests
{
    private readonly CreateOrderValidator _validator = new();

    [Fact]
    public void should_pass_validation_with_valid_command()
    {
        // Arrange
        var command = new CreateOrder(
            CustomerId: 123,
            Products: new List<CreateOrderProductDto>
            {
                new(1, "Pizza", 25.00m, 2),
                new(2, "Burger", 15.00m, 1)
            });

        // Act
        var result = _validator.TestValidate(command);

        // Assert
        result.ShouldNotHaveAnyValidationErrors();
    }

    [Fact]
    public void should_fail_validation_when_customer_id_is_zero()
    {
        // Arrange
        var command = new CreateOrder(
            CustomerId: 0,
            Products: new List<CreateOrderProductDto>
            {
                new(1, "Pizza", 25.00m, 2)
            });

        // Act
        var result = _validator.TestValidate(command);

        // Assert
        result.ShouldHaveValidationErrorFor(x => x.CustomerId)
            .WithErrorMessage("CustomerId must be greater than 0");
    }

    [Fact]
    public void should_fail_validation_when_customer_id_is_negative()
    {
        // Arrange
        var command = new CreateOrder(
            CustomerId: -1,
            Products: new List<CreateOrderProductDto>
            {
                new(1, "Pizza", 25.00m, 2)
            });

        // Act
        var result = _validator.TestValidate(command);

        // Assert
        result.ShouldHaveValidationErrorFor(x => x.CustomerId)
            .WithErrorMessage("CustomerId must be greater than 0");
    }

    [Fact]
    public void should_fail_validation_when_products_is_empty()
    {
        // Arrange
        var command = new CreateOrder(
            CustomerId: 123,
            Products: new List<CreateOrderProductDto>());

        // Act
        var result = _validator.TestValidate(command);

        // Assert
        result.ShouldHaveValidationErrorFor(x => x.Products)
            .WithErrorMessage("At least one product is required");
    }

    [Fact]
    public void should_fail_validation_when_products_is_null()
    {
        // Arrange
        var command = new CreateOrder(
            CustomerId: 123,
            Products: null!);

        // Act
        var result = _validator.TestValidate(command);

        // Assert
        result.ShouldHaveValidationErrorFor(x => x.Products);
    }

    [Fact]
    public void should_fail_validation_when_product_id_is_zero()
    {
        // Arrange
        var command = new CreateOrder(
            CustomerId: 123,
            Products: new List<CreateOrderProductDto>
            {
                new(0, "Pizza", 25.00m, 2)
            });

        // Act
        var result = _validator.TestValidate(command);

        // Assert
        result.ShouldHaveValidationErrorFor("Products[0].ProductId")
            .WithErrorMessage("ProductId must be greater than 0");
    }

    [Fact]
    public void should_fail_validation_when_product_id_is_negative()
    {
        // Arrange
        var command = new CreateOrder(
            CustomerId: 123,
            Products: new List<CreateOrderProductDto>
            {
                new(-1, "Pizza", 25.00m, 2)
            });

        // Act
        var result = _validator.TestValidate(command);

        // Assert
        result.ShouldHaveValidationErrorFor("Products[0].ProductId")
            .WithErrorMessage("ProductId must be greater than 0");
    }

    [Fact]
    public void should_fail_validation_when_product_name_is_empty()
    {
        // Arrange
        var command = new CreateOrder(
            CustomerId: 123,
            Products: new List<CreateOrderProductDto>
            {
                new(1, "", 25.00m, 2)
            });

        // Act
        var result = _validator.TestValidate(command);

        // Assert
        result.ShouldHaveValidationErrorFor("Products[0].Name")
            .WithErrorMessage("Product name is required");
    }

    [Fact]
    public void should_fail_validation_when_product_name_is_whitespace()
    {
        // Arrange
        var command = new CreateOrder(
            CustomerId: 123,
            Products: new List<CreateOrderProductDto>
            {
                new(1, "   ", 25.00m, 2)
            });

        // Act
        var result = _validator.TestValidate(command);

        // Assert
        result.ShouldHaveValidationErrorFor("Products[0].Name")
            .WithErrorMessage("Product name is required");
    }

    [Fact]
    public void should_fail_validation_when_price_is_zero()
    {
        // Arrange
        var command = new CreateOrder(
            CustomerId: 123,
            Products: new List<CreateOrderProductDto>
            {
                new(1, "Pizza", 0, 2)
            });

        // Act
        var result = _validator.TestValidate(command);

        // Assert
        result.ShouldHaveValidationErrorFor("Products[0].Price")
            .WithErrorMessage("Price must be greater than 0");
    }

    [Fact]
    public void should_fail_validation_when_price_is_negative()
    {
        // Arrange
        var command = new CreateOrder(
            CustomerId: 123,
            Products: new List<CreateOrderProductDto>
            {
                new(1, "Pizza", -5.00m, 2)
            });

        // Act
        var result = _validator.TestValidate(command);

        // Assert
        result.ShouldHaveValidationErrorFor("Products[0].Price")
            .WithErrorMessage("Price must be greater than 0");
    }

    [Fact]
    public void should_fail_validation_when_quantity_is_zero()
    {
        // Arrange
        var command = new CreateOrder(
            CustomerId: 123,
            Products: new List<CreateOrderProductDto>
            {
                new(1, "Pizza", 25.00m, 0)
            });

        // Act
        var result = _validator.TestValidate(command);

        // Assert
        result.ShouldHaveValidationErrorFor("Products[0].Quantity")
            .WithErrorMessage("Quantity must be greater than 0");
    }

    [Fact]
    public void should_fail_validation_when_quantity_is_negative()
    {
        // Arrange
        var command = new CreateOrder(
            CustomerId: 123,
            Products: new List<CreateOrderProductDto>
            {
                new(1, "Pizza", 25.00m, -1)
            });

        // Act
        var result = _validator.TestValidate(command);

        // Assert
        result.ShouldHaveValidationErrorFor("Products[0].Quantity")
            .WithErrorMessage("Quantity must be greater than 0");
    }

    [Fact]
    public void should_validate_each_product_independently()
    {
        // Arrange
        var command = new CreateOrder(
            CustomerId: 123,
            Products: new List<CreateOrderProductDto>
            {
                new(1, "Valid Product", 25.00m, 2),
                new(0, "Invalid ProductId", 15.00m, 1),
                new(3, "", 10.00m, 3)
            });

        // Act
        var result = _validator.TestValidate(command);

        // Assert
        result.ShouldHaveValidationErrorFor("Products[1].ProductId")
            .WithErrorMessage("ProductId must be greater than 0");
        result.ShouldHaveValidationErrorFor("Products[2].Name")
            .WithErrorMessage("Product name is required");
        result.ShouldNotHaveValidationErrorFor("Products[0].ProductId");
        result.ShouldNotHaveValidationErrorFor("Products[0].Name");
    }
}