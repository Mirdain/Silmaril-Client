
using Silmaril_Client.Model.Game;

namespace Silmaril_Client.Model.Applicaiton;

public class GameObjects
{
    public static Dictionary<string, Type> Game { get; } = new()
    {
        { "", typeof(string) },
        { "JobAbilities", typeof(JobAbility) },
        { "Spells", typeof(Spell) },
        { "Buffs", typeof(Buff) },
        { "Weaponskills", typeof(Weaponskill) },
        { "JobTraits", typeof(JobTrait) },
        { "Zones", typeof(Zone) },
        { "ZoneData", typeof(ZoneData) },
        { "Items", typeof(Item) },
        { "MonstrosityItems", typeof(Item) },
        { "MonsterAbilities", typeof(MonsterAbility) },
        { "MonstrosityAbilities", typeof(MonstrosityAbility) },
        { "Mounts", typeof(Mount) },
        { "Jobs", typeof(Job) },
    };
}