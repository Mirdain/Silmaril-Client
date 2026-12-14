using Silmaril_Client.Model.Game;
using System.Text.Json.Serialization;

namespace Silmaril_Client.Model.Applicaiton;

[JsonSourceGenerationOptions(WriteIndented = true)]
[JsonSerializable(typeof(GameDTO))]
public partial class GameJSON : JsonSerializerContext { }

// 1. DTO with instance properties for the serializer
public class GameDTO
{
    public Dictionary<string, JobAbility> JobAbilities { get; set; } = [];
    public Dictionary<string, Spell> Spells { get; set; } = [];
    public Dictionary<string, Buff> Buffs { get; set; } = [];
    public Dictionary<string, Weaponskill> Weaponskills { get; set; } = [];
    public Dictionary<string, JobTrait> JobTraits { get; set; } = [];
    public Dictionary<string, Zone> Zones { get; set; } = [];
    public Dictionary<string, ZoneData> ZoneData { get; set; } = [];
    public Dictionary<string, Item> Items { get; set; } = [];
    public Dictionary<string, Item> MonstrosityItems { get; set; } = [];
    public Dictionary<string, MonsterAbility> MonsterAbilities { get; set; } = [];
    public Dictionary<string, MonstrosityAbility> MonstrosityAbilities { get; set; } = [];
    public Dictionary<string, Mount> Mounts { get; set; } = [];
    public Dictionary<string, Bag> Bags { get; set; } = [];
    public Dictionary<string, Status> Statuses { get; set; } = [];
    public Dictionary<string, Job> Jobs { get; set; } = [];
    public Dictionary<string, Skill> Skills { get; set; } = [];
    public Dictionary<string, Day> Days { get; set; } = [];
    public Dictionary<string, Weather> Weather { get; set; } = [];
    public Dictionary<string, Moon> Moons { get; set; } = [];
    public Dictionary<string, ChatMode> ChatModes { get; set; } = [];
    public Dictionary<string, Element> Elements { get; set; } = [];
    public Dictionary<string, Target> Targets { get; set; } = [];
    public Dictionary<string, Emote> Emotes { get; set; } = [];
    public Dictionary<string, Race> Races { get; set; } = [];
    public Dictionary<string, Message> Messages { get; set; } = [];
    public Dictionary<string, Augment> Augments { get; set; } = [];
    public Dictionary<string, JobPoint> JobPoints { get; set; } = [];
    public Dictionary<string, MeritPoint> MeritPoints { get; set; } = [];
    public Dictionary<string, Region> Regions { get; set; } = [];
    public Dictionary<string, Title> Titles { get; set; } = [];
    public Dictionary<string, AutoTranslate> AutoTranslate { get; set; } = [];
    public Dictionary<string, KeyItem> KeyItems { get; set; } = [];
    public Dictionary<string, string> Ratings { get; set; } = [];
    public Dictionary<string, string> ItemFlags { get; set; } = [];
    public Dictionary<string, string> Encumbrance { get; set; } = [];
    public Dictionary<string, string> SynthRanks { get; set; } = [];
    public Dictionary<string, string> Servers { get; set; } = [];
    public Dictionary<string, string> EquipmentSlots { get; set; } = [];
    public Dictionary<string, string> Music { get; set; } = [];
}