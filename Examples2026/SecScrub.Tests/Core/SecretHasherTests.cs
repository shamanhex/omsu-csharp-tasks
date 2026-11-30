using SecScrub.Core;

namespace SecScrub.Tests.Core;

public class SecretHasherTests
{
    [Test]
    public void Compute_EmptySecretAndEmptySalt_ReturnsKnownPrefix()
    {
        // SHA256("") == e3b0c44298fc1c149afbf4c8996fb92427ae41e4649b934ca495991b7852b855
        Assert.That(SecretHasher.Compute(string.Empty, string.Empty), Is.EqualTo("e3b0c44298"));
    }

    [Test]
    public void Compute_AbcWithEmptySalt_ReturnsKnownPrefix()
    {
        // SHA256("abc") == ba7816bf8f01cfea414140de5dae2223b00361a396177a9cb410ff61f20015ad
        Assert.That(SecretHasher.Compute("abc", string.Empty), Is.EqualTo("ba7816bf8f"));
    }

    [Test]
    public void Compute_IsDeterministic()
    {
        string first = SecretHasher.Compute("secret", "salt");
        string second = SecretHasher.Compute("secret", "salt");
        Assert.That(first, Is.EqualTo(second));
    }

    [Test]
    public void Compute_DifferentSaltProducesDifferentHash()
    {
        Assert.That(SecretHasher.Compute("secret", "salt1"), Is.Not.EqualTo(SecretHasher.Compute("secret", "salt2")));
    }

    [Test]
    public void HashMask_ProducesExpectedFormat()
    {
        string mask = SecretHasher.HashMask("secret", "salt");
        Assert.That(mask, Does.Match("^<hash:[0-9a-f]{10}>$"));
    }

    [Test]
    public void StarMask_ProducesSameLengthOfStars()
    {
        Assert.That(SecretHasher.StarMask("abcde"), Is.EqualTo("*****"));
    }
}
