namespace Silmaril_Client.Model.Game;

public class JobTrait
{
    public string ID { get; set; } = string.Empty;
    public string Name { get; set; } = string.Empty;
    public string JapaneseName { get; set; } = string.Empty;
    public Element Element { get; set; } = new();
}
