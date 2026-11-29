using RustToolkit.Desktop.Services;
using Xunit;

namespace RustToolkit.Tests;

public class GeneticsCalculatorTests
{
    [Fact]
    public void ExpectedGenome_PicksBetterGeneWhenSharesTie()
    {
        var plants = new[] { "GGYYHX", "YGYGWY" };

        Assert.Equal("GGYGHY", GeneticsCalculator.ExpectedGenome(plants));
    }

    [Fact]
    public void TargetChance_IsZeroWhenASlotHasNoMatchingGene()
    {
        var plants = new[] { "GGYYHX", "YGYGWY" };

        Assert.Equal(0, GeneticsCalculator.TargetChance(plants, "GGYYYY"));
        Assert.Equal("<0.01%", GeneticsCalculator.FormatChance(0));
    }

    [Fact]
    public void TargetChance_MultipliesSlotShares()
    {
        var plants = new[] { "GGYYYY", "GGYYYX" };

        Assert.Equal(0.5, GeneticsCalculator.TargetChance(plants, "GGYYYY"), 5);
        Assert.Equal("50%", GeneticsCalculator.FormatChance(0.5));
    }

    [Fact]
    public void PlantsNeeded_DropsACloneThatDoesNotChangeTheResult()
    {
        var plants = new[] { "GGYYYY", "GGYYYY", "XXXXXX" };

        var needed = GeneticsCalculator.PlantsNeeded(plants);

        Assert.Equal(["GGYYYY"], needed);
    }

    [Fact]
    public void Cycle_WalksEveryGene()
    {
        Assert.Equal("YHWXG", new string("GYHWX".Select(GeneticsCalculator.Cycle).ToArray()));
    }
}
