using CommunityToolkit.Mvvm.ComponentModel;

namespace Silmaril_Client.Model.Game;

public partial class JobAbility : ObservableObject
{
    public bool Active { get; set; }
    [ObservableProperty] public partial double DisplayRecast { get; set; }
    public double Recast { get; set; }
    public string ID { get; set; } = string.Empty;
    public int Level { get; set; } //Monstrosity
    public string Name { get; set; } = string.Empty;
    public string JapaneseName { get; set; } = string.Empty;
    public int Duration { get; set; }
    public int MP { get; set; }
    public string Prefix { get; set; } = string.Empty;
    public int Range { get; set; }
    public int TP { get; set; }
    public string Type { get; set; } = string.Empty;
    public string Skillchain1 { get; set; } = string.Empty;
    public string Skillchain2 { get; set; } = string.Empty;
    public string Skillchain3 { get; set; } = string.Empty;
    public List<Buff> Buff { get; set; } = [];
    public List<Buff> OverWrites { get; set; } = [];
    public Target Target { get; set; } = new();
    public Element Element { get; set; } = new();
}