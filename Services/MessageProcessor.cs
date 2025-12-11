using System.Text.RegularExpressions;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using SocialSifter.Models;

namespace SocialSifter.Services;

/// <summary>
/// Processes social media messages and applies keyword filtering
/// </summary>
public class MessageProcessor
{
    private readonly ILogger<MessageProcessor> _logger;
    private readonly SocialSifterOptions _options;
    private readonly HashSet<string> _processedMessageIds;

    public MessageProcessor(
        ILogger<MessageProcessor> logger,
        IOptions<SocialSifterOptions> options)
    {
        _logger = logger;
        _options = options.Value;
        _processedMessageIds = new HashSet<string>();
    }

    /// <summary>
    /// Filter messages that match configured keywords
    /// </summary>
    public IEnumerable<SocialMessage> FilterMessages(IEnumerable<SocialMessage> messages)
    {
        var matchedMessages = new List<SocialMessage>();

        foreach (var message in messages)
        {
            // Skip if already processed
            if (_processedMessageIds.Contains(message.Id))
            {
                continue;
            }

            // Check for keyword matches
            var matchedKeywords = GetMatchedKeywords(message.Content);

            if (matchedKeywords.Any())
            {
                message.MatchedKeywords = matchedKeywords;
                matchedMessages.Add(message);

                _logger.LogInformation(
                    "Message {MessageId} from {Platform} matched keywords: {Keywords}",
                    message.Id, message.Platform, string.Join(", ", matchedKeywords));
            }

            // Mark as processed
            _processedMessageIds.Add(message.Id);
        }

        // Cleanup old IDs (keep last 10000)
        if (_processedMessageIds.Count > 10000)
        {
            var toRemove = _processedMessageIds.Take(_processedMessageIds.Count - 10000).ToList();
            foreach (var id in toRemove)
            {
                _processedMessageIds.Remove(id);
            }
        }

        return matchedMessages;
    }

    private List<string> GetMatchedKeywords(string text)
    {
        if (string.IsNullOrWhiteSpace(text) || _options.Keywords == null || !_options.Keywords.Any())
        {
            return new List<string>();
        }

        var matches = new List<string>();
        var searchText = _options.CaseSensitive ? text : text.ToLowerInvariant();

        foreach (var keyword in _options.Keywords)
        {
            var searchKeyword = _options.CaseSensitive ? keyword : keyword.ToLowerInvariant();

            // Check exclude keywords first
            if (_options.ExcludeKeywords != null)
            {
                var excludeFound = _options.ExcludeKeywords.Any(exclude =>
                {
                    var searchExclude = _options.CaseSensitive ? exclude : exclude.ToLowerInvariant();
                    return searchText.Contains(searchExclude, StringComparison.Ordinal);
                });

                if (excludeFound)
                {
                    continue;
                }
            }

            // Match based on configured mode
            bool isMatch = _options.KeywordMatchMode switch
            {
                "Exact" => searchText.Equals(searchKeyword, StringComparison.Ordinal),
                "Regex" => Regex.IsMatch(searchText, searchKeyword,
                    _options.CaseSensitive ? RegexOptions.None : RegexOptions.IgnoreCase),
                _ => // "Contains" is default
                    Regex.IsMatch(searchText, @"\b" + Regex.Escape(searchKeyword) + @"\b",
                        _options.CaseSensitive ? RegexOptions.None : RegexOptions.IgnoreCase)
            };

            if (isMatch && !matches.Contains(keyword))
            {
                matches.Add(keyword);
            }
        }

        return matches;
    }
}

/// <summary>
/// Configuration options for SocialSifter
/// </summary>
public class SocialSifterOptions
{
    public List<string>? Keywords { get; set; }
    public List<string>? ExcludeKeywords { get; set; }
    public string KeywordMatchMode { get; set; } = "Contains"; // "Exact", "Contains", "Regex"
    public bool CaseSensitive { get; set; } = false;
}
