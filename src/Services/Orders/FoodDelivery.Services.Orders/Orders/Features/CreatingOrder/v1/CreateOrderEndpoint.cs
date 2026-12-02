using FoodDelivery.Services.Orders.Orders.Features.CreatingOrder.v1;
using Humanizer;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc;
using Squirrel.Abstractions.Commands;
using Squirrel.Abstractions.Web.MinimalApi;
using Squirrel.Web.ProblemDetail.HttpResults;

namespace FoodDelivery.Services.Orders.Orders.Features.CreatingOrder.v1;

internal class CreateOrderEndpoint
    : ICommandMinimalEndpoint<
        CreateOrderRequest,
        CreateOrderRequestParameters,
        CreatedAtRoute<CreateOrderResponse>,
        UnAuthorizedHttpProblemResult,
        ValidationProblem
    >
{
    public string GroupName => OrdersConfigurations.Tag;
    public string PrefixRoute => OrdersConfigurations.OrdersPrefixUri;
    public double Version => 1.0;

    public RouteHandlerBuilder MapEndpoint(IEndpointRouteBuilder builder)
    {
        return builder
            .MapPost("/", HandleAsync)
            //.RequireAuthorization()
            .WithName(nameof(CreateOrder))
            .WithDisplayName(nameof(CreateOrder).Humanize())
            .WithSummary(nameof(CreateOrder).Humanize())
            .WithDescription(nameof(CreateOrder).Humanize());
        // .Produces<CreateOrderRequest>("Order created successfully.", StatusCodes.Status201Created)
        // .ProducesValidationProblem(StatusCodes.Status400BadRequest)
        // .ProducesProblem("UnAuthorized request.", StatusCodes.Status401Unauthorized)
    }

    public async Task<
        Results<CreatedAtRoute<CreateOrderResponse>, UnAuthorizedHttpProblemResult, ValidationProblem>
    > HandleAsync([AsParameters] CreateOrderRequestParameters requestParameters)
    {
        var (request, context, commandBus, cancellationToken) = requestParameters;

        var products = request.Products
            .Select(p => new CreateOrderProductDto(p.ProductId, p.Name, p.Price, p.Quantity))
            .ToList();

        var command = CreateOrder.Of(request.CustomerId, products);

        var result = await commandBus.SendAsync(command, cancellationToken);

        // https://learn.microsoft.com/en-us/aspnet/core/fundamentals/minimal-apis/responses
        // https://learn.microsoft.com/en-us/aspnet/core/fundamentals/minimal-apis/openapi?view=aspnetcore-7.0#multiple-response-types
        return TypedResults.CreatedAtRoute(
            new CreateOrderResponse(result.OrderId),
            nameof(GetOrderById),
            new { orderId = result.OrderId }
        );
    }
}

// https://learn.microsoft.com/en-us/aspnet/core/fundamentals/minimal-apis/parameter-binding#parameter-binding-for-argument-lists-with-asparameters
// https://learn.microsoft.com/en-us/aspnet/core/fundamentals/minimal-apis/parameter-binding#binding-precedence
internal record CreateOrderRequestParameters(
    [FromBody] CreateOrderRequest Request,
    HttpContext HttpContext,
    ICommandBus CommandBus,
    CancellationToken CancellationToken
) : IHttpCommand<CreateOrderRequest>;

internal record CreateOrderRequest(long CustomerId, List<CreateOrderProductRequest> Products);

internal record CreateOrderProductRequest(long ProductId, string Name, decimal Price, int Quantity);

public record CreateOrderResponse(long OrderId);

// Placeholder for GetOrderById endpoint - to be implemented
internal static class GetOrderById
{
}