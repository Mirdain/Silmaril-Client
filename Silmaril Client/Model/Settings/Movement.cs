using CommunityToolkit.Mvvm.ComponentModel;
using System.Text.Json.Serialization;

namespace Silmaril_Client.Model.Settings;

public partial class Movement : ObservableObject
{
    public static string[] Position { get; } =
    [
        "Any",
        "Front",
        "Front Right",
        "Right",
        "Back Right",
        "Back",
        "Back Left",
        "Left",
        "Front Left",
        "East",
        "Northeast",
        "North",
        "Northwest",
        "West",
        "Southwest",
        "South",
        "Southeast",
    ];
    [ObservableProperty] public partial Tether Tether { get; set; } = new();
    [ObservableProperty] public partial Follow Follow { get; set; } = new();
    [ObservableProperty] public partial Battle Battle { get; set; } = new();
    [ObservableProperty] public partial CampSite CampSite { get; set; } = new();
    [ObservableProperty] public partial Navigation Navigation { get; set; } = new();
}
public partial class Tether : ObservableObject
{
    [JsonIgnore] public const string Source= "Tether";
    [ObservableProperty] public partial bool Enable { get; set; }
    [ObservableProperty] public partial bool Active { get; set; }
    [ObservableProperty] public partial bool Advanced { get; set; }
    [ObservableProperty] public partial string Name { get; set; } = string.Empty;
    [ObservableProperty] public partial float Distance { get; set; } = 1;
    [ObservableProperty] public partial bool EnableFacing { get; set; }
    [ObservableProperty] public partial bool FaceAway { get; set; }
    [ObservableProperty] public partial bool Interruptions { get; set; } = true;
    [ObservableProperty] public partial bool Limit { get; set; } = true;
    [ObservableProperty] public partial int LimitDistance { get; set; } = 250;
}
public partial class Follow : ObservableObject
{
    [JsonIgnore] public const string Source = "Movement (Follow)";
    [ObservableProperty] public partial bool Enable { get; set; }
    [ObservableProperty] public partial bool Active { get; set; }
    [ObservableProperty] public partial bool Advanced { get; set; }
    [ObservableProperty] public partial string Name { get; set; } = string.Empty;
    [ObservableProperty] public partial float MinDistance { get; set; } = 0;
    [ObservableProperty] public partial float MaxDistance { get; set; } = 1.5f;
    [ObservableProperty] public partial bool Interruptions { get; set; }
    [ObservableProperty] public partial bool EnableFacing { get; set; }
    [ObservableProperty] public partial bool FaceAway { get; set; }
    [ObservableProperty] public partial bool DisableCombat { get; set; }
    [ObservableProperty] public partial string Direction { get; set; } = "Any";
    [ObservableProperty] public partial float Tolerance { get; set; } = 3;
}
public partial class Battle : ObservableObject
{
    [JsonIgnore] public const string Source = "Movement (Combat)";
    [ObservableProperty] public partial bool Enable { get; set; }
    [ObservableProperty] public partial bool Active { get; set; }
    [ObservableProperty] public partial bool Advanced { get; set; }
    [ObservableProperty] public partial bool TargetMode { get; set; }
    [ObservableProperty] public partial bool MovementMode { get; set; }
    [ObservableProperty] public partial string Assist { get; set; } = string.Empty;
    [ObservableProperty] public partial float MinDistance { get; set; } = 0;
    [ObservableProperty] public partial float MaxDistance { get; set; } = 4f;
    [ObservableProperty] public partial float Tolerance { get; set; } = 3;
    [ObservableProperty] public partial bool Interruptions { get; set; }
    [ObservableProperty] public partial bool EnableFacing { get; set; } = true;
    [ObservableProperty] public partial bool FaceAway { get; set; }
    [ObservableProperty] public partial bool DisableCombat { get; set; }
    [ObservableProperty] public partial string Direction { get; set; } = "Any";

}
public partial class CampSite : ObservableObject
{
    [JsonIgnore] public const string Source = "Movement (Camp Site)";
    [ObservableProperty] public partial bool Enable { get; set; }
    [ObservableProperty] public partial bool Active { get; set; }
    [ObservableProperty] public partial bool Advanced { get; set; }
}
public partial class Navigation : ObservableObject
{
    [JsonIgnore] public const string Source = "Movement (Navigation)";
    [ObservableProperty] public partial bool Enable { get; set; }
    [ObservableProperty] public partial bool Active { get; set; }
    [ObservableProperty] public partial bool Advanced { get; set; }
}