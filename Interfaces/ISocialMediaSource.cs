namespace SocialSifter.Interfaces;

/// <summary>
/// Interface for social media sources that can be monitored for new content
/// </summary>
public interface ISocialMediaSource : IAsyncDisposable
{
    /// <summary>
    /// Platform name (e.g., "Reddit", "Discord", "Twitter")
    /// </summary>
    string PlatformName { get; }

    /// <summary>
    /// Initialize the source (authenticate, connect, etc.)
    /// </summary>
    Task InitializeAsync(CancellationToken cancellationToken = default);

    /// <summary>
    /// Get new messages since last check
    /// </summary>
    Task<IEnumerable<Models.SocialMessage>> GetNewMessagesAsync(CancellationToken cancellationToken = default);
}
