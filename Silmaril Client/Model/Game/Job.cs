using CommunityToolkit.Mvvm.ComponentModel;

namespace Silmaril_Client.Model.Game;

public partial class Jobs : ObservableObject
{
    [ObservableProperty] public partial Job Main { get; set; } = new();
    [ObservableProperty] public partial Job Sub { get; set; } = new();
}
public partial class Job : ObservableObject
{
    [ObservableProperty] public partial int Level { get; set; }
    [ObservableProperty] public partial int JobPoints { get; set; }
    [ObservableProperty] public partial string ID { get; set; } = string.Empty;
    [ObservableProperty] public partial string Name { get; set; } = "Unknown";
    [ObservableProperty] public partial string Abbreviation { get; set; } = "UNK";
    [ObservableProperty] public partial string JapaneseName { get; set; } = string.Empty;
    [ObservableProperty] public partial string JapaneseAbbreviation { get; set; } = string.Empty;
}