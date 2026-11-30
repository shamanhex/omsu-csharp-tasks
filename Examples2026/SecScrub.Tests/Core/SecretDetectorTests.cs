using SecScrub.Configuration;
using SecScrub.Core;

namespace SecScrub.Tests.Core;

public class SecretDetectorTests
{
    private static readonly SecretDetector Detector = new(ScrubConfig.CreateDefault());

    [TestCase("123-456-7890")]     // телефон
    [TestCase("alice@gmail.com")]  // email
    [TestCase("8.8.8.8")]          // публичный IP
    [TestCase("2001:0db8:85a3:0000:0000:8a2e:0370:7334")] // IPv6
    [TestCase("api_key=abcdef123456")] // API-ключ key=value
    [TestCase("AKIAIOSFODNN7EXAMPLE")] // AWS Access Key ID
    [TestCase("ghp_abcdefghijklmnopqrstuvwxyz0123456789")] // GitHub PAT
    [TestCase("eyJ0eXAiOiJKV1QiLA.eyJzdWIiOiIxMjM0NTY3ODkwIn0.sig")] // JWT
    [TestCase("4111111111111111")] // банковская карта
    [TestCase("7707083893")]       // ИНН организации
    [TestCase("770708389312")]     // ИНН физлица
    [TestCase("123-456-789-01")]   // СНИЛС
    [TestCase("1234-567890")]      // паспорт РФ
    [TestCase("kX9#aB7$cD2")]      // высокая энтропия
    public void ShouldMask_SecretTokens_ReturnsTrue(string token)
    {
        Assert.That(Detector.ShouldMask(token), Is.True);
    }

    [TestCase("hello")]            // обычное слово
    [TestCase("192.168.0.1")]      // приватный IP (белый список)
    [TestCase("172.16.0.1")]       // приватный IP 172.16/12 (белый список)
    [TestCase("169.254.1.1")]      // link-local (белый список)
    [TestCase("550e8400-e29b-41d4-a716-446655440000")] // GUID (белый список)
    [TestCase("{550e8400-e29b-41d4-a716-446655440000}")] // GUID в скобках (белый список)
    [TestCase("user@example.com")] // example-домен (белый список)
    [TestCase("a1B2c")]            // короче minLength
    public void ShouldMask_SafeTokens_ReturnsFalse(string token)
    {
        Assert.That(Detector.ShouldMask(token), Is.False);
    }
}
