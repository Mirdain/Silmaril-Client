using CommunityToolkit.Mvvm.ComponentModel;

namespace Silmaril_Client.Model.Game;

public partial class NPC : ObservableObject
{
    [ObservableProperty] public partial string Name { get; set; } = string.Empty;
    [ObservableProperty] public partial string ID { get; set; } = string.Empty;
    [ObservableProperty] public partial string Index { get; set; } = string.Empty;
    [ObservableProperty] public partial string Spawn { get; set; } = string.Empty;
    [ObservableProperty] public partial int HPP { get; set; }
    public Position Position { get; set; } = new();
    public Status Status { get; set; } = new();
    public List<Buff> Buffs { get; set; } = [];
    public DateTime DoorTime { get; set; }
}