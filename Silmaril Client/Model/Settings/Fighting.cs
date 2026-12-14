using CommunityToolkit.Mvvm.ComponentModel;
using System.Collections.ObjectModel;
using System.Text.Json.Serialization;

namespace Silmaril_Client.Model.Settings;
public enum TargetMode
{
    Self,
    Player,
    Location,
}
public partial class Fighting : ObservableObject
{
    [JsonIgnore] public static string Source { get; } = "Fighting";
    [ObservableProperty] public partial bool Enable { get; set; }
    [ObservableProperty] public partial bool Advanced { get; set; }
    [ObservableProperty] public partial bool PassiveMode { get; set; }
    [ObservableProperty] public partial TargetMode TargetMode { get; set; }
    [ObservableProperty] public partial bool LimitMode { get; set; }
    [ObservableProperty] public partial string Assist { get; set; } = string.Empty;
    [ObservableProperty] public partial float X { get; set; }
    [ObservableProperty] public partial float Y { get; set; }
    [ObservableProperty] public partial float Z { get; set; }
    [ObservableProperty] public partial string Zone { get; set; } = string.Empty;
    [ObservableProperty] public partial string ZoneID { get; set; } = string.Empty;
    [ObservableProperty] public partial float LimitDistance { get; set; } = 15;
    [ObservableProperty] public partial int LimitEnemies { get; set; } = 1;
    [ObservableProperty] public partial float LimitHeight { get; set; } = 5;
    [ObservableProperty] public partial bool EnablePriorityList { get; set; }
    [ObservableProperty] public partial bool EnableBlackList { get; set; }
    [ObservableProperty] public partial bool EnableWhiteList { get; set; }
    [ObservableProperty] public partial ObservableCollection<string> PriorityList { get; set; } = [];
    [ObservableProperty] public partial ObservableCollection<string> BlackList { get; set; } = [];
    [ObservableProperty] public partial ObservableCollection<string> WhiteList { get; set; } = [];
}