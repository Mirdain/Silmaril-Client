using CommunityToolkit.Mvvm.ComponentModel;
using System.Collections.ObjectModel;

namespace Silmaril_Client.Model.Game;

public partial class Enemy : ObservableObject
{
    [ObservableProperty] public partial string Name { get; set; } = string.Empty;
    [ObservableProperty] public partial string Index { get; set; } = string.Empty;
    [ObservableProperty] public partial string ID { get; set; } = string.Empty;
    [ObservableProperty] public partial string ClaimID { get; set; } = string.Empty;
    [ObservableProperty] public partial int HPP { get; set; }
    [ObservableProperty] public partial float Size { get; set; }
    [ObservableProperty] public partial Position Position { get; set; } = new();
    [ObservableProperty] public partial Status Status { get; set; } = new();
    public Times Times { get; set; } = new();
    public List<Buff> Buffs { get; set; } = [];
    public ObservableCollection<object> ActionList { get; set; } = [];
}
public partial class Times : ObservableObject
{
    [ObservableProperty] public partial DateTime SpawnTime { get; set; } = DateTime.UtcNow;
    [ObservableProperty] public partial DateTime? EngageTime { get; set; }
    [ObservableProperty] public partial DateTime? AssistTime { get; set; }
    [ObservableProperty] public partial DateTime? TargetTime { get; set; }
    [ObservableProperty] public partial DateTime? CombatScriptTime { get; set; }
}