using SecScrub.Configuration;
using SecScrub.Core;

namespace SecScrub.Tests.Core;

public class ScrubberTests
{
    private static Scrubber CreateDefault(bool starMask = false, string salt = "testsalt")
    {
        SecretDetector detector = new(ScrubConfig.CreateDefault());
        return new Scrubber(detector, starMask, salt);
    }

    [Test]
    public void Scrub_ReplacesPhoneWithHashMask()
    {
        string result = CreateDefault().Scrub("Call 123-456-7890 now");
        Assert.That(result, Does.Match("^Call <hash:[0-9a-f]{10}> now$"));
    }

    [Test]
    public void Scrub_ReplacesPhoneWithStars()
    {
        string result = CreateDefault(starMask: true).Scrub("Call 123-456-7890 now");
        Assert.That(result, Is.EqualTo("Call ************ now"));
    }

    [Test]
    public void Scrub_PreservesWhitespace()
    {
        string result = CreateDefault(starMask: true).Scrub("a   123-456-7890   b\nc");
        Assert.That(result, Is.EqualTo("a   ************   b\nc"));
    }

    [Test]
    public void Scrub_LeavesWhitelistedTokenUntouched()
    {
        string result = CreateDefault(starMask: true).Scrub("IP is 192.168.0.1 here");
        Assert.That(result, Is.EqualTo("IP is 192.168.0.1 here"));
    }

    [Test]
    public void Scrub_MasksHighEntropyToken()
    {
        string result = CreateDefault(starMask: true).Scrub("token kX9#aB7$cD2 end");
        Assert.That(result, Is.EqualTo("token *********** end"));
    }
}
