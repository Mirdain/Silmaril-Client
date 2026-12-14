
using Silmaril_Client.Model.Settings;

namespace Silmaril_Client.Model.Applicaiton;

public class SettingObjects
{
    // Opens Sub
    public static Dictionary<string, Type> Settings { get; } = new()
    {
        { "", typeof(string) },
        { "Config", typeof(Config) },
        { "Priority", typeof(Priority) },
        { "Movement", typeof(Movement) },
        { "Combat", typeof(Combat) },
        { "Healing", typeof(Healing) },
        { "Debuff", typeof(Debuff) },
        { "Enhancing", typeof(Enhancing) },
        { "JobAbilities", typeof(JobAbilities) },
        { "Fighting", typeof(Fighting) },
        { "Scripts", typeof(Scripts) },
        { "SettingOptions", typeof(SettingOptions) },
    };

    // Sub Objects
    public static Dictionary<string, Type> Movement { get; } = new()
    {
        { "", typeof(string) },
        { "Tether", typeof(Tether) },
        { "Follow", typeof(Follow) },
        { "Battle", typeof(Battle) },
        { "CampSite", typeof(CampSite) },
        { "Navigation", typeof(Navigation) },
    };
    public static Dictionary<string, Type> Combat { get; } = new()
    {
        { "", typeof(string) },
        { "Melee", typeof(Melee) },
        { "Ranged", typeof(Ranged) },
        { "Weaponskill", typeof(Weaponskill) },
        { "Script", typeof(Script) },
        { "Burst", typeof(Burst) },
        { "Skillchain", typeof(Skillchain) },
    };
    public static Dictionary<string, Type> Healing { get; } = new()
    {
        { "", typeof(string) },
        { "Cure", typeof(Cure) },
        { "Curaga", typeof(Curaga) },
        { "Cura", typeof(Cura) },
        { "CuringWaltz", typeof(CuringWaltz) },
        { "DivineWaltz", typeof(DivineWaltz) },
        { "BlueMagicTarget", typeof(BlueMagicTarget) },
        { "BlueMagicAoE", typeof(BlueMagicAoE) },
        { "Raising", typeof(Raising) },
        { "Resting", typeof(Resting) },
        { "AdvancedHealing", typeof(AdvancedHealing) },
    };
    public static Dictionary<string, Type> Debuff { get; } = new()
    {
        { "", typeof(string) },
        { "AdvancedDebuff", typeof(AdvancedDebuff) },
    };
    public static Dictionary<string, Type> Enhancing { get; } = new()
    {
        { "", typeof(string) },
        { "OptionEnhancing", typeof(OptionEnhancing) },
        { "AdvancedEnhancing", typeof(AdvancedEnhancing) },
    };
    public static Dictionary<string, Type> Fighting { get; } = new()
    {
        { "", typeof(string) },
    };
    public static Dictionary<string, Type> Scripts { get; } = new()
    {
        { "", typeof(string) },
    };
    public static Dictionary<string, Type> SettingOptions { get; } = new()
    {
        { "", typeof(string) },
    };
}