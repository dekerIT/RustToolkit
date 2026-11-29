using RustToolkit.Desktop.Models;
using RustToolkit.Desktop.Services;
using Xunit;

namespace RustToolkit.Tests;

public sealed class RecyclingOutputCalculatorTests
{
    [Fact]
    public void Scales_marked_quantities_and_ignores_the_input_column()
    {
        var item = Item(
            Row(
                Cell("Item", Entry("Assault Rifle", "×1")),
                Cell("Recycler", Entry("High Quality Metal", "×1,250"))));

        var result = RecyclingOutputCalculator.Calculate(item, quantity: 2, safeZone: false);

        var line = Assert.Single(result.Lines);
        Assert.Equal("High Quality Metal", line.Name);
        Assert.Equal(2500, line.Low);
        Assert.Equal(2500, line.High);
    }

    [Fact]
    public void Keeps_ranges_instead_of_gluing_the_digits_together()
    {
        var item = Item(Row(Cell("Recycler", Entry("Metal Fragments", "1-2"))));

        var result = RecyclingOutputCalculator.Calculate(item, quantity: 2, safeZone: false);

        var line = Assert.Single(result.Lines);
        Assert.Equal(2, line.Low);
        Assert.Equal(4, line.High);
    }

    [Fact]
    public void Ignores_percentages_and_recycled_from_sections()
    {
        var item = new RustHelpItemDetails
        {
            Sections =
            [
                new RustHelpItemSection
                {
                    Name = "Recycling",
                    Rows = [Row(Cell("Recycler", Entry("Gears", "50%")))],
                },
                new RustHelpItemSection
                {
                    Name = "Recycled From",
                    Rows = [Row(Cell("Recycler", Entry("Gears", "×40")))],
                },
            ],
        };

        var result = RecyclingOutputCalculator.Calculate(item, quantity: 1, safeZone: false);

        Assert.Empty(result.Lines);
        Assert.Equal("No recycling data.", result.Summary);
    }

    [Fact]
    public void Uses_the_listed_safe_zone_column_without_scaling_it_again()
    {
        var item = Item(
            Row(
                Cell("Recycler", Entry("Gears", "×10")),
                Cell("Safe Zone Recycler", Entry("Gears", "×4"))));

        var safe = RecyclingOutputCalculator.Calculate(item, quantity: 1, safeZone: true);
        var normal = RecyclingOutputCalculator.Calculate(item, quantity: 1, safeZone: false);

        Assert.Equal(4, Assert.Single(safe.Lines).Low);
        Assert.Equal(10, Assert.Single(normal.Lines).Low);
        Assert.Contains("listed for this item", safe.Note, StringComparison.Ordinal);
    }

    [Fact]
    public void Estimates_safe_zone_output_when_the_page_has_no_safe_zone_column()
    {
        var item = Item(Row(Cell("Recycler", Entry("Springs", "×10"))));

        var result = RecyclingOutputCalculator.Calculate(item, quantity: 1, safeZone: true);

        Assert.Equal(6, Assert.Single(result.Lines).Low);
        Assert.Contains("60%", result.Note, StringComparison.Ordinal);
    }

    private static RustHelpItemDetails Item(params RustHelpSectionRow[] rows) =>
        new()
        {
            Sections = [new RustHelpItemSection { Name = "Recycling", Rows = [.. rows] }],
        };

    private static RustHelpSectionRow Row(params RustHelpSectionCell[] cells) =>
        new() { Cells = [.. cells] };

    private static RustHelpSectionCell Cell(string label, params RustHelpSectionEntry[] entries) =>
        new() { Label = label, Entries = [.. entries] };

    private static RustHelpSectionEntry Entry(string name, string quantity) =>
        new() { Name = name, Quantity = quantity };
}
