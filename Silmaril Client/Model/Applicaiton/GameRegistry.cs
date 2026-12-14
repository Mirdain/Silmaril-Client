using Silmaril_Client.Helpers;

namespace Silmaril_Client.Model.Applicaiton;

internal static class GameRegistry
{
    private static readonly Dictionary<string, Func<string, object?>> Deserializers = new()
    {
        [""] = json => JSONSerialize.Deserialize(json, GameJSON.Default.String),
        ["JobAbilities"] = json => JSONSerialize.Deserialize(json, GameJSON.Default.DictionaryStringJobAbility),
        ["Spells"] = json => JSONSerialize.Deserialize(json, GameJSON.Default.DictionaryStringSpell),
        ["Buffs"] = json => JSONSerialize.Deserialize(json, GameJSON.Default.DictionaryStringBuff),
        ["Weaponskills"] = json => JSONSerialize.Deserialize(json, GameJSON.Default.DictionaryStringWeaponskill),
        ["JobTraits"] = json => JSONSerialize.Deserialize(json, GameJSON.Default.DictionaryStringJobTrait),
        ["Zones"] = json => JSONSerialize.Deserialize(json, GameJSON.Default.DictionaryStringZone),
        ["ZoneData"] = json => JSONSerialize.Deserialize(json, GameJSON.Default.DictionaryStringZoneData),
        ["Items"] = json => JSONSerialize.Deserialize(json, GameJSON.Default.DictionaryStringItem),
        ["MonstrosityItems"] = json => JSONSerialize.Deserialize(json, GameJSON.Default.DictionaryStringItem),
        ["MonsterAbilities"] = json => JSONSerialize.Deserialize(json, GameJSON.Default.DictionaryStringMonsterAbility),
        ["MonstrosityAbilities"] = json => JSONSerialize.Deserialize(json, GameJSON.Default.DictionaryStringMonstrosityAbility),
        ["Mounts"] = json => JSONSerialize.Deserialize(json, GameJSON.Default.DictionaryStringMount),
        ["Jobs"] = json => JSONSerialize.Deserialize(json, GameJSON.Default.DictionaryStringJob),
    };
    public static bool TryDeserialize(string key, string json, out object? result)
    {
        if (Deserializers.TryGetValue(key, out var deserializer)) { result = deserializer(json); return true; }
        result = null;
        return false;
    }
}