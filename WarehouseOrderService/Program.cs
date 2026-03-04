using Warehouse.OrderService.Application.Abstractions;
using Warehouse.OrderService.Application.CQRS.Handlers;
using Warehouse.OrderService.Application.CQRS.Commands;
using Warehouse.OrderService.Application.CQRS.Queries;
using Warehouse.OrderService.Application.Saga;
using Warehouse.OrderService.Domain.Common;
using Warehouse.OrderService.Infrastructure.Repositories;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddOpenApi();

// Repository
builder.Services.AddSingleton<IOrderRepository, InMemoryOrderRepository>();

// Handlers (CQRS)
builder.Services.AddScoped<CreateOrderHandler>();
builder.Services.AddScoped<GetOrderByIdHandler>();

// Saga
builder.Services.AddScoped<OrderCreationSaga>();

var app = builder.Build();

if (app.Environment.IsDevelopment())
    app.MapOpenApi();

// Create Order (via Saga)
app.MapPost("/orders", async (CreateOrderCommand cmd, OrderCreationSaga saga, CancellationToken ct) =>
{
    try
    {
        var id = await saga.StartAsync(cmd, ct);
        return Results.Created($"/orders/{id}", new { orderId = id });
    }
    catch (DomainException ex)
    {
        return Results.BadRequest(new { error = "validation_failed", message = ex.Message });
    }
});

// Get Order
app.MapGet("/orders/{id:guid}", async (Guid id, GetOrderByIdHandler handler, CancellationToken ct) =>
{
    var result = await handler.Handle(new GetOrderByIdQuery(id), ct);
    return result is null ? Results.NotFound() : Results.Ok(result);
});

app.Run();