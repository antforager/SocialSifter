using Microsoft.Extensions.Logging;
using SocialSifter.Interfaces;
using SocialSifter.Models;

namespace SocialSifter.Sources;

/// <summary>
/// Discord source implementation (stub for now)
/// </summary>
public class DiscordSource : ISocialMediaSource
{
    private readonly ILogger<DiscordSource> _logger;

    public string PlatformName => "Discord";

    public DiscordSource(ILogger<DiscordSource> logger)
    {
        _logger = logger;
    }

    public Task InitializeAsync(CancellationToken cancellationToken = default)
    {
        _logger.LogInformation("Initializing Discord source");
        // TODO: Initialize Discord client (Discord.Net library)
        // - Connect to Discord gateway using bot token
        // - Subscribe to message events for configured servers/channels
        // - Set up event handlers
        return Task.CompletedTask;
    }

    public Task<IEnumerable<SocialMessage>> GetNewMessagesAsync(CancellationToken cancellationToken = default)
    {
        _logger.LogDebug("Checking Discord for new messages");

        // TODO: Implement Discord event-driven monitoring
        // Note: Discord works differently - it's event-driven, not polling
        // Consider redesigning interface to support both polling and event-driven sources
        // For now, return messages collected from events since last call

        // Return empty list for now
        return Task.FromResult(Enumerable.Empty<SocialMessage>());
    }

    public ValueTask DisposeAsync()
    {
        _logger.LogInformation("Disposing Discord source");
        // TODO: Cleanup Discord client
        // - Disconnect from gateway
        // - Dispose client
        return ValueTask.CompletedTask;
    }
}
