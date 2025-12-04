using System;
using System.Threading.Tasks;

namespace SubscriptionApi.Data;

/// <summary>
/// Defines the contract for accessing subscription data.
/// This abstraction allows swapping out persistence (e.g., from in-memory to EF Core)
/// without changing the calling layer (Program.cs handler).
/// </summary>
public interface ISubscriptionRepository
{
    /// <summary>
    /// Checks the subscription status for a given user ID.
    /// </summary>
    /// <param name="userId">The unique identifier of the user.</param>
    /// <returns>A boolean indicating if the user is currently subscribed.</returns>
    Task<bool> IsUserSubscribedAsync(Guid userId);
}