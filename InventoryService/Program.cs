var builder = WebApplication.CreateBuilder(args);

builder.Services.AddOpenApi();
builder.Services.AddHealthChecks();

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

app.MapHealthChecks("/health");

// Demo reserve endpoint
app.MapPost("/inventory/reserve", (ReserveRequest req) =>
{
    if (string.IsNullOrWhiteSpace(req.Sku)) return Results.BadRequest("Sku is required.");
    if (req.Quantity <= 0) return Results.BadRequest("Quantity must be > 0.");

    // pretend we reserved successfully
    return Results.Ok(new { reserved = true, req.Sku, req.Quantity });
});

app.Run();

public sealed record ReserveRequest(string Sku, int Quantity);