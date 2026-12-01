using System.IO;
using System.Reflection;

namespace RustToolkit.Desktop.Services;

internal static class CommonCodes
{
    public static IReadOnlyList<string> All { get; } = Load();

    private static IReadOnlyList<string> Load()
    {
        using var stream = Assembly.GetExecutingAssembly().GetManifestResourceStream(
            "RustToolkit.Desktop.common-codes.txt")
            ?? throw new InvalidOperationException("The common code list is missing from the app.");
        using var reader = new StreamReader(stream);
        var codes = new List<string>();
        while (reader.ReadLine() is { } line)
        {
            var code = line.Trim();
            if (code.Length == 4 && code.All(char.IsDigit))
            {
                codes.Add(code);
            }
        }

        if (codes.Count == 0)
        {
            throw new InvalidOperationException("The common code list is empty.");
        }

        return codes;
    }
}
