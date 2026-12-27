using Sarcio.Domain.Assets;
using static Sarcio.Domain.Assets.AssetCategory;

namespace Sarcio.Infrastructure.Persistence.Assets;

/// <summary>
/// Sample assets for development: every machine named in <see cref="WorkRequests.SampleWorkRequests"/>, with the
/// same names, so requests can be linked to it later.
/// </summary>
internal static class SampleAssets
{
    public static IReadOnlyList<Asset> Create() =>
    [
        new("PRS-01", "Press 1", Press, "Press Shop", "Amada", "HFE 100", "AM-21-0457", "Emergency stop replaced in 2025."),
        new("PRS-02", "Press 2", Press, "Press Shop", "Amada", "HFE 100", "AM-21-0458", null),
        new("PRS-03", "Press 3", Press, "Press Shop", "Amada", "HFE 220", "AM-23-1102", "Hydraulic system serviced every 6 months."),
        new("CNC-L1", "CNC Lathe 1", Cnc, "Machining", "Haas", "ST-10", "HS-3104871", null),
        new("CNC-L2", "CNC Lathe 2", Cnc, "Machining", "Haas", "ST-20", "HS-3109925", null),
        new("CNC-M1", "CNC Mill 1", Cnc, "Machining", "Haas", "VF-2", "HS-1188402", "Coolant pump is a spare part we keep in stock."),
        new("CNC-M2", "CNC Mill 2", Cnc, "Machining", "Haas", "VF-4", "HS-1190317", null),
        new("CNV-A", "Conveyor A", Conveyor, "Assembly", "Dorner", "3200 Series", "DR-88213", "Infeed to assembly stations 1 to 6."),
        new("CNV-B", "Conveyor B", Conveyor, "Assembly", "Dorner", "3200 Series", "DR-88214", null),
        new("CMP-02", "Compressor 2", Compressor, "Utility Room", "Atlas Copco", "GA 30", "AC-API-664120", "Backup for Compressor 1."),
        new("PKG-01", "Packaging Line", Packaging, "Packaging", "Pro Mach", null, null, "Labeller, sealer and three rollers."),
        new("WLD-04", "Welding Cell 4", Welding, "Welding", "Lincoln Electric", "Power Wave R450", "LE-U1210904", null),
        new("RBT-01", "Robot Cell 1", Robot, "Assembly", "Fanuc", "M-20iD/25", "FN-E129431", null),
        new("RBT-02", "Robot Cell 2", Robot, "Assembly", "Fanuc", "LR Mate 200iD", "FN-E131876", "Vacuum gripper on the end of arm."),
        new("OVN-01", "Oven 1", Oven, "Heat Treat", "Despatch", "LBB2-27", "DS-160822", "Runs up to 260 °C."),
        new("PNT-01", "Paint Booth", Facility, "Finishing", null, null, null, "Exhaust fan filters changed monthly."),
        new("ASM-BAY", "Assembly Bay", Facility, "Assembly", null, null, null, "Lighting, power drops and air lines for the bay."),
        new("SHP-DOCK", "Shipping Dock", Facility, "Shipping", null, null, null, "Dock doors, forklift chargers and the floor scale."),
    ];
}
