using CommunityToolkit.Mvvm.ComponentModel;
using Silmaril_Client.Model.Game;
using System.Collections.ObjectModel;

namespace Silmaril_Client.Model.Silmaril;

public partial class Songs : ObservableObject
{
    public ObservableCollection<Song> History { get; set; } = [];
    public ObservableCollection<PartySong> PartySongs { get; set; } = [];
}
public partial class PartySong : ObservableObject, IEquatable<PartySong>
{
    public ObservableCollection<Buff> Buffs { get; set; } = [];
    public string ID { get; set; } = string.Empty;
    public string Name { get; set; } = string.Empty;
    public string Zone { get; set; } = string.Empty;
    public bool Equals(PartySong? other)
    {
        if (other is null) return false;
        return other.ID == ID && other.Zone == Zone;
    }
    public override bool Equals(object? obj) => Equals(obj as PartySong);
    public override int GetHashCode() => (ID, Zone).GetHashCode();
}
public partial class Song : ObservableObject
{
    [ObservableProperty] public partial DateTime? EndTime { get; set; }
    [ObservableProperty] public partial double? TimeRemaining { get; set; }
    [ObservableProperty] public partial Source Source { get; set; } = Source.Unknown;
    [ObservableProperty] public partial string? Origin { get; set; }
    public static List<string> Type { get; } =
    [
        "Paeon",
        "Minne",
        "Ballad",
        "Minuet",
        "Madrigal",
        "Prelude",
        "Aria",
        "March",
        "Etude",
        "Carol",
        "Sirvente",
        "Dirge",
        "Scherzo",
        "Mambo",
        "Hymnus",
        "Mazurka",
        "Aubade",
        "Gavotte",
        "Pastoral",
        "Fantasia",
        "Operetta",
        "Capriccio",
        "Round"
    ];
    public string SyncID { get; set; } = string.Empty;
    public string ID { get; set; } = string.Empty;
    public string Name { get; set; } = string.Empty;
    public string BuffID { get; set; } = string.Empty;
    public string BuffName { get; set; } = string.Empty;
    public string Target { get; set; } = string.Empty;
    public string TargetName { get; set; } = string.Empty;
    public string Zone { get; set; } = string.Empty;
    public bool Pianissimo { get; set; }
    public DateTime SourceTime { get; set; }
}