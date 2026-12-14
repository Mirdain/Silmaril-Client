namespace Silmaril_Client.Model.Game;

public class Weaponskill
{
    public string ID { get; set; } = string.Empty;
    public string Prefix { get; set; } = string.Empty;
    public string Name { get; set; } = string.Empty;
    public string JapaneseName { get; set; } = string.Empty;
    public string Skillchain1 { get; set; } = string.Empty;
    public string Skillchain2 { get; set; } = string.Empty;
    public string Skillchain3 { get; set; } = string.Empty;
    public int Range { get; set; }
    public Target Target { get; set; } = new();
    public Element Element { get; set; } = new();
    public Skill Skill { get; set; } = new();
}