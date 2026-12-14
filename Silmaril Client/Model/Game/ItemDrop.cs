using CommunityToolkit.Mvvm.ComponentModel;

namespace Silmaril_Client.Model.Game;

public partial class ItemDrop : ObservableObject
{
    public string ID { get; set; } = string.Empty;
    public string TimeStamp { get; set; } = string.Empty;
    public string Name { get; set; } = string.Empty;
    public DateTime DropTime { get; set; } = new();
    public DateTime PoolTime { get; set; } = new();
    [ObservableProperty] public partial int Slot { get; set; }
    [ObservableProperty] public partial double TimeRemaining { get; set; }
    [ObservableProperty] public partial string Lot { get; set; } = string.Empty;
    [ObservableProperty] public partial string TopLot { get; set; } = string.Empty;
    [ObservableProperty] public partial string TopLotID { get; set; } = string.Empty;
    [ObservableProperty] public partial string TopLotName { get; set; } = string.Empty;
}