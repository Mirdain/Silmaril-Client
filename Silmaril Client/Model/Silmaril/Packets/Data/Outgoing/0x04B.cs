namespace Silmaril_Client.Model.Silmaril.Packets.Data.Outgoing
{
    internal class Outgoing_0x04B
    {
        //Request Data
        public static List<Field> Packet { get; } =
        [
            new(){ Name = "ID",                 StartByte = 0x00, Type = DataType.bit_,      Bits = 9,                   Description = "Request Data"  },
            new(){ Name = "Size",               StartByte = 0x01, Type = DataType.bit_,      Bits = 7,   StartBit = 1,   Description = "Packet Size" },
            new(){ Name = "Sync",               StartByte = 0x02, Type = DataType.uint16_,                               Description = "Packet Sync" },
            new(){ Name = "Command",            StartByte = 0x04, Type = DataType.uint8_,                                Description = "The fragment command." },
            new(){ Name = "Result",             StartByte = 0x05, Type = DataType.int8_,                                 Description = "The fragment result." },
            new(){ Name = "Fragment Value 1",   StartByte = 0x06, Type = DataType.uint8_,                                Description = "The fragment value. (1)" },
            new(){ Name = "Fragment Value 2",   StartByte = 0x07, Type = DataType.uint8_,                                Description = "The fragment value. (1)" },
            new(){ Name = "Time Stamp",         StartByte = 0x08, Type = DataType.int32_,                                Description = "The fragment timestamp." },
            new(){ Name = "Size",               StartByte = 0x0C, Type = DataType.int32_,                                Description = "The fragment total size." },
            new(){ Name = "Offset",             StartByte = 0x10, Type = DataType.int32_,                                Description = "The fragment data offset." },
            new(){ Name = "Data Size",          StartByte = 0x14, Type = DataType.int32_,                                Description = "The fragment data size." },
        ];
    }
}