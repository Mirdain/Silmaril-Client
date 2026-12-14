using CommunityToolkit.Mvvm.ComponentModel;
using System.Collections.ObjectModel;
using System.Text.Json.Serialization;

namespace Silmaril_Client.Model.Settings;

public partial class Debuff : ObservableObject
{
    [JsonIgnore] public static ObservableCollection<DebuffList> JobList { get; } =
    [
        new() {Name = "White Mage",},
        new() {Name = "Scholar",},
        new() {Name = "Paladin",},
        new() {Name = "Red Mage",},
        new() {Name = "Rune Fencer",},
        new() {Name = "Geomancer",},
        new() {Name = "Bard",},
        new() {Name = "Blue Mage",},
        new() {Name = "Summoner",},
        new() {Name = "Black Mage",},
        new() {Name = "Corsair", Silence = false,},
        new() {Name = "Dark Knight",},
        new() {Name = "Monk", Silence = false },
        new() {Name = "Warrior", Silence = false,},
        new() {Name = "Thief", Silence = false,},
        new() {Name = "Dancer", Silence = false,},
        new() {Name = "Ranger", Silence = false,},
        new() {Name = "Dragoon", Silence = false,},
        new() {Name = "Samurai", Silence = false,},
        new() {Name = "Ninja",},
        new() {Name = "Beastmaster", Silence = false },
        new() {Name = "Puppetmaster", Silence = false},
        new() {Name = "Monipulator",},
        new() {Name = "Default",},
        new() {Name = "Unknown",},
    ];
    [JsonIgnore] public const string SourceHigh = "Debuff (High Priority)";
    [JsonIgnore] public const string SourceNormal = "Debuff (Normal Priority)";
    [JsonIgnore] public const string SourceLow = "Debuff (Low Priority)";
    [ObservableProperty] public partial AdvancedDebuff AdvancedDebuff { get; set; } = new();
    [ObservableProperty] public partial bool EnableHighPriority { get; set; }
    [ObservableProperty] public partial bool ActiveHighPriority { get; set; }
    [ObservableProperty] public partial bool EnableNormalPriority { get; set; }
    [ObservableProperty] public partial bool ActiveNormalPriority { get; set; }
    [ObservableProperty] public partial bool EnableLowPriority { get; set; }
    [ObservableProperty] public partial bool ActiveLowPriority { get; set; }
    public ObservableCollection<string> Unassigned { get; set; } = [];
    public ObservableCollection<string> HighPriority { get; set; } = [];
    public ObservableCollection<string> NormalPriority { get; set; } = [];
    public ObservableCollection<string> LowPriority { get; set; } = [];
}
public partial class AdvancedDebuff : ObservableObject
{
    [ObservableProperty] public partial bool Enable { get; set; }
    [ObservableProperty] public partial bool Party { get; set; } = true;
    [ObservableProperty] public partial bool Party2 { get; set; }
    [ObservableProperty] public partial bool Party3 { get; set; }
    /// <summary>
    /// False is White List Mode and True is Black List
    /// </summary>
    [ObservableProperty] public partial bool BlackListMode { get; set; }
    public ObservableCollection<DebuffList> PriorityList { get; set; } = [];
}
public partial class DebuffList : ObservableObject
{
    [ObservableProperty] public partial string Name { get; set; } = string.Empty;
    [ObservableProperty] public partial bool Sleep { get; set; } = true;
    [ObservableProperty] public partial bool Lullaby { get; set; } = true;
    [ObservableProperty] public partial bool Paralysis { get; set; } = true;
    [ObservableProperty] public partial bool Silence { get; set; } = true;
    [ObservableProperty] public partial bool Slow { get; set; } = true;
    [ObservableProperty] public partial bool Elegy { get; set; } = true;
    [ObservableProperty] public partial bool Amnesia { get; set; } = true;
    [ObservableProperty] public partial bool Poison { get; set; } = true;
    [ObservableProperty] public partial bool Blindness { get; set; } = true;
    [ObservableProperty] public partial bool Disease { get; set; } = true;
    [ObservableProperty] public partial bool Bind { get; set; } = true;
    [ObservableProperty] public partial bool Weight { get; set; } = true;
    [ObservableProperty] public partial bool Addle { get; set; } = true;
    [ObservableProperty] public partial bool Plague { get; set; } = true;
    [ObservableProperty] public partial bool Dia { get; set; } = true;
    [ObservableProperty] public partial bool Bio { get; set; } = true;
    [ObservableProperty] public partial bool MaxHPDown { get; set; } = true;
    [ObservableProperty] public partial bool MaxMPDown { get; set; } = true;
    [ObservableProperty] public partial bool MaxTPDown { get; set; } = true;
    [ObservableProperty] public partial bool Doom { get; set; } = true;
    [ObservableProperty] public partial bool Curse { get; set; } = true;
    [ObservableProperty] public partial bool Petrification { get; set; } = true;
    [ObservableProperty] public partial bool Flash { get; set; } = true;
    [ObservableProperty] public partial bool Burn { get; set; } = true;
    [ObservableProperty] public partial bool Frost { get; set; } = true;
    [ObservableProperty] public partial bool Choke { get; set; } = true;
    [ObservableProperty] public partial bool Rasp { get; set; } = true;
    [ObservableProperty] public partial bool Shock { get; set; } = true;
    [ObservableProperty] public partial bool Drown { get; set; } = true;
    [ObservableProperty] public partial bool Requiem { get; set; } = true;
    [ObservableProperty] public partial bool Nocturne { get; set; } = true;
    [ObservableProperty] public partial bool Helix { get; set; } = true;
    [ObservableProperty] public partial bool STRDown { get; set; } = true;
    [ObservableProperty] public partial bool DEXDown { get; set; } = true;
    [ObservableProperty] public partial bool VITDown { get; set; } = true;
    [ObservableProperty] public partial bool AGIDown { get; set; } = true;
    [ObservableProperty] public partial bool INTDown { get; set; } = true;
    [ObservableProperty] public partial bool MNDDown { get; set; } = true;
    [ObservableProperty] public partial bool CHRDown { get; set; } = true;
    [ObservableProperty] public partial bool Charm { get; set; } = true;
    [ObservableProperty] public partial bool InhibitTP { get; set; } = true;
    [ObservableProperty] public partial bool AccuracyDown { get; set; } = true;
    [ObservableProperty] public partial bool AttackDown { get; set; } = true;
    [ObservableProperty] public partial bool EvasionDown { get; set; } = true;
    [ObservableProperty] public partial bool DefenseDown { get; set; } = true;
    [ObservableProperty] public partial bool MagicEvasionDown { get; set; } = true;
    [ObservableProperty] public partial bool MagicDefDown { get; set; } = true;
    [ObservableProperty] public partial bool MagicAccDown { get; set; } = true;
    [ObservableProperty] public partial bool MagicAtkDown { get; set; } = true;
}