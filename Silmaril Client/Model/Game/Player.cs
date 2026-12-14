using CommunityToolkit.Mvvm.ComponentModel;
using Silmaril_Client.Model.Settings;
using Silmaril_Client.Model.Silmaril;
using Silmaril_Client.Model.Silmaril.Packets;
using System.Collections.Concurrent;
using System.Net.Sockets;
using System.Text.Json.Serialization;

namespace Silmaril_Client.Model.Game;

[JsonSourceGenerationOptions(WriteIndented = true)]
[JsonSerializable(typeof(Player))]
[JsonSerializable(typeof(Job), TypeInfoPropertyName = "Main")]
[JsonSerializable(typeof(Job), TypeInfoPropertyName = "Sub")]
public partial class PlayerJSON : JsonSerializerContext { }
public partial class Player : Member
{
    public bool IsSyncing { get; set; }
    public bool Connected { get; set; }
    public int PartyChange;
    public int Party2Change;
    public int Party3Change;

    public int MaxHP { get; set; }
    public int MaxMP { get; set; }
    public int? HoverStacks { get; set; }

    public int Gil { get; set; }
    public string Profile { get; set; } = "No Profile Loaded";
    public string Client { get; set; } = string.Empty;
    public string? PartyLeader1 { get; set; }
    public string? PartyLeader2 { get; set; }
    public string? PartyLeader3 { get; set; }
    public string? AllianceLeader { get; set; }

    public List<string> Alliance { get; set; } = [];

    public ConcurrentQueue<Command> PriorityQue { get; set; } = [];
    public ConcurrentQueue<Command> NormalQue { get; set; } = [];
    public ConcurrentQueue<Command> CommandHistory { get; set; } = [];

    public List<Member> Party { get; set; } = [];
    public List<Member> Party2 { get; set; } = [];
    public List<Member> Party3 { get; set; } = [];
    public List<ItemDrop> Treasury { get; set; } = [];
    public List<Enemy> FightingPreview { get; set; } = [];

    public List<NPC> NPCs { get; set; } = [];
    public List<Member> PCs { get; set; } = [];
    public List<Enemy> Enemies { get; set; } = [];
    public ConcurrentBag<Enemy> PartyTable { get; set; } = [];

    public Dictionary<string, JobAbility> JobAbilities { get; set; } = [];
    public Dictionary<string, Spell> Spells { get; set; } = [];
    public Dictionary<string, Bag> Inventory { get; set; } = new()
    {
        { "0", new Bag() { ID = "0", Name = "Inventory", API = "inventory", Access = "Everywhere", Command = "inventory", Equip_From = true, }},
        { "1", new Bag() { ID = "1", Name = "Safe", API = "safe", Access = "Mog House", Command = "bank", Equip_From = false, } },
        { "2", new Bag() { ID = "2", Name = "Storage", API = "storage", Access = "Mog House", Command = "storage", Equip_From = false, } },
        { "3", new Bag() { ID = "3", Name = "Temp Items", API = "temporary", Access = "Situational", Command = "temporary", Equip_From = false, } },
        { "4", new Bag() { ID = "4", Name = "Locker", API = "locker", Access = "Mog House", Command = "locker", Equip_From = false, } },
        { "5", new Bag() { ID = "5", Name = "Satchel", API = "satchel", Access = "Everywhere", Command = "satchel", Equip_From = false, } },
        { "6", new Bag() { ID = "6", Name = "Sack", API = "sack", Access = "Everywhere", Command = "sack", Equip_From = false, } },
        { "7", new Bag() { ID = "7", Name = "Case", API = "case", Access = "Everywhere", Command = "case", Equip_From = false, } },
        { "8", new Bag() { ID = "8", Name = "Wardrobe", API = "wardrobe", Access = "Everywhere", Command = "wardrobe", Equip_From = true, } },
        { "9", new Bag() { ID = "9", Name = "Safe 2", API = "safe2", Access = "Mog House", Command = "bank2", Equip_From = false, } },
        { "10", new Bag() { ID = "10", Name = "Wardrobe 2", API = "wardrobe2", Access = "Everywhere", Command = "wardrobe2", Equip_From = true, } },
        { "11", new Bag() { ID = "11", Name = "Wardrobe 3", API = "wardrobe3", Access = "Everywhere", Command = "wardrobe3", Equip_From = true, } },
        { "12", new Bag() { ID = "12", Name = "Wardrobe 4", API = "wardrobe4", Access = "Everywhere", Command = "wardrobe4", Equip_From = true, } },
        { "13", new Bag() { ID = "13", Name = "Wardrobe 5", API = "wardrobe5", Access = "Everywhere", Command = "wardrobe5", Equip_From = true, } },
        { "14", new Bag() { ID = "14", Name = "Wardrobe 6", API = "wardrobe6", Access = "Everywhere", Command = "wardrobe6", Equip_From = true, } },
        { "15", new Bag() { ID = "15", Name = "Wardrobe 7", API = "wardrobe7", Access = "Everywhere", Command = "wardrobe7", Equip_From = true, } },
        { "16", new Bag() { ID = "16", Name = "Wardrobe 8", API = "wardrobe8", Access = "Everywhere", Command = "wardrobe8", Equip_From = true, } },
        { "17", new Bag() { ID = "17", Name = "Recycle", API = "recycle", Access = "Everywhere", Command = "recycle", Equip_From = false, } },
    };

    public Packets Packets { get; set; } = new();
    public ChatLog ChatLog { get; set; } = new();
    public World World { get; set; } = new();
    public NetworkStream? Stream { get; set; }
    public Engaged Engaged { get; set; } = new();
    public Position ServerPosition { get; set; } = new();
    public Songs Songs { get; set; } = new();

    [ObservableProperty] public partial Config Config { get; set; } = new();
}