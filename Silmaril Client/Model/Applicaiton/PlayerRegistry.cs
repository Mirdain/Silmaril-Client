using Silmaril_Client.Helpers;
using Silmaril_Client.Model.Game;

namespace Silmaril_Client.Model.Applicaiton;

internal static class PlayerRegistry
{
    private static readonly Dictionary<string, Func<string, object?>> Deserializers = new()
    {
        [""] = json => JSONSerialize.Deserialize(json, PlayerJSON.Default.Player),
        ["Names"] = json => JSONSerialize.Deserialize(json, PlayerJSON.Default.ListString),
        ["Vitals"] = json => JSONSerialize.Deserialize(json, PlayerJSON.Default.Vitals),
        ["Status"] = json => JSONSerialize.Deserialize(json, PlayerJSON.Default.Status),
        ["State"] = json => JSONSerialize.Deserialize(json, PlayerJSON.Default.State),
        ["Position"] = json => JSONSerialize.Deserialize(json, PlayerJSON.Default.Position),
        ["Jobs"] = json => JSONSerialize.Deserialize(json, PlayerJSON.Default.Jobs),
        ["Buffs"] = json => JSONSerialize.Deserialize(json, PlayerJSON.Default.ListBuff),
        ["Pet"] = json => JSONSerialize.Deserialize(json, PlayerJSON.Default.Pet),
        ["Party"] = json => JSONSerialize.Deserialize(json, PlayerJSON.Default.ListMember),
        ["Party2"] = json => JSONSerialize.Deserialize(json, PlayerJSON.Default.ListMember),
        ["Party3"] = json => JSONSerialize.Deserialize(json, PlayerJSON.Default.ListMember),
        ["Treasury"] = json => JSONSerialize.Deserialize(json, PlayerJSON.Default.ListItemDrop),
        ["NPCs"] = json => JSONSerialize.Deserialize(json, PlayerJSON.Default.ListNPC),
        ["PCs"] = json => JSONSerialize.Deserialize(json, PlayerJSON.Default.ListMember),
        ["Enemies"] = json => JSONSerialize.Deserialize(json, PlayerJSON.Default.ListEnemy),
        ["JobAbilities"] = json => JSONSerialize.Deserialize(json, PlayerJSON.Default.DictionaryStringJobAbility),
        ["Spells"] = json => JSONSerialize.Deserialize(json, PlayerJSON.Default.DictionaryStringSpell),
        ["Inventory"] = json => JSONSerialize.Deserialize(json, PlayerJSON.Default.DictionaryStringBag),
        ["ChatLog"] = json => JSONSerialize.Deserialize(json, PlayerJSON.Default.ChatLog),
        ["World"] = json => JSONSerialize.Deserialize(json, PlayerJSON.Default.World),
        ["ServerPosition"] = json => JSONSerialize.Deserialize(json, PlayerJSON.Default.Position),
        ["Alliance"] = json => JSONSerialize.Deserialize(json, PlayerJSON.Default.ListString),
    };

    public static bool TryDeserialize(string key, string json, out object? result)
    {
        if (Deserializers.TryGetValue(key, out var deserializer)) { result = deserializer(json); return true; }
        result = null;
        return false;
    }
}