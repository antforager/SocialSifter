using Microsoft.Extensions.Logging;
using SocialSifter.Interfaces;
using SocialSifter.Models;

namespace SocialSifter.Destinations;

/// <summary>
/// Discord publisher implementation (stub for now)
/// </summary>
public class DiscordPublisher : IPublishDestination
{
    private readonly ILogger<DiscordPublisher> _logger;

    public string DestinationName => "Discord";

    public DiscordPublisher(ILogger<DiscordPublisher> logger)
    {
        _logger = logger;
    }

    public Task InitializeAsync(CancellationToken cancellationToken = default)
    {
        _logger.LogInformation("Initializing Discord publisher");
        // TODO: Initialize Discord client or webhook
        // Option 1: Use Discord bot API to post messages
        // Option 2: Use webhook URL (simpler, no bot needed)
        return Task.CompletedTask;
    }

    public Task PublishAsync(SocialMessage message, CancellationToken cancellationToken = default)
    {
        _logger.LogInformation(
            "Publishing message from {Platform} by {Author} to Discord",
            message.Platform, message.Author);

        // TODO: Implement Discord publishing
        // - Format message as Discord embed
        // - Include matched keywords
        // - Add link back to original source
        // - Post to configured channel
        // - Handle rate limiting
        // - Retry on failures

        // For now, just log
        _logger.LogDebug("Message content: {Content}", message.Content.Substring(0, Math.Min(100, message.Content.Length)));
        if (message.MatchedKeywords?.Any() == true)
        {
            _logger.LogDebug("Matched keywords: {Keywords}", string.Join(", ", message.MatchedKeywords));
        }

        return Task.CompletedTask;
    }

    public ValueTask DisposeAsync()
    {
        _logger.LogInformation("Disposing Discord publisher");
        // TODO: Cleanup Discord client
        return ValueTask.CompletedTask;
    }
}
