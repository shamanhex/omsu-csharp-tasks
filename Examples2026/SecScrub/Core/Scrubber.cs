using System.Text;
using System.Text.RegularExpressions;

namespace SecScrub.Core;

public sealed class Scrubber
{
    private static readonly Regex Splitter = new(@"(\s+)", RegexOptions.Compiled | RegexOptions.CultureInvariant);

    private readonly SecretDetector _detector;
    private readonly Func<string, string> _mask;

    public Scrubber(SecretDetector detector, bool starMask, string salt)
    {
        _detector = detector;
        _mask = starMask
            ? (Func<string, string>)SecretHasher.StarMask
            : secret => SecretHasher.HashMask(secret, salt);
    }

    /// <summary>
    /// Splits the text into whitespace-delimited tokens, masks the secrets and
    /// reassembles the result while preserving the original whitespace.
    /// </summary>
    public string Scrub(string text)
    {
        string[] parts = Splitter.Split(text);
        StringBuilder result = new(text.Length);
        foreach (string part in parts)
        {
            if (part.Length == 0)
            {
                continue;
            }

            if (char.IsWhiteSpace(part[0]))
            {
                result.Append(part);
            }
            else
            {
                result.Append(ProcessToken(part));
            }
        }

        return result.ToString();
    }

    private string ProcessToken(string token)
    {
        return _detector.ShouldMask(token) ? _mask(token) : token;
    }
}
