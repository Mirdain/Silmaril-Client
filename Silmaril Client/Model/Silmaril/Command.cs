using Silmaril_Client.Connection;
using Silmaril_Client.Model.Applicaiton;
using Silmaril_Client.Model.Game;
using Silmaril_Client.Model.Silmaril.Packets;
using Silmaril_Client.Model.Silmaril.Packets.Tools;

namespace Silmaril_Client.Model.Silmaril;

public enum CommandType
{
    None,
    Block,
    Pause,
    JobAbility,
    Magic,
    WeaponSkill,
    Shoot,
    RunStop,
    RunTo,
    Face,
    Script,
    PacketOut,
    PacketIn,
    ChatInput,
    DirectInput,
}

public static class CommandTypeExtensions
{
    public static string GetDescription(this CommandType value) => value switch
    {
        CommandType.None => "None",
        CommandType.Block => "Block",
        CommandType.Pause => "Pause",
        CommandType.JobAbility => "Job Ability",
        CommandType.Magic => "Magic",
        CommandType.WeaponSkill => "Weaponskill",
        CommandType.Shoot => "Shoot",
        CommandType.RunStop => "Run Stop",
        CommandType.RunTo => "Run To",
        CommandType.Face => "Face",
        CommandType.Script => "Script",
        CommandType.PacketOut => "Packet Out",
        CommandType.PacketIn => "Packet In",
        CommandType.ChatInput => "Chat Input",
        CommandType.DirectInput => "Direct Input",
        _ => value.ToString()
    };
}

public class Command
{
    public string Source { get; set; } = string.Empty;
    public string Name { get; set; } = string.Empty;
    public string Log { get; set; } = string.Empty;
    public CommandType Type { get; set; } = CommandType.None;
    public bool Inject { get; set; }
    public object Action { get; set; } = new();
    public float Delay { get; set; }
    public List<string> Param { get; set; } = [];
    public Packet? Packet { get; set; }
    public DateTime Time { get; set; } = DateTime.UtcNow;

    public static void RunTo(Player player, Waypoint? waypoint, string source, bool walkMode)
    {
        if (waypoint is null) { return; }

        if (player.NormalQue.Any(x => x.Type == CommandType.RunTo)) { return; }
        if (player.PriorityQue.Any(x => x.Type == CommandType.RunTo)) { return; }

        player.PriorityQue.Enqueue(new()
        {
            Name = "Run To",
            Time = DateTime.UtcNow,
            Type = CommandType.RunTo,
            Source = source,
            Param =
            [
                (waypoint.Position.X - player.Position.X).ToString(),
                (waypoint.Position.Y - player.Position.Y).ToString(),
                (waypoint.Position.Z - player.Position.Z).ToString(),
                waypoint.Position.Heading.ToString(),
                walkMode ? "true" : "false",
            ],
        });
        player.State.Moving = true;
    }
    public static void RunStop(Player player, string source)
    {

        if (player.NormalQue.Any(x => x.Type == CommandType.RunStop)) { return; }
        if (player.PriorityQue.Any(x => x.Type == CommandType.RunStop)) { return; }

        player.PriorityQue.Enqueue(new()
        {
            Name = "Stop",
            Time = DateTime.UtcNow,
            Type = CommandType.RunStop,
            Source = source,
        });
        player.State.Following = false;
        player.State.Battle = false;
        player.State.Tether = false;
    }
    public static void Face(Player player, string angle, string source)
    {
        if (player.NormalQue.Any(x => x.Type == CommandType.Face)) { return; }
        if (player.PriorityQue.Any(x => x.Type == CommandType.Face)) { return; }

        player.NormalQue.Enqueue(new()
        {
            Name = "Face",
            Time = DateTime.UtcNow,
            Type = CommandType.Face,
            Source = source,
            Param = [angle],
        });
    }
    public static void ChatInput(Player player, string rawInput, string source)
    {
        player.NormalQue.Enqueue(new()
        {
            Name = "Chat Input",
            Time = DateTime.UtcNow,
            Type = CommandType.ChatInput,
            Param = [rawInput],
            Source = source,
        });
    }
    public static void DirectInput(Player player, string rawInput, string source)
    {
        player.PriorityQue.Enqueue(new()
        {
            Name = "Direct Input",
            Time = DateTime.UtcNow,
            Type = CommandType.DirectInput,
            Param = [rawInput],
            Source = source,
        });
    }
    public static void Spell(Player player, string source, Spell spell, object target)
    {
        string targetID;
        string targetIndex;
        string name;
        if (target is Enemy enemy) { targetID = enemy.ID; targetIndex = enemy.Index; name = enemy.Name; }
        else if (target is Member member) { targetID = member.ID; targetIndex = member.Index; name = member.Name; }
        else if (target is NPC npc) { targetID = npc.ID; targetIndex = npc.Index; name = npc.Name; }
        else if (target is Pet pet) { targetID = pet.ID; targetIndex = pet.Index; name = pet.Name; }
        else { return; }

        //Don't inject immediately - add the que stack
        Command command = new()
        {
            Name = spell.Name,
            Time = DateTime.UtcNow,
            Type = CommandType.Magic,
            Source = source,
            Action = spell,
            Delay = 2,
        };

        //Packet Injection Method
        if (player.Config.Options?.RawInput == true || player.Client.Contains("Ashita"))
        {
            Packet packet = Packet.Build(PacketDirection.Outgoing, 0x01A);
            packet.Set("Target ID", targetID);
            packet.Set("Target Index", targetIndex);
            packet.Set("Category", 3);
            packet.Set("Param 1", spell.ID);
            packet.Set("Param 2", spell.X);
            packet.Set("Param 3", spell.Y);
            packet.Set("Param 4", spell.Z);
            packet.Update(player);
            if (packet.Modified is null) { return; }

            command.Packet = packet;
            command.Inject = true;
            command.Param = [packet.ID.ToString(), Convert.ToHexString(packet.Modified)];
            command.Log = $"Outgoing [{packet.ID}]: {spell.Name} - {targetID} ({name})";
        }

        //Command String
        else
        {
            command.Param = [$"/ma \"{spell.Name}\" {targetID}"];
            command.Log = command.Param[0] + $" ({name})";
        }

        player.NormalQue.Enqueue(command);
    }
    public static void JobAbility(Player player, string source, JobAbility jobAbility, object target)
    {
        string targetID;
        string targetIndex;
        string name;
        if (target is Enemy enemy) { targetID = enemy.ID; targetIndex = enemy.Index; name = enemy.Name; }
        else if (target is Member member) { targetID = member.ID; targetIndex = member.Index; name = member.Name; }
        else if (target is NPC npc) { targetID = npc.ID; targetIndex = npc.Index; name = npc.Name; }
        else if (target is Pet pet) { targetID = pet.ID; targetIndex = pet.Index; name = pet.Name; }
        else { return; }

        //Don't inject immediately - add the que stack
        Command command = new()
        {
            Name = jobAbility.Name,
            Time = DateTime.UtcNow,
            Type = CommandType.JobAbility,
            Source = source,
            Action = jobAbility,
            Delay = 2,
        };

        //Packet Injection Method
        if (player.Config.Options?.RawInput == true || player.Client.Contains("Ashita"))
        {
            Packet packet = Packet.Build(PacketDirection.Outgoing, 0x01A);
            packet.Set("Target ID", targetID);
            packet.Set("Target Index", targetIndex);
            packet.Set("Category", 9);
            packet.Set("Param 1", jobAbility.ID);
            packet.Update(player);
            if (packet.Modified is null) { return; }
            command.Packet = packet;
            command.Inject = true;
            command.Param = [packet.ID.ToString(), Convert.ToHexString(packet.Modified)];
            command.Log = $"Outgoing [{packet.ID}]: {jobAbility.Name} - {targetID} ({name})";
        }

        //Command String
        else
        {
            command.Param = [$"/ja \"{jobAbility.Name}\" {targetID}"];
            command.Log = command.Param[0] + $" ({name})";
        }
        player.NormalQue.Enqueue(command);
    }
    public static void InjectPacket(Stream? client, Player player, Packet packet, string source)
    {
        if (packet.Modified is null) { return; }
        Command command = new()
        {
            Name = "Inject Packet",
            Time = DateTime.UtcNow,
            Source = source,
            Packet = packet,
            Inject = true,
            Param = [packet.ID.ToString(), Convert.ToHexString(packet.Modified)],
            Delay = 0,
        };
        command.Packet.Time = DateTime.UtcNow;
        if (packet.Direction == PacketDirection.Outgoing)
        {
            command.Type = CommandType.PacketOut;
            command.Log = $"Outgoing Packet [{packet.ID}]";
        }
        else
        {
            command.Type = CommandType.PacketIn;
            command.Log = $"Incoming Packet [{packet.ID}]";
        }
        Send(client, player, command);
    }

    //Now send command to game and record in log
    public static void Send(Stream? client, Player player, Command sendCommand)
    {
        string command;
        if (sendCommand.Inject)
        {
            if (sendCommand.Packet is null) { return; }

            if (sendCommand.Packet.Direction == PacketDirection.Outgoing) { command = "PacketOut"; }
            else { command = "PacketIn"; }
        }
        else { command = sendCommand.Type.ToString(); }

        ClientCommand clientCommand = new()
        {
            Command = ClientCommandType.Control,
            PlayerName = player.ID,
            Parameter = $"{command}|{string.Join("|", sendCommand.Param)}",
        };

        //Send and Remove the action
        Task.Run(() => SendData.ToServer(clientCommand));
    }
}