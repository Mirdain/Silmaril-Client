using CommunityToolkit.Mvvm.ComponentModel;

namespace Silmaril_Client.Model.Game;

public partial class Buff : ObservableObject
{
    [ObservableProperty] public partial DateTime? EndTime { get; set; }
    [ObservableProperty] public partial DateTime UpdateTime { get; set; }
    [ObservableProperty] public partial double? MinDuration { get; set; }
    [ObservableProperty] public partial double? TimeRemaining { get; set; }
    [ObservableProperty] public partial int Slot { get; set; }
    [ObservableProperty] public partial bool Aura { get; set; }
    [ObservableProperty] public partial string? Type { get; set; }
    [ObservableProperty] public partial string? Origin { get; set; }
    [ObservableProperty] public partial string? SyncID { get; set; }
    [ObservableProperty] public partial Source Source { get; set; } = Source.Unknown;
    public string ID { get; set; } = string.Empty;
    public string Name { get; set; } = string.Empty;
    public string LongName { get; set; } = string.Empty;
    public string JapaneseName { get; set; } = string.Empty;
    public string JapaneseLongName { get; set; } = string.Empty;
    public DateTime SourceTime { get; set; }
}

public enum Source
{
    Player = 6,
    Reference = 5,
    Calibration = 4,
    Game = 3,
    Party = 2,
    Action = 1,
    Unknown = 0,
}