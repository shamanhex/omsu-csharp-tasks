using SecScrub.Core;

namespace SecScrub.Tests.Core;

public class ShannonEntropyTests
{
    [Test]
    public void Compute_EmptyString_ReturnsZero()
    {
        Assert.That(ShannonEntropy.Compute(string.Empty), Is.EqualTo(0.0));
    }

    [Test]
    public void Compute_SingleRepeatedCharacter_ReturnsZero()
    {
        Assert.That(ShannonEntropy.Compute("aaaa"), Is.EqualTo(0.0));
    }

    [Test]
    public void Compute_TwoEquallyFrequentCharacters_ReturnsOne()
    {
        Assert.That(ShannonEntropy.Compute("ab"), Is.EqualTo(1.0).Within(1e-9));
    }

    [Test]
    public void Compute_FourDistinctCharacters_ReturnsTwo()
    {
        Assert.That(ShannonEntropy.Compute("abcd"), Is.EqualTo(2.0).Within(1e-9));
    }

    [Test]
    public void Compute_RandomLookingString_HasHighEntropy()
    {
        Assert.That(ShannonEntropy.Compute("kX9#aB7$cD2"), Is.GreaterThan(3.0));
    }
}
