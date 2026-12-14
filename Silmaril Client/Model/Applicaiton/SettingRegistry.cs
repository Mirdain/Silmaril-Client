using Silmaril_Client.Helpers;
using Silmaril_Client.Model.Settings;

namespace Silmaril_Client.Model.Applicaiton;

internal static class SettingRegistry
{
    private static readonly Dictionary<string, Func<string, object?>> Deserializers = new()
    {
        [""] = json => JSONSerialize.Deserialize(json, ConfigJSON.Default.Config),
        [nameof(Config)] = json => JSONSerialize.Deserialize(json, ConfigJSON.Default.Config),
        [nameof(Priority)] = json => JSONSerialize.Deserialize(json, ConfigJSON.Default.Priority),
        [nameof(Movement)] = json => JSONSerialize.Deserialize(json, ConfigJSON.Default.Movement),
        [nameof(Combat)] = json => JSONSerialize.Deserialize(json, ConfigJSON.Default.Combat),
        [nameof(Healing)] = json => JSONSerialize.Deserialize(json, ConfigJSON.Default.Healing),
        [nameof(Debuff)] = json => JSONSerialize.Deserialize(json, ConfigJSON.Default.Debuff),
        [nameof(Enhancing)] = json => JSONSerialize.Deserialize(json, ConfigJSON.Default.Enhancing),
        [nameof(JobAbilities)] = json => JSONSerialize.Deserialize(json, ConfigJSON.Default.JobAbilities),
        [nameof(Fighting)] = json => JSONSerialize.Deserialize(json, ConfigJSON.Default.Fighting),
        [nameof(Scripts)] = json => JSONSerialize.Deserialize(json, ConfigJSON.Default.Scripts),
        [nameof(SettingOptions)] = json => JSONSerialize.Deserialize(json, ConfigJSON.Default.SettingOptions),

        [nameof(Tether)] = json => JSONSerialize.Deserialize(json, ConfigJSON.Default.Tether),
        [nameof(Follow)] = json => JSONSerialize.Deserialize(json, ConfigJSON.Default.Follow),
        [nameof(Battle)] = json => JSONSerialize.Deserialize(json, ConfigJSON.Default.Battle),
        [nameof(CampSite)] = json => JSONSerialize.Deserialize(json, ConfigJSON.Default.CampSite),
        [nameof(Navigation)] = json => JSONSerialize.Deserialize(json, ConfigJSON.Default.Navigation),

        [nameof(Melee)] = json => JSONSerialize.Deserialize(json, ConfigJSON.Default.Melee),
        [nameof(Ranged)] = json => JSONSerialize.Deserialize(json, ConfigJSON.Default.Ranged),
        [nameof(Weaponskill)] = json => JSONSerialize.Deserialize(json, ConfigJSON.Default.Weaponskill),
        [nameof(Script)] = json => JSONSerialize.Deserialize(json, ConfigJSON.Default.Script),
        [nameof(Burst)] = json => JSONSerialize.Deserialize(json, ConfigJSON.Default.Burst),
        [nameof(Skillchain)] = json => JSONSerialize.Deserialize(json, ConfigJSON.Default.Skillchain),

        [nameof(Cure)] = json => JSONSerialize.Deserialize(json, ConfigJSON.Default.Cure),
        [nameof(Curaga)] = json => JSONSerialize.Deserialize(json, ConfigJSON.Default.Curaga),
        [nameof(Cura)] = json => JSONSerialize.Deserialize(json, ConfigJSON.Default.Cura),
        [nameof(CuringWaltz)] = json => JSONSerialize.Deserialize(json, ConfigJSON.Default.CuringWaltz),
        [nameof(DivineWaltz)] = json => JSONSerialize.Deserialize(json, ConfigJSON.Default.DivineWaltz),
        [nameof(BlueMagicTarget)] = json => JSONSerialize.Deserialize(json, ConfigJSON.Default.BlueMagicTarget),
        [nameof(BlueMagicAoE)] = json => JSONSerialize.Deserialize(json, ConfigJSON.Default.BlueMagicAoE),
        [nameof(Raising)] = json => JSONSerialize.Deserialize(json, ConfigJSON.Default.Raising),
        [nameof(Resting)] = json => JSONSerialize.Deserialize(json, ConfigJSON.Default.Resting),
        [nameof(AdvancedHealing)] = json => JSONSerialize.Deserialize(json, ConfigJSON.Default.AdvancedHealing),

        [nameof(AdvancedDebuff)] = json => JSONSerialize.Deserialize(json, ConfigJSON.Default.AdvancedDebuff),

        [nameof(OptionEnhancing)] = json => JSONSerialize.Deserialize(json, ConfigJSON.Default.OptionEnhancing),
        [nameof(AdvancedEnhancing)] = json => JSONSerialize.Deserialize(json, ConfigJSON.Default.AdvancedEnhancing),

        [nameof(Fighting)] = json => JSONSerialize.Deserialize(json, ConfigJSON.Default.Fighting),

        [nameof(Scripts)] = json => JSONSerialize.Deserialize(json, ConfigJSON.Default.Scripts),

        [nameof(SettingOptions)] = json => JSONSerialize.Deserialize(json, ConfigJSON.Default.SettingOptions),

    };
    public static bool TryDeserialize(string key, string json, out object? result)
    {
        if (Deserializers.TryGetValue(key, out var deserializer)) { result = deserializer(json); return true; }
        result = null;
        return false;
    }
}