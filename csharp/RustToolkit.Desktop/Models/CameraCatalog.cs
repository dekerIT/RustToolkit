namespace RustToolkit.Desktop.Models;

public sealed class CameraSpot
{
    public required string Monument { get; init; }
    public required string Image { get; init; }
    public required IReadOnlyList<string> Codes { get; init; }
    public string Note { get; init; } = string.Empty;

    public string ImageUri => $"pack://application:,,,/Assets/Monuments/{Image}.png";
}

public static class CameraCatalog
{
    public static IReadOnlyList<CameraSpot> All { get; } =
    [
        new() { Monument = "Dome", Image = "dome", Codes = ["DOME1", "DOMETOP"] },
        new() { Monument = "Airfield", Image = "airfield", Codes = ["AIRFIELDHELIPAD"] },
        new() { Monument = "Small Oil Rig", Image = "oil-rig-small", Codes = ["OILRIG1DOCK", "OILRIG1HELI", "OILRIG1L1", "OILRIG1L2", "OILRIG1L3", "OILRIG1L4"] },
        new()
        {
            Monument = "Large Oil Rig",
            Image = "oil-rig-large",
            Codes = ["OILRIG2DOCK", "OILRIG2EXHAUST", "OILRIG2HELI", "OILRIG2L1", "OILRIG2L2", "OILRIG2L3A", "OILRIG2L3B", "OILRIG2L4", "OILRIG2L5", "OILRIG2L6A", "OILRIG2L6B", "OILRIG2L6C", "OILRIG2L6D"],
        },
        new() { Monument = "Missile Silo", Image = "missile-silo", Codes = ["SILOEXIT1", "SILOEXIT2", "SILOMISSILE", "SILOSHIPPING", "SILOTOWER"] },
        new() { Monument = "Ferry Terminal", Image = "ferry-terminal", Codes = ["FERRYDOCK", "FERRYLOGISTICS", "FERRYPARKING", "FERRYUTILITIES", "COBALT1"] },
        new() { Monument = "Radtown", Image = "radtown", Codes = ["RADTOWNAPARTMENTS", "RADTOWNHOUSE", "RADTOWNSBL"] },
        new() { Monument = "Outpost", Image = "outpost", Codes = ["COMPOUNDCHILL", "COMPOUNDCRUDE", "COMPOUNDMUSIC", "COMPOUNDSTREET"] },
        new() { Monument = "Bandit Camp", Image = "bandit-camp", Codes = ["CASINO", "TOWNWEAPONS", "AIRWOLF"] },
        new() { Monument = "Cargo Ship", Image = "cargo-ship", Codes = ["CARGODECK", "CARGOBRIDGE", "CARGOSTERN", "CARGOHOLD1", "CARGOHOLD2"] },
    ];
}
