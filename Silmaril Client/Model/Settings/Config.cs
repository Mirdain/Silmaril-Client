using CommunityToolkit.Mvvm.ComponentModel;
using System.Text.Json.Serialization;

namespace Silmaril_Client.Model.Settings;

[JsonSourceGenerationOptions(WriteIndented = true)]
[JsonSerializable(typeof(Config))]
public partial class ConfigJSON : JsonSerializerContext { }
public partial class Config : ObservableObject
{
    [ObservableProperty] public partial string Name { get; set; } = string.Empty;
    [ObservableProperty] public partial string Display { get; set; } = "No Profile";
    [JsonIgnore][ObservableProperty] public partial string FilePath { get; set; }
    [ObservableProperty] public partial string File { get; set; }
    [ObservableProperty] public partial string Version { get; set; }
    [ObservableProperty] public partial bool Locked { get; set; }
    [ObservableProperty] public partial Priority Priority { get; set; } = new();
    [ObservableProperty] public partial Movement Movement { get; set; } = new();
    [ObservableProperty] public partial Combat Combat { get; set; } = new();
    [ObservableProperty] public partial Healing Healing { get; set; } = new();
    [ObservableProperty] public partial Debuff Debuff { get; set; } = new();
    [ObservableProperty] public partial Enhancing Enhancing { get; set; } = new();
    [ObservableProperty] public partial JobAbilities JobAbilities { get; set; } = new();
    [ObservableProperty] public partial Fighting Fighting { get; set; } = new();
    [ObservableProperty] public partial Scripts Scripts { get; set; } = new();
    [ObservableProperty] public partial SettingOptions Options { get; set; } = new();
}