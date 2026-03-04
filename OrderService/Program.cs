var builder = WebApplication.CreateBuilder(args);

builder.Services.AddOpenApi();
builder.Services.AddHealthChecks();

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

app.MapHealthChecks("/health");

// Simple in-memory demo store
var orders = new List<object>();

app.MapPost("/orders", (CreateOrderRequest req) =>
{
    // Very basic validation (domain validation can go in Domain layer later)
    if (req.CustomerId == Guid.Empty) return Results.BadRequest("CustomerId is required.");
    if (req.Lines is null || req.Lines.Count == 0) return Results.BadRequest("At least one line required.");

    var orderId = Guid.NewGuid();
    orders.Add(new { orderId, req.CustomerId, req.Lines });

    return Results.Created($"/orders/{orderId}", new { orderId });
});

app.MapGet("/orders/{id:guid}", (Guid id) =>
{
    // Demo only
    return Results.Ok(new { id, status = "Created" });
});

app.Run();

public sealed record CreateOrderRequest(Guid CustomerId, List<CreateOrderLineRequest> Lines);
public sealed record CreateOrderLineRequest(string Sku, int Quantity);