using Silmaril_Client.Model.Game;
using Windows.ApplicationModel;

namespace Silmaril_Client.Model.Applicaiton;

public class Instance
{
    private static PackageVersion AppVersion { get; set; } = Package.Current.Id.Version;
    public static string Version { get; } = $"{AppVersion.Major}.{AppVersion.Minor}.{AppVersion.Build}";
    public static List<Player> Players { get; set; } = [];
    public static Session Session { get; set; } = new();
}