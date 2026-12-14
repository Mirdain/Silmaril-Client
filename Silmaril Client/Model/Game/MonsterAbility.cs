using System.Collections.Generic;

namespace Silmaril_Client.Model.Game;

public class MonsterAbility
{
    public string ID { get; set; } = string.Empty;
    public string Name { get; set; } = string.Empty;
    public string JapaneseName { get; set; } = string.Empty;
    public string Skillchain1 { get; set; } = string.Empty;
    public string Skillchain2 { get; set; } = string.Empty;
    public string Skillchain3 { get; set; } = string.Empty;
    public List<Buff> Buff { get; set; } = [];
}