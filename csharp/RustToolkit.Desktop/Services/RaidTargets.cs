using RustToolkit.Desktop.Models;

namespace RustToolkit.Desktop.Services;

public sealed class RaidTarget
{
    public string Name { get; init; } = string.Empty;
    public string Section { get; init; } = "items";
    public string PageSlug { get; init; } = string.Empty;
    public string? IconUrl { get; init; }
}

public static class RaidTargets
{
    private static readonly string[] BuildingGrades = ["twig", "wood", "stone", "metal", "armored"];

    private static readonly string[] BuildingPieces =
    [
        "foundation",
        "foundation-triangle",
        "foundation-steps",
        "floor",
        "floor-triangle",
        "floor-frame",
        "floor-triangle-frame",
        "wall",
        "wall-doorway",
        "wall-window",
        "wall-frame",
        "wall-half",
        "wall-low",
        "roof",
        "roof-triangle",
        "ramp",
        "block-stair-lshape",
        "block-stair-ushape",
        "block-stair-spiral",
        "block-stair-spiral-triangle",
    ];

    private static readonly string[] BoatPieces =
    [
        "boat-floor",
        "boat-floor-frame",
        "boat-floor-triangle",
        "boat-floor-triangle-frame",
        "boat-hull-square",
        "boat-hull-triangle",
        "boat-stair",
        "boat-wall",
        "boat-wall-doorway",
        "boat-wall-window",
        "boat-wall-low",
        "boat-wall-low-barrier",
        "boat-wall-low-cannon",
    ];

    private static readonly string[] ItemShortNames =
    [
        "door.hinged.wood",
        "door.hinged.metal",
        "door.hinged.toptier",
        "door.double.hinged.wood",
        "door.double.hinged.metal",
        "door.double.hinged.toptier",
        "door.hinged.boat.wood",
        "medieval.door.hinged.metal",
        "medieval.door.double.hinged.metal",
        "door.double.hinged.bardoors",
        "door.hinged.industrial.a",
        "wall.frame.garagedoor",
        "industrial.garagedoor",
        "floor.ladder.hatch",
        "floor.ladder.hatch.toptier",
        "floor.triangle.ladder.hatch",
        "floor.triangle.ladder.hatch.toptier",
        "wall.window.bars.wood",
        "wall.window.bars.metal",
        "wall.window.bars.toptier",
        "wall.window.glass.reinforced",
        "shutter.metal.embrasure.a",
        "shutter.metal.embrasure.b",
        "shutter.wood.a",
        "wall.frame.shopfront",
        "wall.frame.shopfront.metal",
        "wall.external.high",
        "wall.external.high.stone",
        "wall.external.high.adobe",
        "wall.external.high.legacy",
        "wall.external.high.ice",
        "gates.external.high.wood",
        "gates.external.high.stone",
        "gates.external.high.adobe",
        "gates.external.high.legacy",
        "wall.frame.fence",
        "wall.frame.fence.gate",
        "wall.frame.cell",
        "wall.frame.cell.gate",
        "wall.frame.netting",
        "wall.ice.wall",
        "barricade.concrete",
        "barricade.wood",
        "barricade.wood.cover",
        "barricade.woodwire",
        "barricade.stone",
        "barricade.metal",
        "barricade.medieval",
        "barricade.sandbags",
        "autoturret",
        "industrial.autoturret",
        "flameturret",
        "guntrap",
        "samsite",
        "cupboard.tool",
        "spikes.floor",
        "watchtower.wood",
        "legacy.shelter.wood",
    ];

    public static List<RaidTarget> Build(RustHelpCatalog? catalog)
    {
        var targets = new List<RaidTarget>();
        foreach (var grade in BuildingGrades)
        {
            foreach (var piece in BuildingPieces)
            {
                var slug = $"{grade}-{piece}";
                targets.Add(new RaidTarget
                {
                    Name = DisplayName(slug),
                    Section = "building",
                    PageSlug = slug,
                });
            }
        }

        foreach (var slug in BoatPieces)
        {
            targets.Add(new RaidTarget
            {
                Name = DisplayName(slug),
                Section = "building",
                PageSlug = slug,
            });
        }

        if (catalog is not null)
        {
            var wanted = new HashSet<string>(ItemShortNames, StringComparer.OrdinalIgnoreCase);
            foreach (var item in catalog.Items)
            {
                if (!wanted.Contains(item.ShortName) || item.DisplayName.StartsWith('#'))
                {
                    continue;
                }

                var slug = item.PageSlug;
                if (string.IsNullOrWhiteSpace(slug))
                {
                    continue;
                }

                targets.Add(new RaidTarget
                {
                    Name = item.DisplayName,
                    Section = "items",
                    PageSlug = slug,
                    IconUrl = item.IconUrl,
                });
            }
        }

        return targets
            .OrderBy(target => target.Name, StringComparer.CurrentCultureIgnoreCase)
            .ToList();
    }

    private static string DisplayName(string slug)
    {
        var words = slug.Split('-', StringSplitOptions.RemoveEmptyEntries)
            .Select(word => word switch
            {
                "lshape" => "L-shape",
                "ushape" => "U-shape",
                _ => char.ToUpperInvariant(word[0]) + word[1..],
            });
        return string.Join(' ', words);
    }
}
