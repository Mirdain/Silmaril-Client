using CommunityToolkit.Mvvm.ComponentModel;

namespace Silmaril_Client.Model.Game;

public partial class Member : ObservableObject
{
    public string Name { get; set; } = string.Empty;
    public string Index { get; set; } = string.Empty;
    public string ID { get; set; } = string.Empty;
    public string Target { get; set; } = string.Empty;
    public float Size { get; set; }
    public bool Trust { get; set; }
    public bool Local { get; set; }
    public Vitals Vitals { get; set; } = new();
    public Status Status { get; set; } = new();
    public State State { get; set; } = new();
    public Position Position { get; set; } = new();
    public Jobs Jobs { get; set; } = new();
    public List<Buff> Buffs { get; set; } = [];
    public Pet? Pet { get; set; }
}
public partial class Vitals : ObservableObject
{
    [ObservableProperty] public partial int HP { get; set; }
    [ObservableProperty] public partial int HPP { get; set; }
    [ObservableProperty] public partial int MP { get; set; }
    [ObservableProperty] public partial int MPP { get; set; }
    [ObservableProperty] public partial int TP { get; set; }
}