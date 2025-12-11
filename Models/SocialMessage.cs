namespace SocialSifter.Models;

/// <summary>
/// Represents a message from a social media platform
/// </summary>
public class SocialMessage
{
    /// <summary>
    /// Unique identifier for this message
    /// </summary>
    public required string Id { get; init; }

    /// <summary>
    /// Platform name (e.g., "Reddit", "Discord")
    /// </summary>
    public required string Platform { get; init; }

    /// <summary>
    /// Message content/text
    /// </summary>
    public required string Content { get; init; }

    /// <summary>
    /// Author username
    /// </summary>
    public required string Author { get; init; }

    /// <summary>
    /// Author unique ID (platform-specific)
    /// </summary>
    public string? AuthorId { get; init; }

    /// <summary>
    /// URL link back to original message
    /// </summary>
    public required string SourceUrl { get; init; }

    /// <summary>
    /// When the message was posted
    /// </summary>
    public required DateTime Timestamp { get; init; }

    /// <summary>
    /// Channel, subreddit, or source location name
    /// </summary>
    public required string ChannelOrSubreddit { get; init; }

    /// <summary>
    /// Platform-specific metadata
    /// </summary>
    public Dictionary<string, object>? Metadata { get; init; }

    /// <summary>
    /// Matched keywords (populated by message processor)
    /// </summary>
    public List<string>? MatchedKeywords { get; set; }
}
