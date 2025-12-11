namespace SocialSifter.Interfaces;

/// <summary>
/// Interface for destinations where filtered messages can be published
/// </summary>
public interface IPublishDestination : IAsyncDisposable
{
    /// <summary>
    /// Destination name (e.g., "Discord", "Email", "Webhook")
    /// </summary>
    string DestinationName { get; }

    /// <summary>
    /// Initialize the destination (authenticate, connect, etc.)
    /// </summary>
    Task InitializeAsync(CancellationToken cancellationToken = default);

    /// <summary>
    /// Publish a message to this destination
    /// </summary>
    Task PublishAsync(Models.SocialMessage message, CancellationToken cancellationToken = default);
}
