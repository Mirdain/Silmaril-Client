
namespace Silmaril_Client.Model.Game;

public class Zone
{
    public string Name { get; set; } = string.Empty;
    public string JapaneseName { get; set; } = string.Empty;
    public string Search { get; set; } = string.Empty;
    public string ID { get; set; } = string.Empty;
    public bool City { get; set; }
    public bool Pet { get; set; }
    public bool Nexus { get; set; }
    public bool Mount { get; set; }
    public bool ZoneInvite { get; set; }
}
public class Entity
{
    public string Name { get; set; } = string.Empty;
    public int Index { get; set; }
    public int ID { get; set; }
}
public class ZoneData
{
    public Zone Zone { get; set; } = new();
    public List<Entity> Entities { get; set; } = [];
    public string DAT { get; set; } = string.Empty;
}