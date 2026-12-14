namespace Silmaril_Client.Model.Silmaril.Packets.Data.Incoming
{
    public class Incoming_0x0DF
    {
        //Member Update
        public static List<Field> Packet { get; } =
        [
            new(){ Name = "ID",                 StartByte = 0x00, Type = DataType.bit_,      Bits = 9,                   Description = "Member Update"  },
            new(){ Name = "Size",               StartByte = 0x01, Type = DataType.bit_,      Bits = 7,   StartBit = 1,   Description = "Packet Size" },
            new(){ Name = "Sync",               StartByte = 0x02, Type = DataType.uint16_,                               Description = "Packet Sync" },
            new(){ Name = "Character ID",       StartByte = 0x04, Type = DataType.uint32_,                               Description = "Unique Server ID" },
            new(){ Name = "HP",                 StartByte = 0x08, Type = DataType.uint32_,                               Description = "" },
            new(){ Name = "MP",                 StartByte = 0x0C, Type = DataType.uint32_,                               Description = "" },
            new(){ Name = "TP",                 StartByte = 0x10, Type = DataType.uint32_,                               Description = "" },
            new(){ Name = "Character Index",    StartByte = 0x14, Type = DataType.uint16_,                               Description = "" },
            new(){ Name = "HP %",               StartByte = 0x16, Type = DataType.uint8_,                                Description = "" },
            new(){ Name = "MP %",               StartByte = 0x17, Type = DataType.uint8_,                                Description = "" },
            new(){ Name = "Open Mog House",     StartByte = 0x19, Type = DataType.uint8_,                                Description = "" },
            new(){ Name = "Zone ID",            StartByte = 0x1A, Type = DataType.uint16_,                               Description = "" },
            new(){ Name = "Monstrosity Species",StartByte = 0x1C, Type = DataType.uint16_,                               Description = "" },
            new(){ Name = "Monstrosity Name 1", StartByte = 0x1E, Type = DataType.uint8_,                                Description = "" },
            new(){ Name = "Monstrosity Name 2", StartByte = 0x1F, Type = DataType.uint8_,                                Description = "" },
            new(){ Name = "Main Job ID",        StartByte = 0x20, Type = DataType.uint8_,                                Description = "" },
            new(){ Name = "Main Job Level",     StartByte = 0x21, Type = DataType.uint8_,                                Description = "" },
            new(){ Name = "Sub Job ID",         StartByte = 0x22, Type = DataType.uint8_,                                Description = "" },
            new(){ Name = "Sub Job Level",      StartByte = 0x23, Type = DataType.uint8_,                                Description = "" },
            new(){ Name = "Master Job Level",   StartByte = 0x24, Type = DataType.uint8_,                                Description = "" },
            new(){ Name = "Master Job Unlocked",StartByte = 0x25, Type = DataType.bit_,      Bits = 1,                   Description = "" },
            new(){ Name = "Master Job Capped",  StartByte = 0x25, Type = DataType.bit_,      Bits = 1,   StartBit = 1,  Description = "" },
        ];
    }
}