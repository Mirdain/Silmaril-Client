using Silmaril_Client.Helpers;
using Silmaril_Client.Model.Applicaiton;

namespace Silmaril_Client.Core;

public class Serialize
{
    public static string? ToJson(ClientCommand command)
    {
        string serialized = JSONSerialize.Serialize(command, CommandJSON.Default.ClientCommand);
        return serialized;
    }
}
