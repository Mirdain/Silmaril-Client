namespace Silmaril_Client.Model.Silmaril.Packets.Data.Outgoing
{
    internal class Outgoing_0x015
    {
        //Standard Client
        public static List<Field> Packet { get; } =
        [
            new(){ Name = "ID",                 StartByte = 0x00, Type = DataType.bit_,      Bits = 9,                   Description = "Client Update"  },
            new(){ Name = "Size",               StartByte = 0x01, Type = DataType.bit_,      Bits = 7,   StartBit = 1,   Description = "Packet Size" },
            new(){ Name = "Sync",               StartByte = 0x02, Type = DataType.uint16_,                               Description = "Packet Sync" },
            new(){ Name = "X",                  StartByte = 0x04, Type = DataType.float_,                                Description = "Player X Position" },
            new(){ Name = "Y",                  StartByte = 0x0C, Type = DataType.float_,                                Description = "Player Z Position" },
            new(){ Name = "Z",                  StartByte = 0x08, Type = DataType.float_,                                Description = "Player Y Position" },
            new(){ Name = "Move Flame",         StartByte = 0x12, Type = DataType.uint16_,                               Description = "Run Distance" },
            new(){ Name = "Rotation",           StartByte = 0x14, Type = DataType.uint8_,                                Description = "Entity Direction" },
            new(){ Name = "Target Mode",        StartByte = 0x15, Type = DataType.bit_,      Bits = 1,                   Description = "Reflected from Server" },
            new(){ Name = "Run Mode",           StartByte = 0x15, Type = DataType.bit_,      Bits = 1,   StartBit = 1,   Description = "Reflected from Server" },
            new(){ Name = "Ground Mode",        StartByte = 0x15, Type = DataType.bit_,      Bits = 1,   StartBit = 2,   Description = "Reflected from Server" },
            new(){ Name = "Target",             StartByte = 0x16, Type = DataType.uint16_,                               Description = "Targeted Entity" },
            new(){ Name = "Client Tick",        StartByte = 0x18, Type = DataType.uint32_,                               Description = "Client Timestamp in ms" },
            new(){ Name = "Padding 0x1C",       StartByte = 0x1C, Type = DataType.uint32_,                               Description = "" },
        ];
    }
}