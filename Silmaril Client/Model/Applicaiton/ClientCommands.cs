using CommunityToolkit.Mvvm.ComponentModel;
using System.Text.Json.Serialization;

namespace Silmaril_Client.Model.Applicaiton;

public enum ClientCommandType
{
    Request,
    Control,
    Set,
}
public enum ClientStyleType
{
    Settings,
    Game,
    Player
}
public enum ClientUpdateType
{
    Once,
    Periodic,
    Event
}

[JsonSourceGenerationOptions(WriteIndented = false, UseStringEnumConverter = true)]
[JsonSerializable(typeof(ClientCommand))]
public partial class CommandJSON : JsonSerializerContext { }
public partial class ClientCommand : ObservableObject
{
    [ObservableProperty] public partial ClientCommandType Command { get; set; }
    [ObservableProperty] public partial ClientStyleType Style { get; set; }
    [ObservableProperty] public partial ClientUpdateType Update { get; set; }
    [ObservableProperty] public partial int Speed { get; set; } = 200;
    [ObservableProperty] public partial string? PlayerName { get; set; }
    [ObservableProperty] public partial string Object { get; set; }
    [ObservableProperty] public partial string SubObject { get; set; }
    [ObservableProperty] public partial string? Parameter { get; set; }
    [JsonIgnore][ObservableProperty] public partial string? Message { get; set; }
    public ClientCommand Clone() => (ClientCommand)MemberwiseClone();
}