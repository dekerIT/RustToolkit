namespace RustToolkit.Desktop.Models;

public sealed class PictureChip
{
    public required string Name { get; init; }
    public required string Image { get; init; }
    public string Quantity { get; init; } = "×1";

    public string ImageUri => $"pack://application:,,,/Assets/Items/{Image}.png";
}

public sealed class MonumentPuzzle
{
    public required string Name { get; init; }
    public required string Tier { get; init; }
    public required string Image { get; init; }
    public required string Needs { get; init; }
    public required string Radiation { get; init; }
    public required string Reward { get; init; }
    public required IReadOnlyList<PictureChip> Bring { get; init; }
    public required IReadOnlyList<PictureChip> Loot { get; init; }
    public required IReadOnlyList<string> Steps { get; init; }

    public string ImageUri => $"pack://application:,,,/Assets/Monuments/{Image}.png";

    public string TierLabel => Tier switch
    {
        "Green" => "Green card",
        "Blue" => "Blue card",
        "Red" => "Red card",
        _ => Tier,
    };
}

public static class MonumentPuzzleCatalog
{
    private static PictureChip Chip(string name, string image, string quantity) =>
        new() { Name = name, Image = image, Quantity = quantity };

    private static readonly PictureChip Green = Chip("Green keycard", "keycard-green", "×1");
    private static readonly PictureChip Blue = Chip("Blue keycard", "keycard-blue", "×1");
    private static readonly PictureChip Red = Chip("Red keycard", "keycard-red", "×1");
    private static readonly PictureChip Fuse = Chip("Electric fuse", "fuse", "×1");
    private static readonly PictureChip TwoFuses = Chip("Electric fuse", "fuse", "×2");
    private static readonly PictureChip Page = Chip("Blueprint page", "blueprint-page", "×1");
    private static readonly PictureChip TwoPages = Chip("Blueprint page", "blueprint-page", "×2");
    private static readonly PictureChip ThreePages = Chip("Blueprint page", "blueprint-page", "×3");
    private static readonly PictureChip TwoBooks = Chip("Blueprint book", "blueprint-book", "×2");
    private static readonly PictureChip Book = Chip("Blueprint book", "blueprint-book", "×1");
    private static readonly PictureChip TwoCrates = Chip("Crate", "crate-normal", "×2");
    private static readonly PictureChip HarborCrates = Chip("Crate", "crate-normal", "×1–2");
    private static readonly PictureChip SewerCrates = Chip("Crate", "crate-normal", "×9");
    private static readonly PictureChip WaterCrates = Chip("Crate", "crate-normal", "×6");
    private static readonly PictureChip TrainCrates = Chip("Crate", "crate-normal", "×7–9");
    private static readonly PictureChip AirfieldCrates = Chip("Crate", "crate-normal", "×7");
    private static readonly PictureChip Crate = Chip("Crate", "crate-normal", "×1");
    private static readonly PictureChip ThreeElite = Chip("Elite crate", "crate-elite", "×3");
    private static readonly PictureChip FourElite = Chip("Elite crate", "crate-elite", "×4");
    private static readonly PictureChip Elite = Chip("Elite crate", "crate-elite", "×1");
    private static readonly PictureChip Military = Chip("Military crate", "crate-military", "×1");
    private static readonly PictureChip TwoDiesel = Chip("Diesel", "diesel", "×2");
    private static readonly PictureChip Diesel = Chip("Diesel", "diesel", "×1");
    private static readonly PictureChip Hazmat = Chip("Hazmat", "hazmat", "×1");
    private static readonly PictureChip Snowmobile = Chip("Snowmobile", "snowmobile", "×1");

    public static IReadOnlyList<MonumentPuzzle> All { get; } =
    [
        new()
        {
            Name = "Sewer Branch",
            Tier = "Green",
            Image = "sewer-branch",
            Needs = "1 green card, 1 electric fuse",
            Radiation = "Low, about 3 to 11",
            Reward = "Blue card, a blueprint page, and the largest green loot room",
            Bring = [Green, Fuse],
            Loot = [Blue, Page, SewerCrates],
            Steps =
            [
                "Put the fuse in the box inside the red warehouse and flip the switch beside it.",
                "Go down into the sewer and follow the tunnel under the monument.",
                "Swipe the green door. The blue card is inside with the crates.",
            ],
        },
        new()
        {
            Name = "Satellite Dish",
            Tier = "Green",
            Image = "satellite-dish",
            Needs = "1 green card, 1 electric fuse",
            Radiation = "Up to about 11",
            Reward = "Blue card, a blueprint page, 2 crates",
            Bring = [Green, Fuse],
            Loot = [Blue, Page, TwoCrates],
            Steps =
            [
                "Put the fuse in the shack that has no card reader.",
                "Flip the switch outside that shack.",
                "Swipe green at the second shack and take the blue card.",
            ],
        },
        new()
        {
            Name = "Harbor",
            Tier = "Green",
            Image = "harbor",
            Needs = "1 green card, 1 electric fuse",
            Radiation = "None",
            Reward = "Blue card and 1 or 2 crates",
            Bring = [Green, Fuse],
            Loot = [Blue, HarborCrates],
            Steps =
            [
                "On Small Harbor the puzzle building is mid-dock, opposite the red hangar. On Large Harbor it sits on the edge of the port.",
                "Slot the fuse and flip the switch next to the box.",
                "Swipe the green door. The blue card is on the desk.",
            ],
        },
        new()
        {
            Name = "Radtown",
            Tier = "Green",
            Image = "radtown",
            Needs = "1 green card, 1 electric fuse",
            Radiation = "High. Wear a hazmat.",
            Reward = "Blue card, a blueprint page, 2 crates",
            Bring = [Green, Fuse, Hazmat],
            Loot = [Blue, Page, TwoCrates],
            Steps =
            [
                "At the garage, put the fuse in the box on the left side and hit the switch.",
                "Climb the stairs. The green door is on the right of the upper room.",
                "Swipe and loot the table.",
            ],
        },
        new()
        {
            Name = "Dome",
            Tier = "Green",
            Image = "dome",
            Needs = "1 green card, 1 electric fuse",
            Radiation = "Tiny, up to about 11",
            Reward = "Blue card, a blueprint page, crates, diesel, and a recycler in the room",
            Bring = [Green, Fuse],
            Loot = [Blue, Page, TwoCrates, TwoDiesel],
            Steps =
            [
                "Put the fuse in the box at the base of the dome.",
                "Swipe the green door.",
                "Loot the room and scrap on the recycler before you leave.",
            ],
        },
        new()
        {
            Name = "Ferry Terminal",
            Tier = "Green",
            Image = "ferry-terminal",
            Needs = "1 green card, 1 electric fuse. A spare green card often sits on a desk by the recycler.",
            Radiation = "None",
            Reward = "Blue card, a blueprint page, 2 crates",
            Bring = [Green, Fuse],
            Loot = [Blue, Page, TwoCrates],
            Steps =
            [
                "Put the fuse in the box in the shack on the left.",
                "Flip the switch behind that box.",
                "Swipe green at the shack on the far side.",
            ],
        },
        new()
        {
            Name = "Water Treatment",
            Tier = "Blue",
            Image = "water-treatment",
            Needs = "1 blue card, 1 electric fuse",
            Radiation = "Usually none in the puzzle, spikes elsewhere up to about 26",
            Reward = "Red card, 2 blueprint pages, about 6 crates",
            Bring = [Blue, Fuse],
            Loot = [Red, TwoPages, WaterCrates],
            Steps =
            [
                "At the central warehouse, turn the wheel to open the free room. No card.",
                "Upstairs, by the repair bench, put the fuse in the box.",
                "Cross the balcony to the recycler building and swipe blue on the second floor.",
                "Take the red card, then flip the switch by the desk to get out.",
            ],
        },
        new()
        {
            Name = "Train Yard",
            Tier = "Blue",
            Image = "train-yard",
            Needs = "1 blue card, 1 electric fuse, hazmat",
            Radiation = "About 11 to 26",
            Reward = "Red card, blueprint pages, and a large crate room. Scientists guard the switches.",
            Bring = [Blue, Fuse, Hazmat],
            Loot = [Red, TwoPages, TrainCrates],
            Steps =
            [
                "Flip the generator switch in the recycler building. The timer starts.",
                "Climb the switch tower and flip the second switch at the top.",
                "Put the fuse in the box in the main building.",
                "Swipe blue and take the red card off the desk.",
            ],
        },
        new()
        {
            Name = "Power Plant",
            Tier = "Blue",
            Image = "power-plant",
            Needs = "1 green card, 1 blue card, 1 electric fuse",
            Radiation = "Up to about 52",
            Reward = "Red card and 3 blueprint pages. Heavy fuses are a separate power-grid puzzle.",
            Bring = [Green, Blue, Fuse, Hazmat],
            Loot = [Red, ThreePages],
            Steps =
            [
                "In the three-storey building opposite the broken cooling tower, flip the generator switch under the second staircase.",
                "Hit the second switch in the slanted shed on the north-west side. That starts the green door timer.",
                "Swipe green on the first floor of the main building.",
                "Flip the last switch, then fuse the box on the third-floor storage, right-hand corner.",
                "Swipe blue by the stairwell.",
            ],
        },
        new()
        {
            Name = "Airfield",
            Tier = "Blue",
            Image = "airfield",
            Needs = "1 green card, 1 blue card, 2 electric fuses",
            Radiation = "About 11",
            Reward = "Red card, 2 blueprint pages, diesel, and crates. Scientists hold the armory.",
            Bring = [Green, Blue, TwoFuses],
            Loot = [Red, TwoPages, Diesel, AirfieldCrates],
            Steps =
            [
                "Fuse and switch the box on the first floor of the office building.",
                "Drop into the tunnel between the hangars and swipe green.",
                "On the far side of the armory, insert the second fuse.",
                "Swipe blue around the corner.",
            ],
        },
        new()
        {
            Name = "Arctic Research Base",
            Tier = "Blue",
            Image = "arctic-base",
            Needs = "1 blue card. No fuse. Snow maps only.",
            Radiation = "About 3 to 11",
            Reward = "Red card, crates, and the snowmobile in the second garage",
            Bring = [Blue],
            Loot = [Red, Crate, Snowmobile],
            Steps =
            [
                "Swipe blue at one garage and take the red card from the back.",
                "Swipe the same card at the other garage for the snowmobile.",
            ],
        },
        new()
        {
            Name = "Military Tunnels",
            Tier = "Red",
            Image = "military-tunnels",
            Needs = "Green, blue, and red cards, plus 1 electric fuse",
            Radiation = "About 11 to 26",
            Reward = "Elite crates and blueprint books. The readers stay powered for about two minutes.",
            Bring = [Green, Blue, Red, Fuse, Hazmat],
            Loot = [Elite, Book],
            Steps =
            [
                "Insert the fuse and flip the timer switch beside it.",
                "Swipe green at the storage door across the tracks.",
                "Swipe blue at the laboratory door further in.",
                "Swipe red at the last door.",
            ],
        },
        new()
        {
            Name = "Launch Site",
            Tier = "Red",
            Image = "launch-site",
            Needs = "1 green card, 1 red card, 2 electric fuses",
            Radiation = "About 11 to 52",
            Reward = "3 elite crates and 2 blueprint books. Bradley patrols the yard.",
            Bring = [Green, Red, TwoFuses, Hazmat],
            Loot = [ThreeElite, TwoBooks],
            Steps =
            [
                "Flip the timed switch by the rocket scaffolding, cross the gantry, and press the button at the far end.",
                "At the building by the three fuel silos, open the green door, insert a fuse, and flip the switch.",
                "Through the door near the two blue containers, insert the second fuse and flip that switch.",
                "Swipe red at the main warehouse.",
            ],
        },
        new()
        {
            Name = "Missile Silo",
            Tier = "Red",
            Image = "missile-silo",
            Needs = "1 red card. No fuse.",
            Radiation = "About 26, up to about 81. Bring pills.",
            Reward = "4 elite crates and 2 blueprint books across six floors",
            Bring = [Red, Hazmat],
            Loot = [FourElite, TwoBooks],
            Steps =
            [
                "Swipe red in the tower and press the button.",
                "Drop through the blast hatch while it is open. You have about 20 seconds.",
                "Clear down to level 1 and leave through the blast doors with the red button.",
            ],
        },
        new()
        {
            Name = "Oil Rig",
            Tier = "Red",
            Image = "oil-rig-large",
            Needs = "Green, blue, and red cards. No fuse. Both rigs are already powered.",
            Radiation = "None on the decks",
            Reward = "Military and elite crates. The locked crate does not need a card.",
            Bring = [Green, Blue, Red],
            Loot = [Elite, Military],
            Steps =
            [
                "On Large: green room on level 3, blue on level 4, red on level 6.",
                "On Small: the same three cards, stacked in a shorter tower.",
                "A swipe on a dead reader still spends the card. These readers are live, so swipe only the door you mean to open.",
            ],
        },
    ];
}
