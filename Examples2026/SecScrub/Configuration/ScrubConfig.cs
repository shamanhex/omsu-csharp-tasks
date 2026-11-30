using System.Text.Json;

namespace SecScrub.Configuration;

public sealed class ScrubConfig
{
    public EntropySettings Entropy { get; set; } = new();

    public List<string> SecretPatterns { get; set; } = [];

    public List<string> WhitelistPatterns { get; set; } = [];

    public static ScrubConfig CreateDefault()
    {
        return new ScrubConfig
        {
            Entropy = new EntropySettings
            {
                MinLength = 8,
                ThresholdBits = 3.0,
            },
            SecretPatterns =
            [
                @"^\+?[(]?[0-9]{3}[)]?[-\s.]?[0-9]{3}[-\s.]?[0-9]{4,6}$", // Телефон
                @"^((25[0-5]|2[0-4][0-9]|[01]?[0-9][0-9]?)(\.(25[0-5]|2[0-4][0-9]|[01]?[0-9][0-9]?)){3})$", // IPv4
                @"^[^@\s]+@[^@\s]+\.[^@\s]+$", // Email
                @"^([0-9a-fA-F]{1,4}:){7}[0-9a-fA-F]{1,4}$", // IPv6 (полная форма)
                @"^(?i)(api[_-]?key|secret|token|password|passwd|pwd|access[_-]?key|auth|client[_-]?secret)[=:]\S+$", // API-ключ/пароль key=value
                @"^AKIA[0-9A-Z]{16}$", // AWS Access Key ID
                @"^gh[puors]_[A-Za-z0-9]{36}$", // GitHub PAT
                @"^eyJ[A-Za-z0-9_-]+\.[A-Za-z0-9_-]+\.[A-Za-z0-9_-]+$", // JWT
                @"^(?:4[0-9]{12}(?:[0-9]{3})?|5[1-5][0-9]{14}|3[47][0-9]{13}|6(?:011|5[0-9]{2})[0-9]{12})$", // Банковская карта
                @"^\d{10}$", // ИНН организации
                @"^\d{12}$", // ИНН физлица
                @"^\d{3}-\d{3}-\d{3}-\d{2}$", // СНИЛС
                @"^\d{4}[-\s]?\d{6}$", // Паспорт РФ
            ],
            WhitelistPatterns =
            [
                @"^[0-9a-fA-F]{8}-[0-9a-fA-F]{4}-[0-9a-fA-F]{4}-[0-9a-fA-F]{4}-[0-9a-fA-F]{12}$", // GUID/UUID
                @"^\{[0-9a-fA-F]{8}-[0-9a-fA-F]{4}-[0-9a-fA-F]{4}-[0-9a-fA-F]{4}-[0-9a-fA-F]{12}\}$", // GUID в фигурных скобках
                @"^127\.\d{1,3}\.\d{1,3}\.\d{1,3}$", // loopback
                @"^10\.\d{1,3}\.\d{1,3}\.\d{1,3}$", // приватная сеть 10/8
                @"^192\.168\.\d{1,3}\.\d{1,3}$", // приватная сеть 192.168/16
                @"^172\.(1[6-9]|2[0-9]|3[01])\.\d{1,3}\.\d{1,3}$", // приватная сеть 172.16/12
                @"^169\.254\.\d{1,3}\.\d{1,3}$", // link-local 169.254/16
                @"^[^@\s]+@example\.(com|org|net)$", // example-домены
                @"^[^@\s]+@[^@\s]+\.(test|local)$", // тестовые/локальные домены
                @"^localhost$", // localhost
            ],
        };
    }
}

public sealed class EntropySettings
{
    public int MinLength { get; set; } = 8;

    public double ThresholdBits { get; set; } = 3.0;
}

public static class ScrubConfigLoader
{
    private static readonly JsonSerializerOptions Options = new()
    {
        PropertyNameCaseInsensitive = true,
        ReadCommentHandling = JsonCommentHandling.Skip,
        AllowTrailingCommas = true,
    };

    public static ScrubConfig Load(string path)
    {
        string json = File.ReadAllText(path);
        return JsonSerializer.Deserialize<ScrubConfig>(json, Options) ?? new ScrubConfig();
    }
}
