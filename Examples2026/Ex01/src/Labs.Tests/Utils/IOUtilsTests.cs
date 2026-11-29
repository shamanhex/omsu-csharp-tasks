using Labs.Utils;
using Labs.Validate;

namespace Labs.Tests.Utils;

public class IOUtilsTests
{
    [Test]
    public void IOUtils_GetArg_IntArg_ReturnsInt()
    {
        IOUtils.SetArgs(["-n", "42"]);
        int value = IOUtils.GetArg<int>("-n");
        Assert.That(value, Is.EqualTo(42));
    }

    [TestCase("-n", "1", 1)]
    [TestCase("-n", "-5", -5)]
    [TestCase("-n", "0", 0)]
    public void IOUtils_GetArg_IntArgs_ReturnsInt(string name, string raw, int expected)
    {
        IOUtils.SetArgs([name, raw]);
        Assert.That(IOUtils.GetArg<int>(name), Is.EqualTo(expected));
    }

    [TestCase("-d", "2", 2d)]
    [TestCase("-d", "-3", -3d)]
    public void IOUtils_GetArg_DoubleArg_ReturnsDouble(string name, string raw, double expected)
    {
        IOUtils.SetArgs([name, raw]);
        Assert.That(IOUtils.GetArg<double>(name), Is.EqualTo(expected));
    }

    [Test]
    public void IOUtils_GetArg_IntArgWithValidation_ReturnsInt()
    {
        IOUtils.SetArgs(["-n", "42"]);
        Assert.That(IOUtils.GetArg<int>("-n", new GreaterThan(0)), Is.EqualTo(42));
    }

    [Test]
    public void IOUtils_GetArg_InvalidArgWithValidation_ThrowsValidateException()
    {
        IOUtils.SetArgs(["-n", "-1"]);
        Assert.Throws<ValidateException>(() => IOUtils.GetArg<int>("-n", new GreaterThan(0)));
    }

    [Test]
    public void IOUtils_GetArg_DelegateValidationFails_ThrowsArgumentException()
    {
        IOUtils.SetArgs(["-n", "-1"]);
        Assert.Throws<ArgumentException>(() => IOUtils.GetArg<int>("-n", value =>
        {
            if (value < 0)
            {
                throw new ArgumentException("must be non-negative");
            }
        }));
    }

    [Test]
    public void IOUtils_GetArg_MissingArg_ThrowsKeyNotFoundException()
    {
        IOUtils.SetArgs([]);
        Assert.Throws<KeyNotFoundException>(() => IOUtils.GetArg<int>("-n", _ => { }));
    }

    [Test]
    public void IOUtils_GetDateArg_ValidDate_ReturnsDateTime()
    {
        IOUtils.SetArgs(["-d", "31.12.2026"]);
        Assert.That(IOUtils.GetDateArg("-d"), Is.EqualTo(new DateTime(2026, 12, 31)));
    }

    [TestCase("-d", "31.13.2026")]
    [TestCase("-d", "2026-12-31")]
    public void IOUtils_GetDateArg_InvalidDate_ThrowsFormatException(string name, string raw)
    {
        IOUtils.SetArgs([name, raw]);
        Assert.Throws<FormatException>(() => IOUtils.GetDateArg(name));
    }
}
