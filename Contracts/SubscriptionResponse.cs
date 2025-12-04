namespace SubscriptionApi.Contracts;

/// <summary>
/// Defines the response structure for a subscription status query.
/// Using a record for concise, immutable data transfer object (DTO).
/// </summary>
public record SubscriptionResponse(
    Guid UserId,
    bool IsSubscribed
);