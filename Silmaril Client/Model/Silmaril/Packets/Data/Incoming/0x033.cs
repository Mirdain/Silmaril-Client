namespace Silmaril_Client.Model.Silmaril.Packets.Data.Incoming
{
    internal class Incoming_0x033
    {
        //NPC Interaction Type 2
        public static List<Field> Packet { get; } =
        [
            new(){ Index=00, Name = "ID",                 StartByte = 0x00, Type = DataType.bit_,      Bits = 9,                   Description = "NPC Interaction Type 2"  },
            new(){ Index=01, Name = "Size",               StartByte = 0x01, Type = DataType.bit_,      Bits = 7,   StartBit = 1,   Description = "Packet Size" },
            new(){ Index=02, Name = "Sync",               StartByte = 0x02, Type = DataType.uint16_,                               Description = "Packet Sync" },
            new(){ Index=03, Name = "NPC ID",             StartByte = 0x04, Type = DataType.uint32_,                               Description = "" },
            new(){ Index=04, Name = "NPC Index",          StartByte = 0x08, Type = DataType.uint16_,                               Description = "" },
            new(){ Index=05, Name = "Zone ID",            StartByte = 0x0A, Type = DataType.uint16_,                               Description = "Usually Zone ID" },
            new(){ Index=06, Name = "Menu ID",            StartByte = 0x0C, Type = DataType.uint16_,                               Description = "" },
            new(){ Index=07, Name = "Mode",               StartByte = 0x0E, Type = DataType.uint16_,                               Description = "" },
            new(){ Index=08, Name = "String 1",           StartByte = 0x10, Type = DataType.array_16,                              Description = "" },
            new(){ Index=09, Name = "String 2",           StartByte = 0x20, Type = DataType.array_16,                              Description = "" },
            new(){ Index=10, Name = "String 3",           StartByte = 0x30, Type = DataType.array_16,                              Description = "" },
            new(){ Index=11, Name = "String 4",           StartByte = 0x40, Type = DataType.array_16,                              Description = "" },
            new(){ Index=12, Name = "Menu Data 1",        StartByte = 0x50, Type = DataType.uint32_,                               Description = "" },
            new(){ Index=13, Name = "Menu Data 2",        StartByte = 0x54, Type = DataType.uint32_,                               Description = "" },
            new(){ Index=14, Name = "Menu Data 3",        StartByte = 0x58, Type = DataType.uint32_,                               Description = "" },
            new(){ Index=15, Name = "Menu Data 4",        StartByte = 0x5C, Type = DataType.uint32_,                               Description = "" },
            new(){ Index=16, Name = "Menu Data 5",        StartByte = 0x60, Type = DataType.uint32_,                               Description = "" },
            new(){ Index=17, Name = "Menu Data 6",        StartByte = 0x64, Type = DataType.uint32_,                               Description = "" },
            new(){ Index=18, Name = "Menu Data 7",        StartByte = 0x68, Type = DataType.uint32_,                               Description = "" },
            new(){ Index=19, Name = "Menu Data 8",        StartByte = 0x6C, Type = DataType.uint32_,                               Description = "" },
        ];
    }
}