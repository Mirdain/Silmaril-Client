using CommunityToolkit.Mvvm.ComponentModel;

namespace Silmaril_Client.Model.Game;

public partial class Waypoint : ObservableObject
{
    [ObservableProperty] public partial int ID { get; set; }
    [ObservableProperty] public partial bool Meshpoint { get; set; }
    public Position Position { get; set; } = new();
}