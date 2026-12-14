namespace Silmaril_Client.Model.Game;

public class MonstrosityAbility
{
    public int Level { get; set; }
    public int TP { get; set; }
    public int Range { get; set; }
    public string ID { get; set; } = string.Empty;
    public string Name { get; set; } = string.Empty;
    public string JapaneseName { get; set; } = string.Empty;
    public string Prefix { get; set; } = "/monsterskill";
    public Target Target { get; set; } = new();
    public Element Element { get; set; } = new();
}