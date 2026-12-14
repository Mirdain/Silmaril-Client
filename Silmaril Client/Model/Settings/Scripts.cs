using CommunityToolkit.Mvvm.ComponentModel;

namespace Silmaril_Client.Model.Settings;

public partial class Scripts : ObservableObject
{
    [ObservableProperty] public partial bool Enable { get; set; }
    [ObservableProperty] public partial bool Active { get; set; }
    [ObservableProperty] public partial bool Advanced { get; set; }
    [ObservableProperty] public partial string Unload { get; set; } = string.Empty;
    [ObservableProperty] public partial string Load { get; set; } = string.Empty;
    [ObservableProperty] public partial string Command { get; set; } = string.Empty;
}