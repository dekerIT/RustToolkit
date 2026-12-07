namespace RustToolkit.Desktop.Services;

public enum RaidExplosive
{
    Unknown,
    Rocket,
    C4,
    ExplosiveAmmo,
}

public static class RaidExplosiveClassifier
{
    public static RaidExplosive Classify(string title, string message)
    {
        var text = $"{title}\n{message}";
        if (Contains(text, "explosive ammo", "explosive 5.56", "5.56 explosive", "ammo.rifle.explosive", "разрыв"))
        {
            return RaidExplosive.ExplosiveAmmo;
        }

        if (Contains(text, "c4", "c-4", "сишк", "timed explosive"))
        {
            return RaidExplosive.C4;
        }

        if (Contains(text, "rocket", "ракет"))
        {
            return RaidExplosive.Rocket;
        }

        return RaidExplosive.Unknown;
    }

    public static string Headline(RaidExplosive kind, string title, string message, AppPreferences preferences)
    {
        var label = kind switch
        {
            RaidExplosive.Rocket => Clean(preferences.RaidRocketLabel, "Rockets"),
            RaidExplosive.C4 => Clean(preferences.RaidC4Label, "C4"),
            RaidExplosive.ExplosiveAmmo => Clean(preferences.RaidExplosiveAmmoLabel, "Explosive ammo"),
            _ => FirstText(title, message, "Raid"),
        };
        return label.Length > 80 ? label[..80] : label;
    }

    public static string Detail(string title, string message, string headline)
    {
        var parts = new[] { title, message }
            .Where(text => !string.IsNullOrWhiteSpace(text))
            .Select(text => text.Trim())
            .Distinct(StringComparer.OrdinalIgnoreCase)
            .Where(text => !text.Equals(headline, StringComparison.OrdinalIgnoreCase))
            .ToArray();
        var detail = parts.Length == 0 ? "Raid alarm" : string.Join(" — ", parts);
        return detail.Length > 180 ? detail[..180] : detail;
    }

    private static string Clean(string? value, string fallback)
    {
        return string.IsNullOrWhiteSpace(value) ? fallback : value.Trim();
    }

    private static string FirstText(string title, string message, string fallback)
    {
        if (!string.IsNullOrWhiteSpace(title))
        {
            return title.Trim();
        }

        return string.IsNullOrWhiteSpace(message) ? fallback : message.Trim();
    }

    private static bool Contains(string text, params string[] needles)
    {
        foreach (var needle in needles)
        {
            if (text.Contains(needle, StringComparison.OrdinalIgnoreCase))
            {
                return true;
            }
        }

        return false;
    }
}
