using CommunityToolkit.Mvvm.ComponentModel;

namespace Silmaril_Client.Model.Game;

public partial class World : ObservableObject
{
    [ObservableProperty] public partial double TimeOffset { get; set; }
    [ObservableProperty] public partial int Epoch { get; set; } = 10;
    [ObservableProperty] public partial bool PrivateServer { get; set; }
    [ObservableProperty] public partial bool MogHouse { get; set; }
    [ObservableProperty] public partial bool LoggedIn { get; set; }
    [ObservableProperty] public partial bool MenuOpen { get; set; }
    [ObservableProperty] public partial bool ChatOpen { get; set; }
    [ObservableProperty] public partial string Server { get; set; } = string.Empty;
    [ObservableProperty] public partial string Language { get; set; } = string.Empty;
    [ObservableProperty] public partial TimeOnly VanaTime { get; set; }
    [ObservableProperty] public partial DateTime ServerTime { get; set; }
    [ObservableProperty] public partial DateTime JPServerTime { get; set; }
    public Day Day { get; set; } = new();
    public Moon Moon { get; set; } = new();
    public Weather Weather { get; set; } = new();
}
public partial class Day : ObservableObject
{
    [ObservableProperty] public partial string ID { get; set; } = string.Empty;
    [ObservableProperty] public partial string Element { get; set; } = string.Empty;
    [ObservableProperty] public partial string Name { get; set; } = string.Empty;
    [ObservableProperty] public partial string JapaneseName { get; set; } = string.Empty;
}
public partial class Moon : ObservableObject
{
    [ObservableProperty] public partial string ID { get; set; } = string.Empty;
    [ObservableProperty] public partial int Percent { get; set; }
    [ObservableProperty] public partial string Name { get; set; } = string.Empty;
    [ObservableProperty] public partial string JapaneseName { get; set; } = string.Empty;
}
public partial class Weather : ObservableObject
{
    [ObservableProperty] public partial string ID { get; set; } = string.Empty;
    [ObservableProperty] public partial string Element { get; set; } = string.Empty;
    [ObservableProperty] public partial string Intensity { get; set; } = string.Empty;
    [ObservableProperty] public partial string Name { get; set; } = string.Empty;
    [ObservableProperty] public partial string JapaneseName { get; set; } = string.Empty;
}