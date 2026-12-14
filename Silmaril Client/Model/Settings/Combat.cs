using CommunityToolkit.Mvvm.ComponentModel;
using Silmaril_Client.Model.Game;
using System.Text.Json.Serialization;

namespace Silmaril_Client.Model.Settings;

public partial class Combat : ObservableObject
{
    [ObservableProperty] public partial Melee Melee { get; set; } = new();
    [ObservableProperty] public partial Ranged Ranged { get; set; } = new();
    [ObservableProperty] public partial Weaponskill Weaponskill { get; set; } = new();
    [ObservableProperty] public partial Script Script { get; set; } = new();
    [ObservableProperty] public partial Burst Burst { get; set; } = new();
    [ObservableProperty] public partial Skillchain Skillchain { get; set; } = new();
}
public partial class Melee : ObservableObject
{
    [JsonIgnore] public const string Source = "Combat (Melee)";
    [ObservableProperty] public partial bool Enable { get; set; }
    [ObservableProperty] public partial bool Active { get; set; }
    [ObservableProperty] public partial bool Advanced { get; set; }
    [ObservableProperty] public partial bool TargetMode { get; set; }
    [ObservableProperty] public partial string Assist { get; set; } = string.Empty;
    [ObservableProperty] public partial bool ClaimID { get; set; }
    [ObservableProperty] public partial bool Weakened { get; set; }
    [ObservableProperty] public partial bool LockOn { get; set; }
    [ObservableProperty] public partial bool TetherDisengage { get; set; }
    [ObservableProperty] public partial bool TetherAssist { get; set; }
    [ObservableProperty] public partial bool SmartTarget { get; set; }
    [ObservableProperty] public partial double ClaimDelay { get; set; }
    [ObservableProperty] public partial double TimeOut { get; set; } = 30;
}
public partial class Ranged : ObservableObject
{
    [JsonIgnore] public const string Source = "Combat (Ranged)";
    [ObservableProperty] public partial bool Enable { get; set; }
    [ObservableProperty] public partial bool Active { get; set; }
    [ObservableProperty] public partial bool Advanced { get; set; }
}
public partial class Weaponskill : ObservableObject
{
    [JsonIgnore] public const string Source = "Combat (Weaponskill)";
    [ObservableProperty] public partial bool Enable { get; set; }
    [ObservableProperty] public partial bool Active { get; set; }
    [ObservableProperty] public partial bool Advanced { get; set; }
}
public partial class Script : ObservableObject
{
    [JsonIgnore] public const string Source = "Combat (Script)";
    [ObservableProperty] public partial bool Enable { get; set; }
    [ObservableProperty] public partial bool Active { get; set; }
    [ObservableProperty] public partial bool Advanced { get; set; }
}
public partial class Burst : ObservableObject
{
    [JsonIgnore] public const string Source = "Combat (Burst)";
    [ObservableProperty] public partial bool Enable { get; set; }
    [ObservableProperty] public partial bool Active { get; set; }
    [ObservableProperty] public partial bool Advanced { get; set; }
}
public partial class Skillchain : ObservableObject
{
    [JsonIgnore] public const string Source = "Combat (Skillchain)";
    [ObservableProperty] public partial bool Enable { get; set; }
    [ObservableProperty] public partial bool Active { get; set; }
    [ObservableProperty] public partial bool Advanced { get; set; }
}