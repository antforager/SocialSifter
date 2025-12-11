# SocialSifter Design Document

## Project Overview

**Purpose:** Monitor multiple social media platforms (Reddit, Discord, etc.) for specific keywords and automatically publish matching content to configured destinations (Discord, email, webhooks, etc.).

**Goals:**
- Provide a unified interface for monitoring different social media sources
- Provide a unified interface for publishing to different destinations
- Enable easy addition of new social media platforms and publish destinations
- Filter content based on configurable keywords
- Deliver notifications in real-time
- Run as a cross-platform background service

## Architecture

### High-Level Design

```
┌─────────────────────────────────────────────────────────────────┐
│                    SocialSifter Service                          │
│                                                                  │
│  ┌──────────────────────────────────────────────────────┐      │
│  │         Source Manager                                │      │
│  │  ┌──────────────┐  ┌──────────────┐                 │      │
│  │  │ RedditSource │  │ DiscordSource│  [Future...]    │      │
│  │  └──────────────┘  └──────────────┘                 │      │
│  │         ↓                  ↓                          │      │
│  │    ISocialMediaSource Interface                      │      │
│  └──────────────────────────────────────────────────────┘      │
│                         ↓                                       │
│  ┌──────────────────────────────────────────────────────┐      │
│  │         Message Processor                             │      │
│  │  - Keyword matching                                  │      │
│  │  - Deduplication                                     │      │
│  │  - Filtering logic                                   │      │
│  └──────────────────────────────────────────────────────┘      │
│                         ↓                                       │
│  ┌──────────────────────────────────────────────────────┐      │
│  │         Publish Manager                               │      │
│  │  ┌─────────────────┐  ┌──────────────┐              │      │
│  │  │DiscordPublisher │  │ EmailPublisher│ [Future...] │      │
│  │  └─────────────────┘  └──────────────┘              │      │
│  │         ↓                     ↓                       │      │
│  │    IPublishDestination Interface                     │      │
│  └──────────────────────────────────────────────────────┘      │
└─────────────────────────────────────────────────────────────────┘
```

### Component Design

#### 1. ISocialMediaSource Interface

```csharp
public interface ISocialMediaSource
{
    /// <summary>
    /// Platform name (e.g., "Reddit", "Discord")
    /// </summary>
    string PlatformName { get; }

    /// <summary>
    /// Initialize the source (authenticate, connect, etc.)
    /// </summary>
    Task InitializeAsync(CancellationToken cancellationToken = default);

    /// <summary>
    /// Get new messages since last check
    /// </summary>
    Task<IEnumerable<SocialMessage>> GetNewMessagesAsync(CancellationToken cancellationToken = default);

    /// <summary>
    /// Cleanup resources
    /// </summary>
    Task DisposeAsync();
}
```

#### 2. SocialMessage Model

```csharp
public class SocialMessage
{
    public string Id { get; set; }              // Unique identifier
    public string Platform { get; set; }         // "Reddit", "Discord", etc.
    public string Content { get; set; }          // Message/post content
    public string Author { get; set; }           // Author username
    public string AuthorId { get; set; }         // Author unique ID
    public string SourceUrl { get; set; }        // Link back to original
    public DateTime Timestamp { get; set; }      // When posted
    public string ChannelOrSubreddit { get; set; } // Where it was posted
    public Dictionary<string, object> Metadata { get; set; } // Platform-specific data
}
```

#### 3. IPublishDestination Interface

```csharp
public interface IPublishDestination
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
    Task PublishAsync(SocialMessage message, CancellationToken cancellationToken = default);

    /// <summary>
    /// Cleanup resources
    /// </summary>
    Task DisposeAsync();
}
```

#### 4. Source Implementations

##### RedditSource
- **Polling-based:** Check every 3 seconds
- **API:** Use Reddit API (PRAW equivalent in C#)
- **Monitored:** Configured subreddits and/or users
- **Returns:** New posts and comments since last check

##### DiscordSource
- **Event-driven:** Real-time via websocket (Discord.Net library)
- **Monitored:** Configured servers and channels
- **Returns:** New messages as they arrive

##### Future Sources
- Twitter/X
- Mastodon
- Bluesky
- RSS feeds
- etc.

#### 5. Publish Destination Implementations

##### DiscordPublisher
- **Method:** Discord bot API (Discord.Net library)
- **Configuration:** Bot token, destination server/channel
- **Features:**
  - Formatted embeds with rich information
  - Link back to original content
  - Rate limiting handling
  - Retry on failures

**Message Format:**
```
🔔 New match from {Platform}

Author: {Author}
Source: {ChannelOrSubreddit}
Content: {Content}

Link: {SourceUrl}
```

##### Future Destinations
- Email (SMTP)
- Slack
- Microsoft Teams
- Generic webhooks
- SMS (Twilio, etc.)
- Database logging
- File output

#### 6. Message Processor

**Responsibilities:**
- Apply keyword filtering
- Deduplicate messages (track processed IDs)
- Apply any additional filtering rules
- Pass matches to all configured publish destinations

**Keyword Matching:**
- Case-insensitive by default (configurable)
- Support for exact match, contains, or regex
- Multiple keywords (OR logic)
- Exclusion keywords (NOT logic)

## Processing Flow

```
1. Service starts
   ↓
2. Initialize all configured sources (Reddit, Discord, etc.)
   ↓
3. Initialize all configured publish destinations (Discord, Email, etc.)
   ↓
4. For each source (continuously):
   ├─ RedditSource: Poll every 3 seconds
   └─ DiscordSource: Listen for events (real-time)
   ↓
5. New messages → Message Processor
   ↓
6. Apply keyword filters
   ↓
7. Matches? → Publish Manager → Publish to all configured destinations
   ↓
8. Log processed message IDs (prevent duplicates)
   ↓
9. Repeat from step 4
```

## Configuration

### User Secrets Structure

```json
{
  "Sources": {
    "Discord": {
      "BotToken": "your-source-bot-token"
    },
    "Reddit": {
      "ClientId": "your-client-id",
      "ClientSecret": "your-client-secret",
      "Username": "your-username",
      "Password": "your-password"
    }
  },
  "Destinations": {
    "Discord": {
      "BotToken": "your-destination-bot-token"
    },
    "Email": {
      "SmtpHost": "smtp.example.com",
      "SmtpPort": 587,
      "Username": "your-email@example.com",
      "Password": "your-email-password"
    }
  }
}
```

### appsettings.json Structure

```json
{
  "SocialSifter": {
    "Sources": {
      "Reddit": {
        "Enabled": true,
        "PollIntervalSeconds": 3,
        "Subreddits": ["subreddit1", "subreddit2"],
        "Users": ["user1", "user2"]
      },
      "Discord": {
        "Enabled": true,
        "MonitoredServers": [
          {
            "ServerId": "123456789",
            "ChannelIds": ["111", "222"]
          }
        ]
      }
    },
    "Destinations": {
      "Discord": {
        "Enabled": true,
        "ServerId": "987654321",
        "ChannelId": "111222333"
      },
      "Email": {
        "Enabled": false,
        "To": ["recipient@example.com"],
        "From": "socialsifter@example.com"
      }
    },
    "Keywords": [
      "keyword1",
      "keyword2",
      "phrase to match"
    ],
    "ExcludeKeywords": [
      "spam",
      "ignore this"
    ],
    "KeywordMatchMode": "Contains", // "Exact", "Contains", "Regex"
    "CaseSensitive": false
  },
  "Serilog": {
    "MinimumLevel": "Information"
  }
}
```

## Security Considerations

### Credential Management
- **Development:** .NET User Secrets (encrypted, per-user)
- **Production:** Environment variables or cloud secret management
- **Never:** Commit secrets to source control

### API Rate Limits
- **Reddit:** Max 60 requests per minute
- **Discord:** Various limits (message send, gateway events)
- **Implementation:** Built-in rate limiting and backoff strategies

### Permissions Required
- **Discord Bot (as source):**
  - Monitored servers: Read Messages, Read Message History, View Channels
  - Can use same or different bot token from destination
- **Discord Bot (as destination):**
  - Destination server: Send Messages, Embed Links
- **Reddit:** Read-only API access

## Technology Stack

### Core
- **.NET 8.0 LTS** (C# 12)
- **Generic Host** (cross-platform service)

### Libraries
- **Discord.Net** - Discord bot functionality
- **Reddit.NET** or **RedditSharp** - Reddit API client
- **Serilog** - Structured logging
- **Microsoft.Extensions.Configuration** - Configuration management
- **Microsoft.Extensions.DependencyInjection** - IoC container

### Data Storage
- **In-memory cache** for processed message IDs (with size limits)
- Optional: SQLite for persistent deduplication across restarts

## Deployment

### Cross-Platform Service

**Windows:**
```bash
dotnet publish -c Release -r win-x64
sc create SocialSifter binPath="C:\path\to\SocialSifter.exe"
sc start SocialSifter
```

**Linux (systemd):**
```bash
dotnet publish -c Release -r linux-x64

# Create systemd service file
sudo systemctl enable socialsifter.service
sudo systemctl start socialsifter.service
```

**Development:**
```bash
dotnet run
```

### Dependencies
- .NET 8.0 Runtime
- Network access to:
  - Discord API (gateway.discord.gg)
  - Reddit API (oauth.reddit.com)

## Future Enhancements

### Phase 2
- Web UI for configuration (instead of JSON files)
- Multiple destination Discord servers
- Custom message templates per source
- Message transformation/filtering rules

### Phase 3
- Database for message history/analytics
- Web dashboard for monitoring
- Alerting via email, SMS, webhooks
- Machine learning for relevance scoring

### Phase 4
- Multi-user support
- Cloud-hosted service
- Mobile app for notifications

## Open Questions

1. **Deduplication Strategy:** In-memory only, or persist to disk?
2. **Error Handling:** Retry strategies for failed Discord posts?
3. **Backfill:** Should we fetch historical messages on first run?
4. **Logging:** How verbose? File, console, or external service?
5. **Performance:** Max messages per second we expect to handle?

---

**Document Version:** 1.0
**Last Updated:** 2025-12-10
**Status:** Draft
