namespace Silmaril_Client.Model.Silmaril.Packets.Data.Incoming
{
    internal partial class Incoming_0x028
    {
        // Battle Message
        public static List<Field> Packet { get; } =
        [
            new(){ Name = "ID",                 StartByte = 0x00, Type = DataType.bit_,      Bits = 9,                         Description = "Battle Message"  },
            new(){ Name = "Size",               StartByte = 0x01, Type = DataType.bit_,      Bits = 7,   StartBit = 1,         Description = "Packet Size" },
            new(){ Name = "Sync",               StartByte = 0x02, Type = DataType.uint16_,                                     Description = "Packet Sync" },
            new(){ Name = "Message Size",       StartByte = 0x04, Type = DataType.uint8_,                                      Description = "" },
            new(){ Name = "Actor ID",           StartByte = 0x05, Type = DataType.uint32_,                                     Description = "" },
            new(){ Name = "Target Count",       StartByte = 0x09, Type = DataType.bit_,      Bits = 6,                         Description = "" },
            new(){ Name = "Result Count",       StartByte = 0x09, Type = DataType.bit_,      Bits = 4,   StartBit = 6,         Description = "" },
            new(){ Name = "Category",           StartByte = 0x09, Type = DataType.bit_,      Bits = 4,   StartBit = 10,        Description = "" },
            new(){ Name = "Param",              StartByte = 0x09, Type = DataType.bit_,      Bits = 32,  StartBit = 14,        Description = "" },
            new(){ Name = "Recast",             StartByte = 0x09, Type = DataType.bit_,      Bits = 32,  StartBit = 46,        Description = "Recast Timer of action" },
        ];
    }
}