using CommunityToolkit.Mvvm.ComponentModel;
using System.Collections.ObjectModel;
using System.Text.Json.Serialization;

namespace Silmaril_Client.Model.Settings;

public partial class Enhancing : ObservableObject
{
    [JsonIgnore] public const string SourceHigh = "Enhancing (High Priority)";
    [JsonIgnore] public const string SourceNormal = "Enhancing (Normal Priority)";
    [JsonIgnore] public const string SourceLow = "Enhancing (Low Priority)";
    [JsonIgnore]
    public static ObservableCollection<EnhancingList> JobList { get; } =
    [
        //Red Mage
        new()
        {
            Name = "Red Mage",
            StormSpell = "Aurorastorm",
            Reraise = true,
            Haste = true,
            Protect = true,
            Shell = true,
            Refresh = true,
            Storms = true,
            Phalanx = true,
            Aquaveil = true,
            Auspice = true,
            BoostGain = true,
            BarElement = true,
            BarStatus = true,
            Spikes = true,
            Stoneskin = true,
            Blink = true,
            Enspell = true,
        },
        //White Mage
        new()
        {
            Name = "White Mage",
            StormSpell = "Aurorastorm",
            Reraise = true,
            Haste = true,
            Protect = true,
            Shell = true,
            Refresh = true,
            Storms = true,
            Aquaveil = true,
            Phalanx = true,
            Regen = true,
            Auspice = true,
            BoostGain = true,
            BarElement = true,
            BarStatus = true,
            Spikes = true,
            Stoneskin = true,
            Blink = true,
        },
        //Scholar
        new()
        {
            Name = "Scholar",
            StormSpell = "Aurorastorm",
            Reraise = true,
            Haste = true,
            Protect = true,
            Shell = true,
            Storms = true,
            Aquaveil = true,
            Phalanx = true,
            Regen = true,
            Auspice = true,
            BoostGain = true,
            BarElement = true,
            BarStatus = true,
            Spikes = true,
            Stoneskin = true,
            Blink = true,
            AnimusMinuo = true,
            Enspell = true,
        },
        //Paladin
        new()
        {
            Name = "Paladin",
            Haste = true,
            Protect = true,
            Shell = true,
            Refresh = true,
            Aquaveil = true,
            Crusade = true,
            Reprisal = true,
            Phalanx = true,
            Regen = true,
            Auspice = true,
            BoostGain = true,
            BarElement = true,
            BarStatus = true,
            Enspell = true,
        },
        //Rune Fencer
        new()
        {
            Name = "Rune Fencer",
            Reraise = true,
            Haste = true,
            Protect = true,
            Shell = true,
            Refresh = true,
            Aquaveil = true,
            Phalanx = true,
            Regen = true,
            Auspice = true,
            BoostGain = true,
            BarElement = true,
            BarStatus = true,
            Spikes = true,
        },
        //Geomancer
        new()
        {
            Name = "Geomancer",
            StormSpell = "Aurorastorm",
            Reraise = true,
            Haste = true,
            Protect = true,
            Shell = true,
            Refresh = true,
            Aquaveil = true,
            Phalanx = true,
            Stoneskin = true,
            Auspice = true,
            BoostGain = true,
            BarElement = true,
            BarStatus = true,
        },
        //Blue Mage
        new()
        {
            Name = "Blue Mage",
            Reraise = true,
            Haste = true,
            Protect = true,
            Shell = true,
            Refresh = true,
            Aquaveil = true,
            Auspice = true,
            BoostGain = true,
            BarElement = true,
            BarStatus = true,
        },
        //Summoner
        new()
        {
            Name = "Summoner",
            Reraise = true,
            Haste = true,
            Protect = true,
            Shell = true,
            Refresh = true,
            Aquaveil = true,
            Phalanx = true,
            Stoneskin = true,
            Blink = true,
            Auspice = true,
            BoostGain = true,
            BarElement = true,
            BarStatus = true,
        },
        //Black Mage
        new()
        {
            Name = "Black Mage",
            Haste = true,
            Protect = true,
            Shell = true,
            Refresh = true,
            AnimusMinuo = true,
            Auspice = true,
            BoostGain = true,
            BarElement = true,
            BarStatus = true,
        },
        //Monk
        new()
        {
            Name = "Monk",
            Haste = true,
            Protect = true,
            Shell = true,
            Phalanx = true,
            Regen = true,
            Auspice = true,
            BoostGain = true,
            BarElement = true,
            BarStatus = true,
        },
        //Dark Knight
        new()
        {
            Name = "Dark Knight",
            Haste = true,
            Protect = true,
            Shell = true,
            Refresh = true,
            Phalanx = true,
            Regen = true,
            Auspice = true,
            BoostGain = true,
            BarElement = true,
            BarStatus = true,
        },
        //Warrior
        new()
        {
            Name = "Warrior",
            Haste = true,
            Protect = true,
            Shell = true,
            Phalanx = true,
            Regen = true,
            Auspice = true,
            BoostGain = true,
            BarElement = true,
            BarStatus = true,
        },
        //Bard
        new()
        {
            Name = "Bard",
            Haste = true,
            Protect = true,
            Shell = true,
            Phalanx = true,
            Regen = true,
            Auspice = true,
            BoostGain = true,
            BarElement = true,
            BarStatus = true,
        },
        //Thief
        new()
        {
            Name = "Thief",
            Haste = true,
            Protect = true,
            Shell = true,
            Phalanx = true,
            Auspice = true,
            BoostGain = true,
            BarElement = true,
            BarStatus = true,
        },
        //Dancer
        new()
        {
            Name = "Dancer",
            Haste = true,
            Protect = true,
            Shell = true,
            Phalanx = true,
            Auspice = true,
            BoostGain = true,
            BarElement = true,
            BarStatus = true,
        },
        //Corsair
        new()
        {
            Name = "Corsair",
            Haste = true,
            Protect = true,
            Shell = true,
            Phalanx = true,
            Auspice = true,
            BoostGain = true,
            BarElement = true,
            BarStatus = true,
        },
        //Ranger
        new()
        {
            Name = "Ranger",
            Haste = true,
            Protect = true,
            Shell = true,
            Phalanx = true,
            Auspice = true,
            BoostGain = true,
            BarElement = true,
            BarStatus = true,
        },
        //Dragoon
        new()
        {
            Name = "Dragoon",
            Haste = true,
            Protect = true,
            Shell = true,
            Phalanx = true,
            Auspice = true,
            BoostGain = true,
            BarElement = true,
            BarStatus = true,
        },
        //Samurai
        new()
        {
            Name = "Samurai",
            Haste = true,
            Protect = true,
            Shell = true,
            Phalanx = true,
            Auspice = true,
            BoostGain = true,
            BarElement = true,
            BarStatus = true,
        },
        //Ninja
        new()
        {
            Name = "Ninja",
            Haste = true,
            Utsusemi = true,
            Protect = true,
            Shell = true,
            Phalanx = true,
            Regen = true,
            Auspice = true,
            BoostGain = true,
            BarElement = true,
            BarStatus = true,
        },
        //Beastmaster
        new()
        {
            Name = "Beastmaster",
            Haste = true,
            Protect = true,
            Shell = true,
            Phalanx = true,
            Auspice = true,
            BoostGain = true,
            BarElement = true,
            BarStatus = true,
        },
        //Puppetmaster
        new()
        {
            Name = "Puppetmaster",
            Haste = true,
            Protect = true,
            Shell = true,
            Phalanx = true,
            Auspice = true,
            BoostGain = true,
            BarElement = true,
            BarStatus = true,
        },
        //Monipulator
        new()
        {
            Name = "Monipulator",
        },
        //Default
        new()
        {
            Name = "Default",
            Haste = true,
            Protect = true,
            Shell = true,
            Phalanx = true,
            Auspice = true,
            BoostGain = true,
            BarElement = true,
            BarStatus = true,
            Regen = true,
        },
        //Unknown
        new()
        {
            Name = "Unknown",
            Haste = true,
            Protect = true,
            Shell = true,
            Phalanx = true,
            Auspice = true,
            BoostGain = true,
            BarElement = true,
            BarStatus = true,
            Regen = true,
        },
    ];
    [ObservableProperty] public partial AdvancedEnhancing AdvancedEnhancing { get; set; } = new();
    [ObservableProperty] public partial OptionEnhancing OptionEnhancing { get; set; } = new();
    [ObservableProperty] public partial bool EnableAdvanced { get; set; }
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
public partial class AdvancedEnhancing : ObservableObject
{
    [ObservableProperty] public partial bool Enable { get; set; }
    [ObservableProperty] public partial bool Party { get; set; } = true;
    [ObservableProperty] public partial bool Party2 { get; set; }
    [ObservableProperty] public partial bool Party3 { get; set; }
    /// <summary>
    /// False is White List Mode and True is Black List
    /// </summary>
    [ObservableProperty] public partial bool BlackListMode { get; set; }
    public ObservableCollection<EnhancingList> PriorityList { get; set; } = [];
}
public partial class OptionEnhancing : ObservableObject
{
    [ObservableProperty] public partial int RefreshTime { get; set; } = 30;
    [ObservableProperty] public partial bool ForceEnspellII { get; set; }
    [ObservableProperty] public partial bool ForceBoostSpell { get; set; }
    [ObservableProperty] public partial bool ForceBarspell { get; set; }
    [ObservableProperty] public partial bool ForceAuspice { get; set; }
    [ObservableProperty] public partial int UtsusemiLevel { get; set; } = 0;
    [ObservableProperty] public partial int UtsusemiIchiTime { get; set; } = 0;
    [ObservableProperty] public partial int UtsusemiNiTime { get; set; } = 0;
    [ObservableProperty] public partial int UtsusemiSanTime { get; set; } = 0;
    [ObservableProperty] public partial string BoostGain { get; set; } = "STR";
    [ObservableProperty] public partial string BarElement { get; set; } = "Fire";
    [ObservableProperty] public partial string BarStatus { get; set; } = "Sleep";
    [ObservableProperty] public partial string Enspell { get; set; } = "Fire";
    [ObservableProperty] public partial string Spikes { get; set; } = "Ice";
}
public partial class EnhancingList : ObservableObject
{
    [ObservableProperty] public partial string Name { get; set; } = string.Empty;
    [ObservableProperty] public partial string StormSpell { get; set; } = string.Empty;
    [ObservableProperty] public partial bool Reraise { get; set; }
    [ObservableProperty] public partial bool Haste { get; set; }
    [ObservableProperty] public partial bool Flurry { get; set; }
    [ObservableProperty] public partial bool Refresh { get; set; }
    [ObservableProperty] public partial bool Utsusemi { get; set; }
    [ObservableProperty] public partial bool Protect { get; set; }
    [ObservableProperty] public partial bool Shell { get; set; }
    [ObservableProperty] public partial bool Reprisal { get; set; }
    [ObservableProperty] public partial bool Regen { get; set; }
    [ObservableProperty] public partial bool Phalanx { get; set; }
    [ObservableProperty] public partial bool Adloquium { get; set; }
    [ObservableProperty] public partial bool Blink { get; set; }
    [ObservableProperty] public partial bool Aquaveil { get; set; }
    [ObservableProperty] public partial bool Klimaform { get; set; }
    [ObservableProperty] public partial bool Stoneskin { get; set; }
    [ObservableProperty] public partial bool Temper { get; set; }
    [ObservableProperty] public partial bool Auspice { get; set; }
    [ObservableProperty] public partial bool BoostGain { get; set; }
    [ObservableProperty] public partial bool Enspell { get; set; }
    [ObservableProperty] public partial bool Spikes { get; set; }
    [ObservableProperty] public partial bool BarElement { get; set; }
    [ObservableProperty] public partial bool BarStatus { get; set; }
    [ObservableProperty] public partial bool Storms { get; set; }
    [ObservableProperty] public partial bool Crusade { get; set; }
    [ObservableProperty] public partial bool AnimusAugeo { get; set; }
    [ObservableProperty] public partial bool AnimusMinuo { get; set; }
}