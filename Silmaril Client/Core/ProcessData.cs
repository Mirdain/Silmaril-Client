using Silmaril_Client.Model.Applicaiton;
using Silmaril_Client.Model.Game;
using Silmaril_Client.Model.Settings;

namespace Silmaril_Client.Core;

internal class ProcessData
{
    public static void Run(string message)
    {
        if (string.IsNullOrEmpty(message)) return;

        App.DispatcherQueue.TryEnqueue(() => { Instance.Session.Message = message.Substring(0, Math.Min(message.Length, 500)); ; });

        // Pattern matching on the split array prevents IndexOutOfRangeException
        string[] parts = message.Split('@');

        switch (parts)
        {
            // Matches 3 parts: ["Settings", "Config", "", "{...json...}"]
            case [nameof(ClientStyleType.Settings), var settingName, var settingName2, var json] when string.IsNullOrEmpty(settingName2):

                if (SettingRegistry.TryDeserialize(settingName, json, out object? settingResult) && settingResult is not null)
                {
                    switch (settingResult)
                    {
                        case Config config:                 /* Handle config */                 break;
                        case Priority priority:             /* Handle priority */               break;
                        case Movement movement:             /* Handle movement */               break;
                        case Combat combat:                 /* Handle combat */                 break;
                        case Healing healing:               /* Handle healing */                break;
                        case Debuff debuff:                 /* Handle debuff */                 break;
                        case Enhancing enhancing:           /* Handle enhancing */              break;
                        case JobAbilities jobAbilities:     /* Handle jobAbilities */           break;
                        case Fighting fighting:             /* Handle fighting */               break;
                        case Scripts scripts:               /* Handle scripts */                break;
                        case SettingOptions settingOptions: /* Handle settingOptions */         break;
                        default:                            /* Handle unexpected/null types */  break;
                    }
                }
                break;

            // Matches 4 parts: ["Settings", ...,  subParam, "{...json...}"]
            case [nameof(ClientStyleType.Settings), _, var subParam, var json, ..]:

                // Handle sub parameter
                if (SettingRegistry.TryDeserialize(subParam, json, out object? subSettingResult) && subSettingResult is not null)
                {
                    // The silmaril sub settings have been serialized to a usable format
                    switch (subSettingResult)
                    {
                        case Tether tether:                         /* Handle tether */             break;
                        case Follow follow:                         /* Handle follow */             break;
                        case Battle battle:                         /* Handle battle */             break;
                        case CampSite campSite:                     /* Handle campSite */           break;
                        case Navigation navigation:                 /* Handle navigation */         break;
                        case Melee melee:                           /* Handle melee */              break;
                        case Ranged ranged:                         /* Handle ranged */             break;
                        case Model.Settings.Weaponskill weaponskill:/* Handle weaponskill */        break;
                        case Script script:                         /* Handle script */             break;
                        case Burst burst:                           /* Handle burst */              break;
                        case Skillchain skillchain:                 /* Handle skillchain */         break;
                        case Cure cure:                             /* Handle cure */               break;
                        case Curaga curaga:                         /* Handle curaga */             break;
                        case Cura cura:                             /* Handle cura */               break;
                        case CuringWaltz curingWaltz:               /* Handle curingWaltz */        break;
                        case DivineWaltz divineWaltz:               /* Handle divineWaltz */        break;
                        case BlueMagicTarget blueMagicTarget:       /* Handle blueMagicTarget */    break;
                        case BlueMagicAoE blueMagicAoE:             /* Handle blueMagicAoE */       break;
                        case Raising raising:                       /* Handle raising */            break;
                        case Resting resting:                       /* Handle resting */            break;
                        case AdvancedHealing advancedHealing:       /* Handle advancedHealing */    break;
                        case AdvancedDebuff advancedDebuff:         /* Handle advancedDebuff */     break;
                        case OptionEnhancing optionEnhancing:       /* Handle optionEnhancing */    break;
                        case AdvancedEnhancing advancedEnhancing:   /* Handle advancedEnhancing */  break;
                        case Fighting fighting:                     /* Handle fighting */           break;
                        case Scripts scripts:                       /* Handle scripts */            break;
                        case SettingOptions settingOptions:         /* Handle settingOptions */     break;
                        case Config config:                         /* Handle config */             break;
                        default:                                    /* Handle default */            break;
                    }
                }

                break;

            // Matches 3 parts: ["Game", ..., "", "{...json...}"]
            case [nameof(ClientStyleType.Game), var gameName, _, var json] when !string.IsNullOrEmpty(gameName):

                if (GameRegistry.TryDeserialize(gameName, json, out object? gameResult) && gameResult is not null)
                {
                    // The silmaril settings have been serialized to a usable format
                    switch (gameResult)
                    {
                        case Dictionary<string, JobAbility> jobAbilities:                           GameData.JobAbilities = jobAbilities;                   break;
                        case Dictionary<string, Spell> spells:                                      GameData.Spells = spells;                               break;
                        case Dictionary<string, Buff> buffs:                                        GameData.Buffs = buffs;                                 break;
                        case Dictionary<string, Model.Game.Weaponskill> weaponskills:               GameData.Weaponskills = weaponskills;                   break;
                        case Dictionary<string, JobTrait> jobTraits:                                GameData.JobTraits = jobTraits;                         break;
                        case Dictionary<string, Zone> zones:                                        GameData.Zones = zones;                                 break;
                        case Dictionary<string, ZoneData> zoneData:                                 GameData.ZoneData = zoneData;                           break;
                        case Dictionary<string, Item> items when gameName.Contains("Monstrosity"):  GameData.MonstrosityItems = items;                      break;
                        case Dictionary<string, Item> items:                                        GameData.Items = items;                                 break;
                        case Dictionary<string, MonsterAbility> monsterAbilities:                   GameData.MonsterAbilities = monsterAbilities;           break;
                        case Dictionary<string, MonstrosityAbility> monstrosityAbilities:           GameData.MonstrosityAbilities = monstrosityAbilities;   break;
                        case Dictionary<string, Mount> mounts:                                      GameData.Mounts = mounts;                               break;
                        case Dictionary<string, Model.Game.Job> jobs:                               GameData.Jobs = jobs;                                   break;
                    }
                    // The static Game object has been updated with this information
                }
                break;

            // Matches 3 parts: ["Player", "..", "{...json...}"]
            case [nameof(ClientStyleType.Player), var playerObject, string playerName, var json] when !string.IsNullOrEmpty(playerObject):

                if (PlayerRegistry.TryDeserialize(playerObject, json, out object? playerResult) && playerResult is not null)
                {
                    Player playerData = new() { Name = playerName };

                    // You can use the "Names" to find out which players are currently connected.
                    List<string> silmarilPlayers = [];

                    // Manually mapping the classes using the dictionary key and pattern matching
                    switch (playerObject)
                    {
                        case "Names":           if (playerResult is List<string> names) silmarilPlayers = names;                                            break;
                        case "Vitals":          if (playerResult is Vitals vitals) playerData.Vitals = vitals;                                              break;
                        case "Status":          if (playerResult is Status status) playerData.Status = status;                                              break;
                        case "State":           if (playerResult is State state) playerData.State = state;                                                  break;
                        case "Position":        if (playerResult is Position position) playerData.Position = position;                                      break;
                        case "Jobs":            if (playerResult is Jobs jobs) playerData.Jobs = jobs;                                                      break;
                        case "Buffs":           if (playerResult is List<Buff> buffs) playerData.Buffs = buffs;                                             break;
                        case "Pet":             if (playerResult is Pet pet) playerData.Pet = pet;                                                          break;
                        case "Party":           if (playerResult is List<Member> party) playerData.Party = party;                                           break;
                        case "Party2":          if (playerResult is List<Member> party2) playerData.Party2 = party2;                                        break;
                        case "Party3":          if (playerResult is List<Member> party3) playerData.Party3 = party3;                                        break;
                        case "Treasury":        if (playerResult is List<ItemDrop> treasury) playerData.Treasury = treasury;                                break;
                        case "NPCs":            if (playerResult is List<NPC> npcs) playerData.NPCs = npcs;                                                 break;
                        case "PCs":             if (playerResult is List<Member> pcs) playerData.PCs = pcs;                                                 break;
                        case "Enemies":         if (playerResult is List<Enemy> enemies) playerData.Enemies = enemies;                                      break;
                        case "JobAbilities":    if (playerResult is Dictionary<string, JobAbility> jobAbilities) playerData.JobAbilities = jobAbilities;    break;
                        case "Spells":          if (playerResult is Dictionary<string, Spell> spells) playerData.Spells = spells;                           break;
                        case "Inventory":       if (playerResult is Dictionary<string, Bag> inventory) playerData.Inventory = inventory;                    break;
                        case "ChatLog":         if (playerResult is ChatLog chatLog) playerData.ChatLog = chatLog;                                          break;
                        case "World":           if (playerResult is World world) playerData.World = world;                                                  break;
                        case "ServerPosition":  if (playerResult is Position serverPosition) playerData.ServerPosition = serverPosition;                    break;
                        case "Alliance":        if (playerResult is List<string> alliance) playerData.Alliance = alliance;                                  break;
                    }
                    // The player object now has the updated information to use.
                }
                break;

        }
    }
}