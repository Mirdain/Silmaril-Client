using CommunityToolkit.Mvvm.ComponentModel;

namespace Silmaril_Client.Model.Game;

public partial class Item : ObservableObject
{
    public string ID { get; set; } = string.Empty;
    public string Name { get; set; } = string.Empty;
    [ObservableProperty] public partial string Slot { get; set; } = string.Empty;
    [ObservableProperty] public partial string Count { get; set; } = string.Empty;
    [ObservableProperty] public partial string Status { get; set; } = string.Empty;
    [ObservableProperty] public partial string Bazaar { get; set; } = string.Empty;
    public string LongName { get; set; } = string.Empty;
    public string PluralName { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public string JapaneseName { get; set; } = string.Empty;
    public string JapaneseLongName { get; set; } = string.Empty;
    public string JapaneseDescription { get; set; } = string.Empty;
    public string Category { get; set; } = string.Empty;
    public string AmmoType { get; set; } = string.Empty;
    public string RangeType { get; set; } = string.Empty;
    public int Stack { get; set; }
    public int Level { get; set; }
    public string EquipSlot { get; set; } = string.Empty;
    public int Type { get; set; }
    public int Damage { get; set; }
    public int Delay { get; set; }
    public int MaxCharges { get; set; }
    public int CastTime { get; set; }
    public int ItemLevel { get; set; }
    public int CastDelay { get; set; }
    public int RecastDelay { get; set; }
    public int SuperiorLevel { get; set; }
    public int ShieldSize { get; set; }
    public string Art { get; set; } = string.Empty;
    public bool[] Flags { get; set; } = [];
    public bool[] Jobs { get; set; } = [];
    public bool[] Races { get; set; } = [];
    public Dictionary<string, string> Monstrosity { get; set; } = [];
    public Target Target { get; set; } = new();
    public Skill Skill { get; set; } = new();
}