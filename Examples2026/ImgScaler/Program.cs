using ImgScaler.Core;
using SkiaSharp;

namespace ImgScaler;

public static class Program
{
    public static int Main(string[] args)
    {
        CommandLineOptions options;
        try
        {
            options = CommandLineOptions.Parse(args);
        }
        catch (ArgumentException ex)
        {
            Console.Error.WriteLine($"ERROR: {ex.Message}");
            return 2;
        }

        if (!File.Exists(options.InputFile))
        {
            Console.Error.WriteLine($"ERROR: Input file '{options.InputFile}' was not found.");
            return 3;
        }

        string outputPath = options.OutputFile ?? ImageScaler.BuildDefaultOutputPath(options.InputFile);

        if (SamePath(options.InputFile, outputPath))
        {
            Console.Error.WriteLine("ERROR: Output path must differ from the input path.");
            return 2;
        }

        try
        {
            using SKBitmap source = ImageScaler.Load(options.InputFile);

            if (!ImageScaler.NeedsResize(source.Width, source.Height, options.MaxWidth, options.MaxHeight))
            {
                ImageScaler.CopyAsIs(options.InputFile, outputPath);
                Console.WriteLine($"Image is already within limits; copied as is: {outputPath}");
                return 0;
            }

            (int width, int height) = ImageScaler.ComputeScaledSize(source.Width, source.Height, options.MaxWidth, options.MaxHeight);
            SKEncodedImageFormat format = ImageScaler.ResolveFormat(outputPath, options.InputFile);
            ImageScaler.ResizeAndSave(source, width, height, format, outputPath);
            Console.WriteLine($"Resized {source.Width}x{source.Height} -> {width}x{height}: {outputPath}");
            return 0;
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"ERROR: {ex.Message}");
            return 4;
        }
    }

    private static bool SamePath(string first, string second)
    {
        return string.Equals(Path.GetFullPath(first), Path.GetFullPath(second), StringComparison.OrdinalIgnoreCase);
    }
}

internal sealed class CommandLineOptions
{
    private const int DefaultLimit = 2048;

    public string InputFile { get; private set; } = string.Empty;

    public string? OutputFile { get; private set; }

    public int MaxWidth { get; private set; } = DefaultLimit;

    public int MaxHeight { get; private set; } = DefaultLimit;

    public static CommandLineOptions Parse(string[] args)
    {
        CommandLineOptions options = new();
        for (int i = 0; i < args.Length; i++)
        {
            string arg = args[i];
            switch (arg)
            {
                case "--max-width":
                    options.MaxWidth = ReadPositiveInt(args, ref i, arg);
                    break;
                case "--max-height":
                    options.MaxHeight = ReadPositiveInt(args, ref i, arg);
                    break;
                case "-o":
                case "--output":
                    options.OutputFile = ReadValue(args, ref i, arg);
                    break;
                default:
                    if (arg.StartsWith('-'))
                    {
                        throw new ArgumentException($"Unknown argument '{arg}'. Supported: --max-width, --max-height, -o/--output, <file>.");
                    }

                    if (options.InputFile.Length > 0)
                    {
                        throw new ArgumentException($"Unexpected positional argument '{arg}'. Only one input file is supported.");
                    }

                    options.InputFile = arg;
                    break;
            }
        }

        if (options.InputFile.Length == 0)
        {
            throw new ArgumentException("Input file is required as the first positional argument.");
        }

        return options;
    }

    private static int ReadPositiveInt(string[] args, ref int index, string name)
    {
        string value = ReadValue(args, ref index, name);
        if (!int.TryParse(value, out int result) || result <= 0)
        {
            throw new ArgumentException($"Argument '{name}' requires a positive integer, got '{value}'.");
        }

        return result;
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
