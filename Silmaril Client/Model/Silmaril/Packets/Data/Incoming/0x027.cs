namespace Silmaril_Client.Model.Silmaril.Packets.Data.Incoming
{
    internal class Incoming_0x027
    {
        //DAT Message
        public static List<Field> Packet { get; } =
        [
            new(){ Name = "ID",                 StartByte = 0x00, Type = DataType.bit_,      Bits = 9,                   Description = "DAT Message" },
            new(){ Name = "Size",               StartByte = 0x01, Type = DataType.bit_,      Bits = 7,   StartBit = 1,   Description = "Packet Size" },
            new(){ Name = "Sync",               StartByte = 0x02, Type = DataType.uint16_,                               Description = "Packet Sync" },
            new(){ Name = "Entity ID",          StartByte = 0x04, Type = DataType.uint32_,                               Description = "" },
            new(){ Name = "Entity Index",       StartByte = 0x08, Type = DataType.uint16_,                               Description = "" },
            new(){ Name = "Message Number",     StartByte = 0x0A, Type = DataType.uint16_,                               Description = "" },
            new(){ Name = "Type",               StartByte = 0x0C, Type = DataType.uint16_,                               Description = "" },
            new(){ Name = "Flag",               StartByte = 0x0E, Type = DataType.uint8_,                                Description = "" },
            new(){ Name = "String 1 Param 1",   StartByte = 0x10, Type = DataType.uint32_,                               Description = "Display messages DAT files" },
            new(){ Name = "String 1 Param 2",   StartByte = 0x14, Type = DataType.uint32_,                               Description = "Display messages DAT files" },
            new(){ Name = "String 1 Param 3",   StartByte = 0x18, Type = DataType.uint32_,                               Description = "Display messages DAT files" },
            new(){ Name = "String 1Param 4",    StartByte = 0x1C, Type = DataType.uint32_,                               Description = "Display messages DAT files" },
            new(){ Name = "String 1",           StartByte = 0x20, Type = DataType.array_256,                             Description = "" },
            new(){ Name = "String 2",           StartByte = 0x40, Type = DataType.array_128,                             Description = "" },
            new(){ Name = "String 2 Param 1",   StartByte = 0x50, Type = DataType.uint32_,                               Description = "" },
            new(){ Name = "String 2 Param 2",   StartByte = 0x54, Type = DataType.uint32_,                               Description = "" },
            new(){ Name = "String 2 Param 3",   StartByte = 0x58, Type = DataType.uint32_,                               Description = "" },
            new(){ Name = "String 2 Param 4",   StartByte = 0x5C, Type = DataType.uint32_,                               Description = "" },
            new(){ Name = "String 2 Param 5",   StartByte = 0x60, Type = DataType.uint32_,                               Description = "" },
            new(){ Name = "String 2 Param 6",   StartByte = 0x64, Type = DataType.uint32_,                               Description = "" },
            new(){ Name = "String 2 Param 7",   StartByte = 0x68, Type = DataType.uint32_,                               Description = "" },
            new(){ Name = "String 2 Param 8",   StartByte = 0x6C, Type = DataType.uint32_,                               Description = "" },
        ];
    }
}