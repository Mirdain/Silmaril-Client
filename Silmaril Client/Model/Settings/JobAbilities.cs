using CommunityToolkit.Mvvm.ComponentModel;
using System.Text.Json.Serialization;

namespace Silmaril_Client.Model.Settings;

//Allows Serializing/Deserializing of classes to .json
[JsonDerivedType(typeof(None), typeDiscriminator: "None")]
[JsonDerivedType(typeof(Warrior), typeDiscriminator: "Warrior")]
[JsonDerivedType(typeof(Monk), typeDiscriminator: "Monk")]
[JsonDerivedType(typeof(WhiteMage), typeDiscriminator: "White Mage")]
[JsonDerivedType(typeof(BlackMage), typeDiscriminator: "Black Mage")]
[JsonDerivedType(typeof(RedMage), typeDiscriminator: "Red Mage")]
[JsonDerivedType(typeof(Thief), typeDiscriminator: "Thief")]
[JsonDerivedType(typeof(Paladin), typeDiscriminator: "Paladin")]
[JsonDerivedType(typeof(DarkKnight), typeDiscriminator: "Dark Knight")]
[JsonDerivedType(typeof(Beastmaster), typeDiscriminator: "Beastmaster")]
[JsonDerivedType(typeof(Bard), typeDiscriminator: "Bard")]
[JsonDerivedType(typeof(Ranger), typeDiscriminator: "Ranger")]
[JsonDerivedType(typeof(Samurai), typeDiscriminator: "Samurai")]
[JsonDerivedType(typeof(Ninja), typeDiscriminator: "Ninja")]
[JsonDerivedType(typeof(Dragoon), typeDiscriminator: "Dragoon")]
[JsonDerivedType(typeof(Summoner), typeDiscriminator: "Summoner")]
[JsonDerivedType(typeof(BlueMage), typeDiscriminator: "Bluemage")]
[JsonDerivedType(typeof(Corsair), typeDiscriminator: "Corsair")]
[JsonDerivedType(typeof(Puppetmaster), typeDiscriminator: "Puppetmaster")]
[JsonDerivedType(typeof(Dancer), typeDiscriminator: "Dancer")]
[JsonDerivedType(typeof(Scholar), typeDiscriminator: "Scholar")]
[JsonDerivedType(typeof(Geomancer), typeDiscriminator: "Geomancer")]
[JsonDerivedType(typeof(RuneFencer), typeDiscriminator: "Rune Fencer")]
[JsonDerivedType(typeof(Monipulator), typeDiscriminator: "Monipulator")]
public partial class JobBase : ObservableObject
{
    [ObservableProperty] public partial bool Advanced { get; set; }
}
public partial class ScholarSpell : ObservableObject
{
    [ObservableProperty] public partial string Name { get; set; } = string.Empty;
    [ObservableProperty] public partial bool? Accession { get; set; }
    [ObservableProperty] public partial bool? Perpetuance { get; set; }
    [ObservableProperty] public partial bool? Force { get; set; }
}
public partial class JobAbilities : ObservableObject
{
    [JsonIgnore] public const string SourceMain = "Job Abilities (Main)";
    [JsonIgnore] public const string SourceSub = "Job Abilities (Sub)";
    [ObservableProperty] public partial Job Main { get; set; } = new();
    [ObservableProperty] public partial Job Sub { get; set; } = new();
}
public partial class Job : ObservableObject
{
    [ObservableProperty] public partial bool Enable { get; set; }
    [ObservableProperty] public partial bool Active { get; set; }
    [ObservableProperty] public partial string? Name { get; set; }
    [ObservableProperty] public partial JobBase? Settings { get; set; }
}
public partial class None : JobBase
{
}
public partial class Warrior : JobBase
{
}
public partial class Monk : JobBase
{ 
}
public partial class WhiteMage : JobBase
{
    [ObservableProperty] public partial bool EnableAfflatusSolace { get; set; }
    [ObservableProperty] public partial bool EnableAfflatusMisery { get; set; }
    [ObservableProperty] public partial bool EnableDivineCaress { get; set; }
    [ObservableProperty] public partial bool EnableDivineSeal { get; set; }
    [ObservableProperty] public partial bool EnableMartyr { get; set; }
    [ObservableProperty] public partial int MartyrThreshold { get; set; } = 15;
    [ObservableProperty] public partial string MartyrName { get; set; } = string.Empty;
    [ObservableProperty] public partial bool EnableDevotion { get; set; }
    [ObservableProperty] public partial int DevotionThreshold { get; set; } = 15;
    [ObservableProperty] public partial string DevotionName { get; set; } = string.Empty;
}
public partial class BlackMage : JobBase
{
}
public partial class RedMage : JobBase
{
    [ObservableProperty] public partial bool EnableConvert { get; set; }
    [ObservableProperty] public partial bool ConvertWeakened { get; set; }
    [ObservableProperty] public partial int ConvertMPThreshold { get; set; } = 15;
    [ObservableProperty] public partial int ConvertHPThreshold { get; set; } = 75;
    [ObservableProperty] public partial bool EnableComposure { get; set; }
    [ObservableProperty] public partial bool EnableSaboteur { get; set; }
    [ObservableProperty] public partial string SaboteurSpell { get; set; } = string.Empty;
    [ObservableProperty] public partial string SaboteurEnemy { get; set; } = string.Empty;
    [ObservableProperty] public partial bool EnableStymie { get; set; }
    [ObservableProperty] public partial string StymieSpell { get; set; } = string.Empty;
    [ObservableProperty] public partial string StymieEnemy { get; set; } = string.Empty;
}
public partial class Thief : JobBase
{
}
public partial class Paladin : JobBase
{
    [ObservableProperty] public partial bool Majesty { get; set; } = true;

}
public partial class DarkKnight : JobBase
{

}
public partial class Beastmaster : JobBase
{

}
public partial class Bard : JobBase
{

}
public partial class Ranger : JobBase
{

}
public partial class Samurai : JobBase
{

}
public partial class Ninja : JobBase
{

}
public partial class Dragoon : JobBase
{
}
public partial class Summoner : JobBase
{
}
public partial class BlueMage : JobBase
{
}
public partial class Corsair : JobBase
{
}
public partial class Puppetmaster : JobBase
{
}
public partial class Dancer : JobBase
{
}
public partial class Scholar : JobBase
{
    [ObservableProperty] public partial bool EnableTabulaRasa { get; set; }
    [ObservableProperty] public partial bool EnableLightArts { get; set; }
    [ObservableProperty] public partial bool EnableAddendumWhite { get; set; }
    [ObservableProperty] public partial bool EnableDarkArts { get; set; }
    [ObservableProperty] public partial bool EnableAddendumDark { get; set; }
    [ObservableProperty] public partial bool EnableSublimation { get; set; }
    [ObservableProperty] public partial bool SublimationStoreMode { get; set; }
    [ObservableProperty] public partial int SublimationThreshold { get; set; } = 15;
    [ObservableProperty]
    public partial ScholarSpell[] LightArts { get; set; } =
    [
        new() {Name = "Debuff Removal", Accession = false},
        new() {Name = "Cure III", Accession = false },
        new() {Name = "Cure IV", Accession = true },
        new() {Name = "Protect", Accession = true, Perpetuance = false, Force = true },
        new() {Name = "Shell", Accession = true, Perpetuance = false, Force = true },
        new() {Name = "Regen", Accession = true, Perpetuance = true, Force = true },
        new() {Name = "Phalanx", Accession = true, Perpetuance = true, Force = true },
        new() {Name = "Haste", Perpetuance = true, Force = false},
        new() {Name = "Flurry", Perpetuance = false, Force = false},
        new() {Name = "Refresh", Perpetuance = false, Force = false},
        new() {Name = "Adloquium", Accession = true, Perpetuance = true, Force = true },
        new() {Name = "Sandstorm", Accession = false, Perpetuance = false, Force = false},
        new() {Name = "Rainstorm", Accession = false, Perpetuance = false, Force = false},
        new() {Name = "Windstorm", Accession = false, Perpetuance = false, Force = false},
        new() {Name = "Firestorm", Accession = false, Perpetuance = false, Force = false},
        new() {Name = "Hailstorm", Accession = false, Perpetuance = false, Force = false},
        new() {Name = "Thunderstorm", Accession = false, Perpetuance = false, Force = false},
        new() {Name = "Voidstorm", Accession = false, Perpetuance = false, Force = false},
        new() {Name = "Aurorastorm", Accession = false, Perpetuance = false, Force = false},
        new() {Name = "Stoneskin", Accession = true, Perpetuance = false, Force = false},
        new() {Name = "Enspell", Accession = true, Perpetuance = true, Force = true},
        new() {Name = "Blink", Accession = true, Perpetuance = false, Force = false},
        new() {Name = "Aquaveil", Accession = false, Perpetuance = false, Force = false},
        new() {Name = "Bar-Status", Accession = true, Perpetuance = true, Force = true},
        new() {Name = "Bar-Element", Accession = true, Perpetuance = true, Force = true},
        new() {Name = "Animus Minuo", Accession = false, Perpetuance = true, Force = false},
        new() {Name = "Animus Augeo", Perpetuance = true, Force = false},
    ];
    [ObservableProperty]
    public partial ScholarSpell[] DarkArts { get; set; } =
    [
        new() { Name = "Klimaform", Accession = false, Force = false },
    ];
}
public partial class Geomancer : JobBase
{
}
public partial class RuneFencer : JobBase
{
}
public partial class Monipulator : JobBase
{
}