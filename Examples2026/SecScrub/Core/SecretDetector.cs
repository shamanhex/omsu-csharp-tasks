using System.Text.RegularExpressions;
using SecScrub.Configuration;

namespace SecScrub.Core;

public sealed class SecretDetector
{
    private readonly ScrubConfig _config;
    private readonly IReadOnlyList<Regex> _secretPatterns;
    private readonly IReadOnlyList<Regex> _whitelistPatterns;

    public SecretDetector(ScrubConfig config)
    {
        _config = config;
        _secretPatterns = Compile(config.SecretPatterns);
        _whitelistPatterns = Compile(config.WhitelistPatterns);
    }

    /// <summary>
    /// Decides whether a single token must be masked. The whitelist always wins;
    /// otherwise the token is masked when it matches a secret pattern or has high entropy.
    /// </summary>
    public bool ShouldMask(string token)
    {
        if (IsWhitelisted(token))
        {
            return false;
        }

        return MatchesSecretPattern(token) || HasHighEntropy(token);
    }

    public bool IsWhitelisted(string token)
    {
        return _whitelistPatterns.Any(regex => MatchesWholeToken(regex, token));
    }

    public bool MatchesSecretPattern(string token)
    {
        return _secretPatterns.Any(regex => MatchesWholeToken(regex, token));
    }

    public bool HasHighEntropy(string token)
    {
        if (token.Length < _config.Entropy.MinLength)
        {
            return false;
        }

        return ShannonEntropy.Compute(token) >= _config.Entropy.ThresholdBits;
    }

    private static List<Regex> Compile(IEnumerable<string> patterns)
    {
        List<Regex> result = [];
        foreach (string pattern in patterns)
        {
            if (string.IsNullOrWhiteSpace(pattern))
            {
                continue;
            }

            try
            {
                result.Add(new Regex(pattern, RegexOptions.Compiled | RegexOptions.CultureInvariant));
            }
            catch (ArgumentException)
            {
                // A malformed pattern is ignored: it simply never matches.
            }
        }

        return result;
    }

    private static bool MatchesWholeToken(Regex regex, string token)
    {
        Match match = regex.Match(token);
        return match.Success && match.Index == 0 && match.Length == token.Length;
    }
}
