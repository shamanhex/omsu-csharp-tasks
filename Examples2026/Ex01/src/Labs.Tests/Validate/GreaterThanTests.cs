using Labs.Validate;

namespace Labs.Tests.Validate;

public class GreaterThanTests
{
    [Test]
    public void GreaterThan_Validate_ActualGreaterThanExpected_DoesNotThrow()
    {
        Assert.DoesNotThrow(() => new GreaterThan(0).Validate(1));
    }

    [TestCase(0)]
    [TestCase(-1)]
    public void GreaterThan_Validate_ActualNotGreaterThanExpected_ThrowsValidateException(int actual)
    {
        Assert.Throws<ValidateException>(() => new GreaterThan(0).Validate(actual));
    }

    [Test]
    public void GreaterThan_Validate_ActualLessThanExpected_ThrowsWithMessage()
    {
        ValidateException ex = Assert.Throws<ValidateException>(() => new GreaterThan(0).Validate(-1));
        Assert.That(ex.Message, Is.EqualTo("Value -1 must be greater than 0"));
    }
}
