using SecScrub.Configuration;
using SecScrub.Core;
using SecScrub.Logging;

namespace SecScrub;

public static class Program
{
    public static int Main(string[] args)
    {
        string exeDirectory = AppContext.BaseDirectory;
        using ScrubLogger logger = new(exeDirectory);

        CommandLineOptions options;
        try
        {
            options = CommandLineOptions.Parse(args);
        }
        catch (ArgumentException ex)
        {
            Console.Error.WriteLine($"ERROR: {ex.Message}");
            logger.Error(ex.Message);
            return 2;
        }

        logger.Info(BuildStartMessage(options));

        string salt = ResolveSalt(options.Salt, logger);
        ScrubConfig config = LoadConfig(exeDirectory, logger);

        string input;
        try
        {
            input = ReadInput(options.InputFile);
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"ERROR: {ex.Message}");
            logger.Error($"Failed to read input: {ex.Message}");
            return 3;
        }

        SecretDetector detector = new(config);
        Scrubber scrubber = new(detector, options.StarMask, salt);
        string output = scrubber.Scrub(input);

        try
        {
            WriteOutput(options.OutputFile, output);
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"ERROR: {ex.Message}");
            logger.Error($"Failed to write output: {ex.Message}");
            return 4;
        }

        logger.Info("Finished successfully.");
        return 0;
    }

    private static string BuildStartMessage(CommandLineOptions options)
    {
        string mode = options.StarMask ? "star" : "hash";
        string source = options.InputFile is null ? "stdin" : "file";
        string target = options.OutputFile is null ? "stdout" : "file";
        return $"Start. Mask mode={mode}, input={source}, output={target}.";
    }

    private static string ResolveSalt(string? saltOption, ScrubLogger logger)
    {
        if (saltOption is not null)
        {
            return saltOption;
        }

        string? environmentSalt = Environment.GetEnvironmentVariable("SECSCRUB_SALT");
        if (environmentSalt is not null)
        {
            return environmentSalt;
        }

        logger.Warning("Salt is not provided (--salt and SECSCRUB_SALT are both empty); using empty salt.");
        return string.Empty;
    }

    private static ScrubConfig LoadConfig(string exeDirectory, ScrubLogger logger)
    {
        string configPath = Path.Combine(exeDirectory, "secscrub.json");
        if (!File.Exists(configPath))
        {
            logger.Warning("Configuration file 'secscrub.json' was not found next to the executable; using defaults.");
            return ScrubConfig.CreateDefault();
        }

        try
        {
            return ScrubConfigLoader.Load(configPath);
        }
        catch (Exception ex)
        {
            logger.Warning($"Failed to load configuration '{configPath}': {ex.Message}. Using defaults.");
            return ScrubConfig.CreateDefault();
        }
    }

    private static string ReadInput(string? inputFile)
    {
        if (inputFile is null)
        {
            return Console.In.ReadToEnd();
        }

        if (!File.Exists(inputFile))
        {
            throw new FileNotFoundException($"Input file '{inputFile}' was not found.");
        }

        return File.ReadAllText(inputFile);
    }

    private static void WriteOutput(string? outputFile, string output)
    {
        if (outputFile is null)
        {
            Console.Out.Write(output);
            return;
        }

        string fullPath = Path.GetFullPath(outputFile);
        string? directory = Path.GetDirectoryName(fullPath);
        if (!string.IsNullOrEmpty(directory))
        {
            Directory.CreateDirectory(directory);
        }

        File.WriteAllText(fullPath, output);
    }
}

internal sealed class CommandLineOptions
{
    public string? InputFile { get; private set; }

    public string? OutputFile { get; private set; }

    public bool StarMask { get; private set; }

    public string? Salt { get; private set; }

    public static CommandLineOptions Parse(string[] args)
    {
        CommandLineOptions options = new();
        for (int i = 0; i < args.Length; i++)
        {
            string arg = args[i];
            switch (arg)
            {
                case "-i":
                case "--input":
                    options.InputFile = ReadValue(args, ref i, arg);
                    break;
                case "-o":
                case "--output":
                    options.OutputFile = ReadValue(args, ref i, arg);
                    break;
                case "--star":
                    options.StarMask = true;
                    break;
                case "--salt":
                    options.Salt = ReadValue(args, ref i, arg);
                    break;
                default:
                    throw new ArgumentException($"Unknown argument '{arg}'. Supported: -i/--input, -o/--output, --star, --salt.");
            }
        }

        return options;
    }

    private static string ReadValue(string[] args, ref int index, string name)
    {
        if (index + 1 >= args.Length)
        {
            throw new ArgumentException($"Argument '{name}' requires a value.");
        }

        index++;
        return args[index];
    }
}
