using CommunityToolkit.Mvvm.ComponentModel;

namespace Silmaril_Client.Model.Game;
public partial class Position : ObservableObject
{
    [ObservableProperty] public partial string Name { get; set; } = "Unknown";
    [ObservableProperty] public partial string ID { get; set; } = "0";
    [ObservableProperty] public partial float Heading { get; set; }
    [ObservableProperty] public partial float? Distance { get; set; }
    [ObservableProperty] public partial float X { get; set; }
    [ObservableProperty] public partial float Y { get; set; }
    [ObservableProperty] public partial float Z { get; set; }
}