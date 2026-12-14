namespace Silmaril_Client.Model.Silmaril.Packets.Data.Incoming
{
    internal class Incoming_0x032
    {
        //NPC Interaction Type 1
        public static List<Field> Packet { get; } =
        [
            new(){ Index = 0, Name = "ID",                 StartByte = 0x00, Type = DataType.bit_,      Bits = 9,                   Description = "NPC Interaction Type 1" },
            new(){ Index = 1, Name = "Size",               StartByte = 0x01, Type = DataType.bit_,      Bits = 7,   StartBit = 1,   Description = "Packet Size" },
            new(){ Index = 2, Name = "Sync",               StartByte = 0x02, Type = DataType.uint16_,                               Description = "Packet Sync" },
            new(){ Index = 3, Name = "NPC ID",             StartByte = 0x04, Type = DataType.uint32_,                               Description = "" },
            new(){ Index = 4, Name = "NPC Index",          StartByte = 0x08, Type = DataType.uint16_,                               Description = "" },
            new(){ Index = 5, Name = "Zone ID",            StartByte = 0x0A, Type = DataType.uint16_,                               Description = "Usually Zone ID" },
            new(){ Index = 6, Name = "Menu ID",            StartByte = 0x0C, Type = DataType.uint16_,                               Description = "" },
            new(){ Index = 7, Name = "Mode",               StartByte = 0x0E, Type = DataType.uint16_,                               Description = "" },
            new(){ Index = 8, Name = "Zone ID 2",          StartByte = 0x10, Type = DataType.uint16_,                               Description = "Usually Zone ID" },
            new(){ Index = 9, Name = "Menu ID 2",          StartByte = 0x11, Type = DataType.uint16_,                               Description = "" },
        ];
    }
}