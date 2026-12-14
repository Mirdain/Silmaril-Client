namespace Silmaril_Client.Model.Silmaril.Packets.Data.Outgoing
{
    internal class Outgoing_0x05D
    {
        //Emote
        public static List<Field> Packet { get; } =
        [
            new(){ Name = "ID",                 StartByte = 0x00, Type = DataType.bit_,      Bits = 9,                   Description = "Player Emote" },
            new(){ Name = "Size",               StartByte = 0x01, Type = DataType.bit_,      Bits = 7,   StartBit = 1,   Description = "Packet Size" },
            new(){ Name = "Sync",               StartByte = 0x02, Type = DataType.uint16_,                               Description = "Packet Sync" },
            new(){ Name = "Target ID",          StartByte = 0x04, Type = DataType.uint32_,                               Description = "Server ID of the NPC" },
            new(){ Name = "Target Index",       StartByte = 0x08, Type = DataType.uint16_,                               Description = "NPC Zone index" },
            new(){ Name = "Emote ID",           StartByte = 0x0A, Type = DataType.uint8_,                                Description = "ID of the emote" },
            new(){ Name = "Mode",               StartByte = 0x0B, Type = DataType.uint8_,                                Description = "0 - Both, 1 - Text, 2 - Motion" },
            new(){ Name = "Parameter",          StartByte = 0x0B, Type = DataType.uint16_,                               Description = "Paramter for the Emote" },
        ];
    }
}