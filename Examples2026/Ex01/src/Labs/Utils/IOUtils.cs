using System.Globalization;
using Labs.Validate;

namespace Labs.Utils;

public static class IOUtils
{
    private static Dictionary<string, string?> parameters = new Dictionary<string, string?>();

    static IOUtils()
    {
        SetDefaultArgs();
    }

    public static void SetDefaultArgs()
    {
        parameters = CmdArgsParser.Parse(Environment.GetCommandLineArgs());
    }

    public static void SetArgs(string[] args)
    {
        parameters = CmdArgsParser.Parse(args);
    }

    public static T GetArg<T>(string argName, IExpression<T>? validateExp = null)
    {
        T value = (T) Convert.ChangeType(parameters[argName], typeof(T));
        if (validateExp != null)
        {
            validateExp.Validate(value);
        }
        return value;
    }

    public delegate void ValidationDelegate<T>(T value);

    public static T GetArg<T>(string argName, ValidationDelegate<T>? validationHandler = null)
    {
        T value = (T) Convert.ChangeType(parameters[argName], typeof(T));
        if (validationHandler != null)
        {
            validationHandler(value);
        }
        return value;
    }

    public static DateTime GetDateArg(string argName, IExpression<DateTime>? validateExp = null)
    {
        DateTime value = DateTime.ParseExact(parameters[argName], "dd.MM.yyyy", CultureInfo.InvariantCulture);
        if (validateExp != null)
        {
            validateExp.Validate(value);
        }
        return value;
    }

    public static void WriteInfo(string msg)
    {
        Console.WriteLine(msg);
    }

    public static void WriteError(string msg)
    {
        ConsoleColor color = Console.ForegroundColor;
        Console.ForegroundColor = ConsoleColor.Red;
        Console.WriteLine(msg);
        Console.ForegroundColor = color;
    }
}