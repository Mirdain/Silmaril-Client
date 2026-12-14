using System.Collections.Generic;

namespace Silmaril_Client.Model.Game;

public class Bag
{
    public bool Enabled { get; set; }
    public string Size { get; set; } = string.Empty;
    public string ID { get; set; } = string.Empty;
    public string Name { get; set; } = string.Empty;
    public string JapaneseName { get; set; } = string.Empty;
    public string Access { get; set; } = string.Empty;
    public string API { get; set; } = string.Empty;
    public string Command { get; set; } = string.Empty;
    public bool Equip_From { get; set; }
    public List<Item> Items { get; set; } = [];
}