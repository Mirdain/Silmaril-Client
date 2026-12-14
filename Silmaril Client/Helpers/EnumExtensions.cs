using Silmaril_Client.Model.Applicaiton;

namespace Silmaril_Client.Helpers;

public static class EnumValues
{
    public static IReadOnlyList<ClientCommandType> ClientCommandTypes { get; } = Enum.GetValues<ClientCommandType>();
    public static IReadOnlyList<ClientStyleType> ClientStyleTypes { get; } = Enum.GetValues<ClientStyleType>();
    public static IReadOnlyList<ClientUpdateType> ClientUpdateTypes { get; } = Enum.GetValues<ClientUpdateType>();
}