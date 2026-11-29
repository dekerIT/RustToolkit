namespace RustToolkit.Desktop.Models;

public sealed record CraftingStep(
    string ShortName,
    string DisplayName,
    long Batches,
    long ProducedAmount,
    int WorkbenchLevelRequired,
    int Depth);

public sealed record CraftingMaterial(string ShortName, string DisplayName, long Amount);

public sealed class CraftingCalculation
{
    public List<CraftingStep> Steps { get; } = [];
    public Dictionary<string, CraftingMaterial> Materials { get; } = new(StringComparer.OrdinalIgnoreCase);
    public int WorkbenchLevelRequired { get; set; }
    public long RequestedAmount { get; set; }
    public long ProducedAmount { get; set; }
}
