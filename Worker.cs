using SocialSifter.Interfaces;
using SocialSifter.Services;

namespace SocialSifter;

public class Worker : BackgroundService
{
    private readonly ILogger<Worker> _logger;
    private readonly IEnumerable<ISocialMediaSource> _sources;
    private readonly IEnumerable<IPublishDestination> _destinations;
    private readonly MessageProcessor _messageProcessor;

    public Worker(
        ILogger<Worker> logger,
        IEnumerable<ISocialMediaSource> sources,
        IEnumerable<IPublishDestination> destinations,
        MessageProcessor messageProcessor)
    {
        _logger = logger;
        _sources = sources;
        _destinations = destinations;
        _messageProcessor = messageProcessor;
    }

    public override async Task StartAsync(CancellationToken cancellationToken)
    {
        _logger.LogInformation("SocialSifter starting...");

        // Initialize all sources
        foreach (var source in _sources)
        {
            try
            {
                await source.InitializeAsync(cancellationToken);
                _logger.LogInformation("Initialized source: {Platform}", source.PlatformName);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Failed to initialize source: {Platform}", source.PlatformName);
            }
        }

        // Initialize all destinations
        foreach (var destination in _destinations)
        {
            try
            {
                await destination.InitializeAsync(cancellationToken);
                _logger.LogInformation("Initialized destination: {Destination}", destination.DestinationName);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Failed to initialize destination: {Destination}", destination.DestinationName);
            }
        }

        await base.StartAsync(cancellationToken);
    }

    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        _logger.LogInformation("SocialSifter monitoring started");

        while (!stoppingToken.IsCancellationRequested)
        {
            try
            {
                // Check all sources for new messages
                foreach (var source in _sources)
                {
                    try
                    {
                        var messages = await source.GetNewMessagesAsync(stoppingToken);
                        var messageList = messages.ToList();

                        if (messageList.Any())
                        {
                            _logger.LogInformation(
                                "Retrieved {Count} message(s) from {Platform}",
                                messageList.Count, source.PlatformName);

                            // Filter messages based on keywords
                            var matchedMessages = _messageProcessor.FilterMessages(messageList);
                            var matchedList = matchedMessages.ToList();

                            if (matchedList.Any())
                            {
                                _logger.LogInformation(
                                    "{Count} message(s) matched keywords from {Platform}",
                                    matchedList.Count, source.PlatformName);

                                // Publish to all destinations
                                foreach (var destination in _destinations)
                                {
                                    foreach (var message in matchedList)
                                    {
                                        try
                                        {
                                            await destination.PublishAsync(message, stoppingToken);
                                        }
                                        catch (Exception ex)
                                        {
                                            _logger.LogError(ex,
                                                "Failed to publish message to {Destination}",
                                                destination.DestinationName);
                                        }
                                    }
                                }
                            }
                        }
                    }
                    catch (Exception ex)
                    {
                        _logger.LogError(ex, "Error checking source: {Platform}", source.PlatformName);
                    }
                }

                // Wait before next check (TODO: make configurable per source)
                await Task.Delay(TimeSpan.FromSeconds(3), stoppingToken);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error in main loop");
                await Task.Delay(TimeSpan.FromSeconds(10), stoppingToken);
            }
        }
    }

    public override async Task StopAsync(CancellationToken cancellationToken)
    {
        _logger.LogInformation("SocialSifter stopping...");

        // Dispose sources
        foreach (var source in _sources)
        {
            try
            {
                await source.DisposeAsync();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error disposing source: {Platform}", source.PlatformName);
            }
        }

        // Dispose destinations
        foreach (var destination in _destinations)
        {
            try
            {
                await destination.DisposeAsync();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error disposing destination: {Destination}", destination.DestinationName);
            }
        }

        await base.StopAsync(cancellationToken);
    }
}
