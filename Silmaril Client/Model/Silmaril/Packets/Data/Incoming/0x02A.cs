namespace Silmaril_Client.Model.Silmaril.Packets.Data.Incoming
{
    internal class Incoming_0x02A
    {
        //Zone message
        public static List<Field> Packet { get; } =
        [
            new(){ Index = 00, Name = "ID",                 StartByte = 0x00, Type = DataType.bit_,      Bits = 9,                   Description = "Zone message" },
            new(){ Index = 01, Name = "Size",               StartByte = 0x01, Type = DataType.bit_,      Bits = 7,   StartBit = 1,   Description = "Packet Size" },
            new(){ Index = 02, Name = "Sync",               StartByte = 0x02, Type = DataType.uint16_,                               Description = "Packet Sync" },
            new(){ Index = 03, Name = "Target ID",          StartByte = 0x04, Type = DataType.uint32_,                               Description = "" },
            new(){ Index = 04, Name = "Param 1",            StartByte = 0x08, Type = DataType.uint32_,                               Description = "" },
            new(){ Index = 05, Name = "Param 2",            StartByte = 0x0C, Type = DataType.uint32_,                               Description = "" },
            new(){ Index = 06, Name = "Param 3",            StartByte = 0x10, Type = DataType.uint32_,                               Description = "" },
            new(){ Index = 07, Name = "Param 4",            StartByte = 0x14, Type = DataType.uint32_,                               Description = "" },
            new(){ Index = 08, Name = "Target Index",       StartByte = 0x18, Type = DataType.uint16_,                               Description = "" },
            new(){ Index = 09, Name = "Message ID",         StartByte = 0x1A, Type = DataType.uint16_,                               Description = "" },
            new(){ Index = 10, Name = "Type",               StartByte = 0x1C, Type = DataType.uint8_,                                Description = "" },
            new(){ Index = 11, Name = "Flag",               StartByte = 0x1D, Type = DataType.uint8_,                                Description = "" },
            new(){ Index = 12, Name = "String",             StartByte = 0x1E, Type = DataType.array_256,                             Description = "" },
        ];
    }
}