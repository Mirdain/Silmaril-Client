namespace Silmaril_Client.Model.Silmaril.Packets.Data.Incoming
{
    internal class Incoming_0x0DD
    {
        //Member Update
        public static List<Field> Packet { get; } =
        [
            new(){ Name = "ID",                 StartByte = 0x00, Type = DataType.bit_,      Bits = 9,                   Description = "Member Update" },
            new(){ Name = "Size",               StartByte = 0x01, Type = DataType.bit_,      Bits = 7,   StartBit = 1,   Description = "Packet Size" },
            new(){ Name = "Sync",               StartByte = 0x02, Type = DataType.uint16_,                               Description = "Packet Sync" },
            new(){ Name = "Character ID",       StartByte = 0x04, Type = DataType.uint32_,                               Description = "Unique Server ID" },
            new(){ Name = "HP",                 StartByte = 0x08, Type = DataType.uint32_,                               Description = "" },
            new(){ Name = "MP",                 StartByte = 0x0C, Type = DataType.uint32_,                               Description = "" },
            new(){ Name = "TP",                 StartByte = 0x10, Type = DataType.uint32_,                               Description = "" },
            new(){ Name = "Party Number",       StartByte = 0x14, Type = DataType.bit_,      Bits = 2,                   Description = "" },
            new(){ Name = "Party Leader",       StartByte = 0x14, Type = DataType.bit_,      Bits = 1,   StartBit = 2,   Description = "" },
            new(){ Name = "Alliance Leader",    StartByte = 0x14, Type = DataType.bit_,      Bits = 1,   StartBit = 3,   Description = "" },
            new(){ Name = "Party Quartermaster",StartByte = 0x14, Type = DataType.bit_,      Bits = 1,   StartBit = 4,   Description = "" },
            new(){ Name = "Alliance QM",        StartByte = 0x14, Type = DataType.bit_,      Bits = 1,   StartBit = 5,   Description = "" },
            new(){ Name = "Level Sync",         StartByte = 0x14, Type = DataType.bit_,      Bits = 1,   StartBit = 8,   Description = "" },
            new(){ Name = "Character Index",    StartByte = 0x18, Type = DataType.uint16_,                               Description = "" },
            new(){ Name = "Member Number",      StartByte = 0x1A, Type = DataType.uint8_,                                Description = "" },
            new(){ Name = "Mog House Flag",     StartByte = 0x1B, Type = DataType.uint8_,                                Description = "" },
            new(){ Name = "Kind",               StartByte = 0x1C, Type = DataType.uint8_,                                Description = "" },
            new(){ Name = "HP %",               StartByte = 0x1D, Type = DataType.uint8_,                                Description = "" },
            new(){ Name = "MP %",               StartByte = 0x1E, Type = DataType.uint8_,                                Description = "" },
            new(){ Name = "Zone ID",            StartByte = 0x20, Type = DataType.uint16_,                               Description = "" },
            new(){ Name = "Main Job ID",        StartByte = 0x22, Type = DataType.uint8_,                                Description = "" },
            new(){ Name = "Main Job Level",     StartByte = 0x23, Type = DataType.uint8_,                                Description = "" },
            new(){ Name = "Sub Job ID",         StartByte = 0x24, Type = DataType.uint8_,                                Description = "" },
            new(){ Name = "Sub Job Level",      StartByte = 0x25, Type = DataType.uint8_,                                Description = "" },
            new(){ Name = "Master Job Level",   StartByte = 0x26, Type = DataType.uint8_,                                Description = "" },
            new(){ Name = "Master Job Unlocked",StartByte = 0x27, Type = DataType.bit_,      Bits = 1,                   Description = "" },
            new(){ Name = "Name",               StartByte = 0x28, Type = DataType.array_16,                              Description = "" },
        ];
    }
}