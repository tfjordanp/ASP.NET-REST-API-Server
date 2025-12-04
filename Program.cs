using Microsoft.AspNetCore.Mvc;
using SubscriptionApi.Contracts;
using SubscriptionApi.Data;

var builder = WebApplication.CreateBuilder(args);

// --- 1. Dependency Injection Configuration ---

// Data (Infrastructure Layer)
// Register the concrete mock implementation against the interface (DIP).
builder.Services.AddSingleton<ISubscriptionRepository, InMemorySubscriptionRepository>();

// Other services (Swagger for API documentation)
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var app = builder.Build();

// --- 2. Middleware Configuration ---

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();

// --- 3. Endpoint Definition and Delegation (Router Definition) ---

// This defines the route and delegates the logic to the static handler function.
// This design avoids the "fat lambda" anti-pattern.
app.MapGet("/users/{userId:guid}/subscription-status", GetSubscriptionStatusHandler)
    .WithName("GetSubscriptionStatus")
    .WithOpenApi();


app.Run();

// --- 4. Endpoint Handler (Express Route Callback Function) ---

/// <summary>
/// Dedicated handler method for the endpoint. This acts as the "controller" 
/// or "route callback" logic, directly utilizing the injected data access contract.
/// </summary>
/// <param name="userId">The GUID extracted from the route.</param>
/// <param name="repository">The ISubscriptionRepository resolved via DI.</param>
/// <returns>The subscription status response or a bad request error.</returns>
static async Task<IResult> GetSubscriptionStatusHandler(
    [FromRoute] Guid userId, 
    ISubscriptionRepository repository)
{
    // Basic validation
    if (userId == Guid.Empty)
    {
        return Results.BadRequest(new { message = "Invalid user ID provided." });
    }
    
    // Core Logic: Direct access to the repository (data access module)
    bool isSubscribed = await repository.IsUserSubscribedAsync(userId);
    
    // Mapping / Output: Building the DTO
    var response = new SubscriptionResponse(userId, isSubscribed);
    
    return Results.Ok(response);
}