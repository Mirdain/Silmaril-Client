namespace Silmaril_Client.Model.Game;

//Action Message - Not from DAT file
public class Message
{
    public string ID { get; set; } = string.Empty;
    public string Text { get; set; } = string.Empty;
    public string Color { get; set; } = string.Empty;
    public string? Suffix { get; set; }
    public string? Prefix { get; set; }
}