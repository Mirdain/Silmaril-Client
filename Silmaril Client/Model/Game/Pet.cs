using CommunityToolkit.Mvvm.ComponentModel;

namespace Silmaril_Client.Model.Game;

public partial class Pet : ObservableObject
{
    [ObservableProperty] public partial string Name { get; set; } = string.Empty;
    [ObservableProperty] public partial string ID { get; set; } = string.Empty;
    [ObservableProperty] public partial string Index { get; set; } = string.Empty;
    [ObservableProperty] public partial string Target { get; set; } = string.Empty;
    [ObservableProperty] public partial float Size { get; set; }
    [ObservableProperty] public partial int HPP { get; set; }
    [ObservableProperty] public partial int TP { get; set; }
    public Status Status { get; set; } = new();
    public Position Position { get; set; } = new();
    public State State { get; set; } = new();
    public List<Buff> Buffs { get; set; } = [];
    public List<object> ActionList { get; set; } = [];
}