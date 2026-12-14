namespace Silmaril_Client.Model.Silmaril.Packets.Data.Incoming
{
    internal class Incoming_0x029
    {
        //Battle Messages
        public static List<Field> Packet { get; } =
        [
            new(){ Name = "ID",                 StartByte = 0x00, Type = DataType.bit_,      Bits = 9,                   Description = "Battle Messages"  },
            new(){ Name = "Size",               StartByte = 0x01, Type = DataType.bit_,      Bits = 7,   StartBit = 1,   Description = "Packet Size" },
            new(){ Name = "Sync",               StartByte = 0x02, Type = DataType.uint16_,                               Description = "Packet Sync" },
            new(){ Name = "Actor ID",           StartByte = 0x04, Type = DataType.uint32_,                               Description = "" },
            new(){ Name = "Target ID",          StartByte = 0x08, Type = DataType.uint32_,                               Description = "" },
            new(){ Name = "Param 1",            StartByte = 0x0C, Type = DataType.uint32_,                               Description = "" },
            new(){ Name = "Param 2",            StartByte = 0x10, Type = DataType.uint32_,                               Description = "" },
            new(){ Name = "Actor Index",        StartByte = 0x14, Type = DataType.uint16_,                               Description = "" },
            new(){ Name = "Target Index",       StartByte = 0x16, Type = DataType.uint16_,                               Description = "" },
            new(){ Name = "Message Number",     StartByte = 0x18, Type = DataType.uint16_,                               Description = "" },
            new(){ Name = "Type",               StartByte = 0x1A, Type = DataType.uint8_,                                Description = "" },
        ];
    }
}