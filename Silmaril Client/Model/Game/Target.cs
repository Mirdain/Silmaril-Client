namespace Silmaril_Client.Model.Game;

public class Target
{
    public bool Self { get; set; }
    public bool Player { get; set; }
    public bool Party { get; set; }
    public bool Alliance { get; set; }
    public bool NPC { get; set; }
    public bool Pet { get; set; }
    public bool Enemy { get; set; }
    public bool Corpse { get; set; }
}
