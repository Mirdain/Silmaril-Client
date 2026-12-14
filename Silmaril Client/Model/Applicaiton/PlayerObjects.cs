
using Silmaril_Client.Model.Game;

namespace Silmaril_Client.Model.Applicaiton;

public class PlayerObjects
{
    public static Dictionary<string, Type> Player { get; } = new()
    {
        { "", typeof(string) },
        { "Names", typeof(string) },
        { "Vitals", typeof(Vitals) },
        { "Status", typeof(Status) },
        { "State", typeof(State) },
        { "Position", typeof(Position) },
        { "Jobs", typeof(Jobs) },
        { "Buffs", typeof(List<Buff>) },
        { "Pet", typeof(Pet) },
        { "Party", typeof(List<Member>) },
        { "Party2", typeof(List<Member>) },
        { "Party3", typeof(List<Member>) },
        { "Treasury", typeof(List<ItemDrop>) },
        { "NPCs", typeof(List<NPC>) },
        { "PCs", typeof(List<Member>) },
        { "Enemies", typeof(List<Enemy>) },
        { "JobAbilities", typeof(Dictionary<string, JobAbility>) },
        { "Spells", typeof(Dictionary<string, Spell>) },
        { "Inventory", typeof(Dictionary<string, Bag>) },
        { "ChatLog", typeof(ChatLog) },
        { "World", typeof(World) },
        { "ServerPosition", typeof(Position) },
        { "Alliance", typeof(List<string>) },
    };
}