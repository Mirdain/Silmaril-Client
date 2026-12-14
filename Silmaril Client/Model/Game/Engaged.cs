using CommunityToolkit.Mvvm.ComponentModel;

namespace Silmaril_Client.Model.Game;

public partial class Engaged : ObservableObject
{
    //Attack based data
    [ObservableProperty] public partial DateTime? TargetTime { get; set; }
    [ObservableProperty] public partial DateTime? EngageTime { get; set; }
    [ObservableProperty] public partial DateTime? SwitchTime { get; set; }
    [ObservableProperty] public partial DateTime? DisengageTime { get; set; }
    [ObservableProperty] public partial DateTime? AssistTime { get; set; }
    [ObservableProperty] public partial int? Accuracy { get; set; }

    //Melee Time (Assist and Fighting)
    [ObservableProperty] public partial DateTime? ClaimTime { get; set; }
    [ObservableProperty] public partial DateTime? LockOnTime { get; set; }

    [ObservableProperty] public partial Statuses State { get; set; } = Statuses.Idle;
    [ObservableProperty] public partial Enemy? Enemy { get; set; }
    [ObservableProperty] public partial Enemy? FightingEnemy { get; set; }
}