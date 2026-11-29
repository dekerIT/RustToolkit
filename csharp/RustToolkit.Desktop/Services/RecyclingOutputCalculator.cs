using System.Globalization;
using System.Text.RegularExpressions;
using RustToolkit.Desktop.Models;

namespace RustToolkit.Desktop.Services;

public static class RecyclingOutputCalculator
{
    public const decimal SafeZoneFactor = 0.6m;

    private static readonly Regex TimesPattern = new(
        @"^[×x]\s*(\d[\d,]*(?:\.\d+)?)$",
        RegexOptions.IgnoreCase | RegexOptions.CultureInvariant | RegexOptions.Compiled);

    private static readonly Regex RangePattern = new(
        @"^(\d[\d,]*(?:\.\d+)?)\s*[-–—]\s*(\d[\d,]*(?:\.\d+)?)$",
        RegexOptions.CultureInvariant | RegexOptions.Compiled);

    private static readonly Regex PlainPattern = new(
        @"^\d[\d,]*(?:\.\d+)?$",
        RegexOptions.CultureInvariant | RegexOptions.Compiled);

    public static Calculation Calculate(RustHelpItemDetails item, int quantity, bool safeZone)
    {
        ArgumentNullException.ThrowIfNull(item);
        var count = Math.Max(1, quantity);
        var totals = new Dictionary<string, Accumulator>(StringComparer.OrdinalIgnoreCase);
        var anyListedSafeZone = false;
        var anyEstimatedSafeZone = false;

        foreach (var section in item.Sections)
        {
            if (!IsRecyclingOutputSection(section.Name))
            {
                continue;
            }

            foreach (var row in section.Rows)
            {
                var listedThisRow = false;
                var entries = SelectOutputEntries(row, safeZone, ref listedThisRow);
                if (listedThisRow)
                {
                    anyListedSafeZone = true;
                }
                else if (safeZone && entries.Count > 0)
                {
                    anyEstimatedSafeZone = true;
                }

                foreach (var entry in entries)
                {
                    if (string.IsNullOrWhiteSpace(entry.Name) || !TryParse(entry.Quantity, out var low, out var high))
                    {
                        continue;
                    }

                    var scaledLow = Scale(low, count, safeZone, listedThisRow);
                    var scaledHigh = Scale(high, count, safeZone, listedThisRow);
                    if (scaledLow <= 0 && scaledHigh <= 0)
                    {
                        continue;
                    }

                    if (scaledLow > scaledHigh)
                    {
                        (scaledLow, scaledHigh) = (scaledHigh, scaledLow);
                    }

                    if (!totals.TryGetValue(entry.Name, out var accumulator))
                    {
                        totals[entry.Name] = new Accumulator(entry.Name, entry.IconUrl, scaledLow, scaledHigh);
                        continue;
                    }

                    var icon = string.IsNullOrWhiteSpace(accumulator.IconUrl) ? entry.IconUrl : accumulator.IconUrl;
                    totals[entry.Name] = accumulator with
                    {
                        IconUrl = icon,
                        Low = accumulator.Low + scaledLow,
                        High = accumulator.High + scaledHigh,
                    };
                }
            }
        }

        var lines = totals.Values
            .Select(total => new Line(total.Name, total.IconUrl, total.Low, total.High))
            .ToList();
        return new Calculation(lines, SafeZoneNote(safeZone, lines.Count, anyListedSafeZone, anyEstimatedSafeZone));
    }

    public static bool TryParse(string? text, out decimal low, out decimal high)
    {
        low = 0;
        high = 0;
        if (string.IsNullOrWhiteSpace(text))
        {
            return false;
        }

        var value = text.Trim();
        var times = TimesPattern.Match(value);
        if (times.Success)
        {
            return TryParseDecimal(times.Groups[1].Value, out low) && Assign(low, out high);
        }

        var range = RangePattern.Match(value);
        if (range.Success
            && TryParseDecimal(range.Groups[1].Value, out low)
            && TryParseDecimal(range.Groups[2].Value, out high))
        {
            if (low > high)
            {
                (low, high) = (high, low);
            }

            return true;
        }

        return PlainPattern.IsMatch(value)
            && TryParseDecimal(value, out low)
            && Assign(low, out high);
    }

    private static bool IsRecyclingOutputSection(string name) =>
        name.Contains("recycl", StringComparison.OrdinalIgnoreCase)
        && !name.Contains("recycled from", StringComparison.OrdinalIgnoreCase);

    private static List<RustHelpSectionEntry> SelectOutputEntries(
        RustHelpSectionRow row,
        bool safeZone,
        ref bool usedListedSafeZone)
    {
        var safeCell = row.Cells.FirstOrDefault(cell => IsSafeZoneLabel(cell.Label) && HasQuantity(cell));
        var normalCell = row.Cells.FirstOrDefault(cell => IsNormalOutputLabel(cell.Label) && HasQuantity(cell));
        if (safeZone && safeCell is not null)
        {
            usedListedSafeZone = true;
            return safeCell.Entries;
        }

        if (normalCell is not null)
        {
            return normalCell.Entries;
        }

        var quantified = row.Cells.Where(HasQuantity).ToList();
        if (quantified.Count > 1)
        {
            quantified = quantified.Skip(1).ToList();
        }

        if (quantified.Count == 0)
        {
            return [];
        }

        var listedSafe = quantified.FirstOrDefault(cell => IsSafeZoneLabel(cell.Label));
        if (safeZone && listedSafe is not null)
        {
            usedListedSafeZone = true;
            return listedSafe.Entries;
        }

        var normal = quantified.FirstOrDefault(cell => !IsSafeZoneLabel(cell.Label));
        return (normal ?? quantified[0]).Entries;
    }

    private static bool IsSafeZoneLabel(string label) =>
        label.Contains("safe", StringComparison.OrdinalIgnoreCase);

    private static bool IsNormalOutputLabel(string label) =>
        !IsSafeZoneLabel(label)
        && (label.Contains("recycl", StringComparison.OrdinalIgnoreCase)
            || label.Contains("output", StringComparison.OrdinalIgnoreCase)
            || label.Contains("yield", StringComparison.OrdinalIgnoreCase));

    private static bool HasQuantity(RustHelpSectionCell cell) =>
        cell.Entries.Any(entry => TryParse(entry.Quantity, out _, out _));

    private static long Scale(decimal amount, int quantity, bool safeZone, bool usedListedSafeZone)
    {
        var factor = safeZone && !usedListedSafeZone ? SafeZoneFactor : 1m;
        return (long)Math.Round(amount * quantity * factor, MidpointRounding.AwayFromZero);
    }

    private static bool TryParseDecimal(string text, out decimal value) =>
        decimal.TryParse(text.Replace(",", string.Empty), NumberStyles.Number, CultureInfo.InvariantCulture, out value);

    private static bool Assign(decimal value, out decimal high)
    {
        high = value;
        return true;
    }

    private sealed record Accumulator(string Name, string IconUrl, long Low, long High);

    public sealed record Line(string Name, string IconUrl, long Low, long High)
    {
        public string QuantityText => Low == High ? $"×{Low:N0}" : $"×{Low:N0}–{High:N0}";

        public string Initials =>
            new(Name.Where(char.IsLetterOrDigit).Take(2).Select(char.ToUpperInvariant).ToArray());
    }

    public sealed record Calculation(IReadOnlyList<Line> Lines, string Note)
    {
        public string Summary
        {
            get
            {
                if (Lines.Count == 0)
                {
                    return "No recycling data.";
                }

                var totals = string.Join("\n", Lines.Select(line => $"{line.Name}: {line.QuantityText}"));
                return string.IsNullOrEmpty(Note) ? totals : totals + "\n\n" + Note;
            }
        }
    }

    private static string SafeZoneNote(bool safeZone, int lineCount, bool anyListed, bool anyEstimated)
    {
        if (!safeZone || lineCount == 0)
        {
            return string.Empty;
        }

        if (anyEstimated)
        {
            return "Where RustHelp does not list a safe-zone column, amounts are estimated at 60% of the recycler output.";
        }

        if (anyListed)
        {
            return "Safe zone amounts are the values listed for this item.";
        }

        return string.Empty;
    }
}
