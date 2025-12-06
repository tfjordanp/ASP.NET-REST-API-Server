using Microsoft.AspNetCore.Mvc;
using SubscriptionApi.Contracts;
using SubscriptionApi.Data;

namespace SubscriptionApi;

/// <summary>
/// Contains all endpoint definitions and their corresponding handler logic 
/// for the Subscription API feature.
/// </summary>
public static class SubscriptionEndpoints
{
    /// <summary>
    /// Extension method to wire up all subscription-related endpoints on the WebApplication.
    /// </summary>
    public static WebApplication MapSubscriptionEndpoints(this WebApplication app)
    {
        app.MapGet("/users/{userId:guid}/subscription-status", GetSubscriptionStatusHandler)
            .WithName("GetSubscriptionStatus")
            .WithOpenApi();

        return app;
    }

    // --- Endpoint Handler (Controller Logic) ---

    /// <summary>
    /// Dedicated handler method for the endpoint, acting as the "controller" logic.
    /// </summary>
    /// <param name="userId">The GUID extracted from the route.</param>
    /// <param name="repository">The ISubscriptionRepository resolved via DI.</param>
    /// <returns>The subscription status response or a bad request error.</returns>
    private static async Task<IResult> GetSubscriptionStatusHandler(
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
}