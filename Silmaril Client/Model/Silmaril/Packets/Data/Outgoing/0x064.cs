namespace Silmaril_Client.Model.Silmaril.Packets.Data.Outgoing
{
    internal class Outgoing_0x064
    {
        //Key Item View
        public static List<Field> Packet { get; } =
        [
            new(){ Name = "ID",                 StartByte = 0x00, Type = DataType.bit_,      Bits = 9,                   Description = "Digging Finished" },
            new(){ Name = "Size",               StartByte = 0x01, Type = DataType.bit_,      Bits = 7,   StartBit = 1,   Description = "Packet Size" },
            new(){ Name = "Sync",               StartByte = 0x02, Type = DataType.uint16_,                               Description = "Packet Sync" },
            new(){ Name = "Player ID",          StartByte = 0x04, Type = DataType.uint32_,                               Description = "Server ID of the Player" },
            new(){ Name = "KI Flags 1",         StartByte = 0x08, Type = DataType.uint32_,                               Description = "Flags for the viewed KI" },
            new(){ Name = "KI Flags 2",         StartByte = 0x0C, Type = DataType.uint32_,                               Description = "Flags for the viewed KI" },
            new(){ Name = "KI Flags 3",         StartByte = 0x10, Type = DataType.uint32_,                               Description = "Flags for the viewed KI" },
            new(){ Name = "KI Flags 4",         StartByte = 0x14, Type = DataType.uint32_,                               Description = "Flags for the viewed KI" },
            new(){ Name = "KI Flags 5",         StartByte = 0x18, Type = DataType.uint32_,                               Description = "Flags for the viewed KI" },
            new(){ Name = "KI Flags 6",         StartByte = 0x1C, Type = DataType.uint32_,                               Description = "Flags for the viewed KI" },
            new(){ Name = "KI Flags 7",         StartByte = 0x20, Type = DataType.uint32_,                               Description = "Flags for the viewed KI" },
            new(){ Name = "KI Flags 8",         StartByte = 0x24, Type = DataType.uint32_,                               Description = "Flags for the viewed KI" },
            new(){ Name = "KI Flags 9",         StartByte = 0x28, Type = DataType.uint32_,                               Description = "Flags for the viewed KI" },
            new(){ Name = "KI Flags 10",        StartByte = 0x2C, Type = DataType.uint32_,                               Description = "Flags for the viewed KI" },
            new(){ Name = "KI Flags 11",        StartByte = 0x30, Type = DataType.uint32_,                               Description = "Flags for the viewed KI" },
            new(){ Name = "KI Flags 12",        StartByte = 0x34, Type = DataType.uint32_,                               Description = "Flags for the viewed KI" },
            new(){ Name = "KI Flags 13",        StartByte = 0x38, Type = DataType.uint32_,                               Description = "Flags for the viewed KI" },
            new(){ Name = "KI Flags 14",        StartByte = 0x3C, Type = DataType.uint32_,                               Description = "Flags for the viewed KI" },
            new(){ Name = "KI Flags 15",        StartByte = 0x40, Type = DataType.uint32_,                               Description = "Flags for the viewed KI" },
            new(){ Name = "KI Flags 16",        StartByte = 0x44, Type = DataType.uint32_,                               Description = "Flags for the viewed KI" },
            new(){ Name = "Target Index",       StartByte = 0x48, Type = DataType.uint16_,                               Description = "Player Zone index" },
            new(){ Name = "Table Index",        StartByte = 0x4A, Type = DataType.uint16_,                               Description = "The Flag key item table index." },
        ];
    }
}