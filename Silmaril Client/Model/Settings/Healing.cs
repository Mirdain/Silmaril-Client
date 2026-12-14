using CommunityToolkit.Mvvm.ComponentModel;
using System.Collections.ObjectModel;
using System.Text.Json.Serialization;

namespace Silmaril_Client.Model.Settings;

public partial class Healing : ObservableObject
{
    [ObservableProperty] public partial AdvancedHealing AdvancedHealing { get; set; } = new();
    [ObservableProperty] public partial Cure Cure { get; set; } = new();
    [ObservableProperty] public partial Curaga Curaga { get; set; } = new();
    [ObservableProperty] public partial Cura Cura { get; set; } = new();
    [ObservableProperty] public partial CuringWaltz CuringWaltz { get; set; } = new();
    [ObservableProperty] public partial DivineWaltz DivineWaltz { get; set; } = new();
    [ObservableProperty] public partial BlueMagicTarget BlueMagicTarget { get; set; } = new();
    [ObservableProperty] public partial BlueMagicAoE BlueMagicAoE { get; set; } = new();
    [ObservableProperty] public partial Raising Raising { get; set; } = new();
    [ObservableProperty] public partial Resting Resting { get; set; } = new();
}
public partial class AdvancedHealing : ObservableObject
{
    [JsonIgnore] public static ObservableCollection<string> JobList { get; } =
    [
        "Red Mage",
        "White Mage",
        "Scholar",
        "Paladin",
        "Rune Fencer",
        "Geomancer",
        "Blue Mage",
        "Summoner",
        "Black Mage",
        "Monk",
        "Dark Knight",
        "Warrior",
        "Bard",
        "Thief",
        "Dancer",
        "Corsair",
        "Ranger",
        "Dragoon",
        "Samurai",
        "Ninja",
        "Beastmaster",
        "Puppetmaster",
    ];
    [ObservableProperty] public partial bool Enable { get; set; }
    [ObservableProperty] public partial bool Party { get; set; } = true;
    [ObservableProperty] public partial bool Party2 { get; set; }
    [ObservableProperty] public partial bool Party3 { get; set; }
    /// <summary>
    /// False is White List Mode and True is Black List
    /// </summary>
    [ObservableProperty] public partial bool BlackListMode { get; set; }
    [ObservableProperty] public partial int Threshold { get; set; } = 85;
    [ObservableProperty] public partial int PromoteRate { get; set; } = 25;
    public ObservableCollection<string> PriorityList { get; set; } = [];
}
public partial class Cure : ObservableObject
{
    [JsonIgnore] public const string Source = "Healing (Cure)";
    [ObservableProperty] public partial bool Enable { get; set; }
    [ObservableProperty] public partial bool Active { get; set; }
    [ObservableProperty] public partial bool Advanced { get; set; }
    [ObservableProperty] public partial bool Bonus { get; set; }
    [ObservableProperty] public partial bool CureI { get; set; }
    [ObservableProperty] public partial bool CureII { get; set; }
    [ObservableProperty] public partial bool CureIII { get; set; }
    [ObservableProperty] public partial bool CureIV { get; set; }
    [ObservableProperty] public partial bool CureV { get; set; }
    [ObservableProperty] public partial bool CureVI { get; set; }
    [ObservableProperty] public partial int CureIPower { get; set; } = 65;
    [ObservableProperty] public partial int CureIIPower { get; set; } = 145;
    [ObservableProperty] public partial int CureIIIPower { get; set; } = 340;
    [ObservableProperty] public partial int CureIVPower { get; set; } = 640;
    [ObservableProperty] public partial int CureVPower { get; set; } = 780;
    [ObservableProperty] public partial int CureVIPower { get; set; } = 1010;
    [ObservableProperty] public partial int OverCure { get; set; } = 30;
    [ObservableProperty] public partial int Threshold { get; set; } = 75;
    [ObservableProperty] public partial int MND { get; set; } = 400;
    [ObservableProperty] public partial int VIT { get; set; } = 300;
    [ObservableProperty] public partial int Skill { get; set; } = 600;
    [ObservableProperty] public partial int CurePotencyI { get; set; } = 50;
    [ObservableProperty] public partial int CurePotencyII { get; set; } = 25;
    [ObservableProperty] public partial int Weather { get; set; } = 10;

}
public partial class Curaga : ObservableObject
{
    [JsonIgnore] public const string Source = "Healing (Curaga)";
    [ObservableProperty] public partial bool Enable { get; set; }
    [ObservableProperty] public partial bool Active { get; set; }
    [ObservableProperty] public partial bool Advanced { get; set; }
    [ObservableProperty] public partial bool Bonus { get; set; }
    [ObservableProperty] public partial bool CuragaI { get; set; }
    [ObservableProperty] public partial bool CuragaII { get; set; }
    [ObservableProperty] public partial bool CuragaIII { get; set; }
    [ObservableProperty] public partial bool CuragaIV { get; set; }
    [ObservableProperty] public partial bool CuragaV { get; set; }
    [ObservableProperty] public partial int CuragaIPower { get; set; } = 105;
    [ObservableProperty] public partial int CuragaIIPower { get; set; } = 220;
    [ObservableProperty] public partial int CuragaIIIPower { get; set; } = 450;
    [ObservableProperty] public partial int CuragaIVPower { get; set; } = 810;
    [ObservableProperty] public partial int CuragaVPower { get; set; } = 1140;
    [ObservableProperty] public partial int OverCure { get; set; } = 30;
    [ObservableProperty] public partial int Threshold { get; set; } = 75;
    [ObservableProperty] public partial int Targets { get; set; } = 2;
    [ObservableProperty] public partial int MND { get; set; } = 400;
    [ObservableProperty] public partial int VIT { get; set; } = 300;
    [ObservableProperty] public partial int Skill { get; set; } = 600;
    [ObservableProperty] public partial int CurePotencyI { get; set; } = 50;
    [ObservableProperty] public partial int CurePotencyII { get; set; } = 25;
    [ObservableProperty] public partial int Weather { get; set; } = 10;
}
public partial class Cura : ObservableObject
{
    [JsonIgnore] public const string Source = "Healing (Cura)";
    [ObservableProperty] public partial bool Enable { get; set; }
    [ObservableProperty] public partial bool Active { get; set; }
    [ObservableProperty] public partial bool Advanced { get; set; }
    [ObservableProperty] public partial bool Bonus { get; set; }
    [ObservableProperty] public partial bool CuraI { get; set; }
    [ObservableProperty] public partial bool CuraII { get; set; }
    [ObservableProperty] public partial bool CuraIII { get; set; }
    [ObservableProperty] public partial int CuraIPower { get; set; } = 220;
    [ObservableProperty] public partial int CuraIIPower { get; set; } = 450;
    [ObservableProperty] public partial int CuraIIIPower { get; set; } = 810;
    [ObservableProperty] public partial int OverCure { get; set; } = 30;
    [ObservableProperty] public partial int Threshold { get; set; } = 75;
    [ObservableProperty] public partial int Targets { get; set; } = 2;
    [ObservableProperty] public partial int MND { get; set; } = 400;
    [ObservableProperty] public partial int VIT { get; set; } = 300;
    [ObservableProperty] public partial int Skill { get; set; } = 600;
    [ObservableProperty] public partial int CurePotencyI { get; set; } = 50;
    [ObservableProperty] public partial int CurePotencyII { get; set; } = 25;
    [ObservableProperty] public partial int Weather { get; set; } = 10;
}                                                   
public partial class CuringWaltz : ObservableObject
{
    [JsonIgnore] public const string Source = "Healing (Curing Waltz)";
    [ObservableProperty] public partial bool Enable { get; set; }
    [ObservableProperty] public partial bool Active { get; set; }
    [ObservableProperty] public partial bool Advanced { get; set; }
    [ObservableProperty] public partial bool CuringI { get; set; }
    [ObservableProperty] public partial bool CuringII { get; set; }
    [ObservableProperty] public partial bool CuringIII { get; set; }
    [ObservableProperty] public partial bool CuringIV { get; set; }
    [ObservableProperty] public partial bool CuringV { get; set; }
    [ObservableProperty] public partial int CuringIPower { get; set; } = 145;
    [ObservableProperty] public partial int CuringIIPower { get; set; } = 340;
    [ObservableProperty] public partial int CuringIIIPower { get; set; } = 640;
    [ObservableProperty] public partial int CuringIVPower { get; set; } = 780;
    [ObservableProperty] public partial int CuringVPower { get; set; } = 1010;
    [ObservableProperty] public partial int OverCure { get; set; } = 30;
    [ObservableProperty] public partial int Threshold { get; set; } = 50;
    [ObservableProperty] public partial bool MainJob { get; set; }
    [ObservableProperty] public partial int CHR { get; set; } = 300;
    [ObservableProperty] public partial int JobPoints { get; set; } = 0;
    [ObservableProperty] public partial int Potency { get; set; } = 20;
}
public partial class DivineWaltz : ObservableObject
{
    [JsonIgnore] public const string Source = "Healing (Divine Waltz)";
    [ObservableProperty] public partial bool Enable { get; set; }
    [ObservableProperty] public partial bool Active { get; set; }
    [ObservableProperty] public partial bool Advanced { get; set; }
    [ObservableProperty] public partial bool DivineI { get; set; }
    [ObservableProperty] public partial bool DivineII { get; set; }
    [ObservableProperty] public partial int DivineIPower { get; set; } = 65;
    [ObservableProperty] public partial int DivineIIPower { get; set; } = 280;
    [ObservableProperty] public partial int OverCure { get; set; } = 30;
    [ObservableProperty] public partial int Threshold { get; set; } = 50;
    [ObservableProperty] public partial bool MainJob { get; set; }
    [ObservableProperty] public partial int Targets { get; set; } = 2;
    [ObservableProperty] public partial int CHR { get; set; } = 300;
    [ObservableProperty] public partial int JobPoints { get; set; } = 0;
    [ObservableProperty] public partial int Potency { get; set; } = 20;
}
public partial class BlueMagicAoE : ObservableObject
{
    [JsonIgnore] public const string Source = "Healing (Blue Magic AoE)";
    [ObservableProperty] public partial bool Enable { get; set; }
    [ObservableProperty] public partial bool Active { get; set; }
    [ObservableProperty] public partial bool Advanced { get; set; }
    [ObservableProperty] public partial bool Bonus { get; set; }
    
    [ObservableProperty] public partial bool HealingBreeze { get; set; }
    [ObservableProperty] public partial bool WhiteWind { get; set; }
    [ObservableProperty] public partial int HealingBreezePower { get; set; } = 180;
    [ObservableProperty] public partial int WhiteWindPower { get; set; } = 857;

    [ObservableProperty] public partial int OverCure { get; set; } = 30;
    [ObservableProperty] public partial int Threshold { get; set; } = 50;
    [ObservableProperty] public partial int Targets { get; set; } = 2;
    [ObservableProperty] public partial int Weather { get; set; } = 10;

}
public partial class BlueMagicTarget : ObservableObject
{
    [JsonIgnore] public const string Source = "Healing (Blue Magic)";
    [ObservableProperty] public partial bool Enable { get; set; }
    [ObservableProperty] public partial bool Active { get; set; }
    [ObservableProperty] public partial bool Advanced { get; set; }
    [ObservableProperty] public partial bool Bonus { get; set; }

    [ObservableProperty] public partial bool Pollen { get; set; } //Self Target
    [ObservableProperty] public partial bool Exuviation { get; set; } //Self Target
    [ObservableProperty] public partial bool WildCarrot { get; set; }
    [ObservableProperty] public partial bool MagicFruit { get; set; }
    [ObservableProperty] public partial bool PleniluneEmbrace { get; set; }

    [ObservableProperty] public partial int PollenPower { get; set; } = 34;
    [ObservableProperty] public partial int ExuviationPower { get; set; } = 80;

    [ObservableProperty] public partial int WildCarrotPower { get; set; } = 180;
    [ObservableProperty] public partial int MagicFruitPower { get; set; } = 560;
    [ObservableProperty] public partial int PleniluneEmbracePower { get; set; } = 560;


    [ObservableProperty] public partial int OverCure { get; set; } = 30;
    [ObservableProperty] public partial int Threshold { get; set; } = 50;
    [ObservableProperty] public partial int Weather { get; set; } = 10;
}
public partial class Raising : ObservableObject
{
    [JsonIgnore] public const string Source = "Healing (Raising)";
    [ObservableProperty] public partial bool Enable { get; set; }
    [ObservableProperty] public partial bool Active { get; set; }
    [ObservableProperty] public partial bool Advanced { get; set; }
    [ObservableProperty] public partial bool AcceptRaise { get; set; }
    [ObservableProperty] public partial bool RaiseI { get; set; }
    [ObservableProperty] public partial bool RaiseII { get; set; }
    [ObservableProperty] public partial bool RaiseIII { get; set; }
    [ObservableProperty] public partial bool Arise { get; set; }
    [ObservableProperty] public partial int MPThreshold { get; set; } = 25;
    [ObservableProperty] public partial bool Alliance { get; set; }
    [ObservableProperty] public partial bool Celerity { get; set; }
    [ObservableProperty] public partial bool DisableCombat { get; set; }
    [ObservableProperty] public partial string CombatName { get; set; } = string.Empty;
}
public partial class Resting : ObservableObject
{
    [JsonIgnore] public const string Source = "Healing (Resting)";
    [ObservableProperty] public partial bool Enable { get; set; }
    [ObservableProperty] public partial bool Active { get; set; }
    [ObservableProperty] public partial bool Advanced { get; set; }
    [ObservableProperty] public partial bool HPRest { get; set; }
    [ObservableProperty] public partial int HPThreshold { get; set; } = 10;
    [ObservableProperty] public partial bool MPRest { get; set; }
    [ObservableProperty] public partial int MPThreshold { get; set; } = 10;
}