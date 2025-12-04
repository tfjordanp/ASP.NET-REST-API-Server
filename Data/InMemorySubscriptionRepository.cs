using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace SubscriptionApi.Data;

/// <summary>
/// Mock implementation of the ISubscriptionRepository using an in-memory dictionary.
/// This stands in for a future EF Core implementation (the data access module).
/// </summary>
public class InMemorySubscriptionRepository : ISubscriptionRepository
{
    // Mock Data: Predefined subscription states for testing.
    private static readonly Dictionary<Guid, bool> _subscriptionData = new()
    {
        // Example Subscribed User: a1...
        { new Guid("a1a1a1a1-a1a1-a1a1-a1a1-a1a1a1a1a1a1"), true },  
        // Example Unsubscribed User: b2...
        { new Guid("b2b2b2b2-b2b2-b2b2-b2b2-b2b2b2b2b2b2"), false } 
    };

    /// <summary>
    /// Checks the mock subscription status.
    /// It first checks the predefined dictionary, then uses a simple rule for unknown users.
    /// </summary>
    public Task<bool> IsUserSubscribedAsync(Guid userId)
    {
        if (_subscriptionData.TryGetValue(userId, out bool isSubscribed))
        {
            return Task.FromResult(isSubscribed);
        }
        
        // Mock default logic for unknown users: subscribed if the ID ends with '1'
        var isSubscribedRandom = userId.ToString().EndsWith('1');

        return Task.FromResult(isSubscribedRandom);
    }
}