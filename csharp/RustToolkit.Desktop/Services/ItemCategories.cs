using System.Reflection;
using System.Text.Json;

namespace RustToolkit.Desktop.Services;

internal static class ItemCategories
{
    private static readonly string[] CosmeticSuffixes =
    [
        "ice", "med", "jungle", "diver", "frontier", "lumberjack", "nomadsuit", "pilot",
        "spacesuit", "krieg", "retro", "shockbyte", "obsidian", "dragon", "icemask",
        "icevest", "pattern", "twitch",
    ];

    private static readonly string[] CosmeticParents =
    [
        "rifle.", "pistol.", "smg.", "shotgun.", "knife.", "rocket.launcher",
        "metal.facemask", "metal.plate.torso", "cupboard.tool", "sofa",
    ];

    public static IReadOnlyDictionary<string, string> ByShortName { get; } = Load();

    public static bool IsCosmeticSkin(string shortName, string displayName, IReadOnlySet<string> catalogShortNames)
    {
        if (shortName.StartsWith("rifle.ak.", StringComparison.OrdinalIgnoreCase))
        {
            return true;
        }

        if (displayName.StartsWith("Abyss ", StringComparison.OrdinalIgnoreCase)
            && (shortName.StartsWith("diver", StringComparison.OrdinalIgnoreCase)
                || shortName.EndsWith(".diver", StringComparison.OrdinalIgnoreCase)))
        {
            return true;
        }

        var dot = shortName.LastIndexOf('.');
        if (dot <= 0)
        {
            return false;
        }

        var parent = shortName[..dot];
        var suffix = shortName[(dot + 1)..];
        return catalogShortNames.Contains(parent)
            && CosmeticParents.Any(prefix => parent.StartsWith(prefix, StringComparison.OrdinalIgnoreCase))
            && (CosmeticSuffixes.Contains(suffix, StringComparer.OrdinalIgnoreCase)
                || suffix.StartsWith("glass", StringComparison.OrdinalIgnoreCase));
    }

    private static Dictionary<string, string> Load()
    {
        using var stream = Assembly.GetExecutingAssembly().GetManifestResourceStream(
            "RustToolkit.Desktop.item-categories.json")
            ?? throw new InvalidOperationException("The Rust item category list is missing from the app.");
        var map = JsonSerializer.Deserialize<Dictionary<string, string>>(stream)
            ?? throw new InvalidOperationException("The Rust item category list is empty.");
        return new Dictionary<string, string>(map, StringComparer.OrdinalIgnoreCase);
    }
}
