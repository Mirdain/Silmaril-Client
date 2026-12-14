using CommunityToolkit.Mvvm.ComponentModel;

namespace Silmaril_Client.Model.Game;

public partial class Spell : ObservableObject
{
    public bool Active { get; set; }
    [ObservableProperty] public partial double DisplayRecast { get; set; }
    public double Recast { get; set; }
    public string Type { get; set; } = string.Empty;
    public string ID { get; set; } = string.Empty;
    public string Name { get; set; } = string.Empty;
    public string JapaneseName { get; set; } = string.Empty;
    public string PartyName { get; set; } = string.Empty;
    public string Prefix { get; set; } = string.Empty;
    public int MP { get; set; }
    public int Range { get; set; }
    public int Requirements { get; set; }
    public int AoERange { get; set; }
    public int TargetShape { get; set; }
    public int Cursor { get; set; }
    public int Duration { get; set; }
    public bool Learnable { get; set; }
    public int BluePoints { get; set; }
    public double CastSpeed { get; set; }
    public float X { get; set; } //Geo Ground Target
    public float Y { get; set; } //Geo Ground Target
    public float Z { get; set; } //Geo Ground Target
    public Target Target { get; set; } = new();
    public Element Element { get; set; } = new();
    public Skill Skill { get; set; } = new();
    public List<Buff> Buff { get; set; } = [];
    public List<Buff> Overwrites { get; set; } = [];
    public Dictionary<string, int> Levels { get; set; } = [];
}