namespace Silmaril_Client.Model.Silmaril.Packets.Data.Outgoing
{
    internal class Outgoing_0x066
    {
        //Fishing Game
        public static List<Field> Packet { get; } =
        [
            new(){ Name = "ID",                 StartByte = 0x00, Type = DataType.bit_,      Bits = 9,                   Description = "Fishing Game" },
            new(){ Name = "Size",               StartByte = 0x01, Type = DataType.bit_,      Bits = 7,   StartBit = 1,   Description = "Packet Size" },
            new(){ Name = "Sync",               StartByte = 0x02, Type = DataType.uint16_,                               Description = "Packet Sync" },
            new(){ Name = "Player ID",          StartByte = 0x04, Type = DataType.uint32_,                               Description = "Server ID of the Player" },
            new(){ Name = "Fishing Parameter",  StartByte = 0x08, Type = DataType.uint32_,                               Description = "Determines the Mode" },
            new(){ Name = "Player Index",       StartByte = 0x0C, Type = DataType.uint32_,                               Description = "Zone Index of the Player" },
            new(){ Name = "Mode",               StartByte = 0x10, Type = DataType.uint8_,                                Description = "State of Player" },
            new(){ Name = "Fishing Parameter 2",StartByte = 0x12, Type = DataType.uint32_,                               Description = "Flags for the viewed KI" },
        ];
    }
}