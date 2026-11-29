namespace RustToolkit.Desktop.Services;

public sealed record GeneShare(char Gene, double Share);

public static class GeneticsCalculator
{
    public const string GeneOrder = "GYHWX";

    public static char Cycle(char gene)
    {
        var index = GeneOrder.IndexOf(char.ToUpperInvariant(gene));
        if (index < 0)
        {
            return 'G';
        }

        return GeneOrder[(index + 1) % GeneOrder.Length];
    }

    public static string Normalize(string genes)
    {
        var cleaned = new string(genes
            .Where(character => GeneOrder.Contains(char.ToUpperInvariant(character)))
            .Select(char.ToUpperInvariant)
            .ToArray());
        if (cleaned.Length >= 6)
        {
            return cleaned[..6];
        }

        return cleaned.PadRight(6, 'X');
    }

    public static IReadOnlyList<IReadOnlyList<GeneShare>> SlotShares(IReadOnlyList<string> genomes)
    {
        var plants = genomes.Select(Normalize).ToList();
        var slots = new List<IReadOnlyList<GeneShare>>(6);
        for (var slot = 0; slot < 6; slot++)
        {
            if (plants.Count == 0)
            {
                slots.Add([]);
                continue;
            }

            var counts = plants
                .GroupBy(genome => genome[slot])
                .ToDictionary(group => group.Key, group => group.Count());
            slots.Add(GeneOrder
                .Where(counts.ContainsKey)
                .Select(gene => new GeneShare(gene, counts[gene] / (double)plants.Count))
                .OrderByDescending(share => share.Share)
                .ThenBy(share => GeneOrder.IndexOf(share.Gene))
                .ToList());
        }

        return slots;
    }

    public static string ExpectedGenome(IReadOnlyList<string> genomes)
    {
        var shares = SlotShares(genomes);
        var letters = new char[6];
        for (var slot = 0; slot < 6; slot++)
        {
            letters[slot] = shares[slot].Count == 0 ? 'X' : shares[slot][0].Gene;
        }

        return new string(letters);
    }

    public static double TargetChance(IReadOnlyList<string> genomes, string target)
    {
        var plants = genomes.Select(Normalize).ToList();
        if (plants.Count == 0)
        {
            return 0;
        }

        var goal = Normalize(target);
        var chance = 1d;
        for (var slot = 0; slot < 6; slot++)
        {
            var matches = plants.Count(genome => genome[slot] == goal[slot]);
            chance *= matches / (double)plants.Count;
        }

        return chance;
    }

    public static IReadOnlyList<string> PlantsNeeded(IReadOnlyList<string> genomes)
    {
        var kept = genomes.Select(Normalize).ToList();
        if (kept.Count <= 1)
        {
            return kept;
        }

        var expected = ExpectedGenome(kept);
        var changed = true;
        while (changed)
        {
            changed = false;
            for (var index = 0; index < kept.Count; index++)
            {
                var trial = kept.Where((_, plantIndex) => plantIndex != index).ToList();
                if (trial.Count > 0 && ExpectedGenome(trial) == expected)
                {
                    kept.RemoveAt(index);
                    changed = true;
                    break;
                }
            }
        }

        return kept;
    }

    public static string FormatChance(double chance)
    {
        if (chance <= 0 || chance < 0.0001)
        {
            return "<0.01%";
        }

        return chance.ToString("0.##%", System.Globalization.CultureInfo.InvariantCulture);
    }
}
