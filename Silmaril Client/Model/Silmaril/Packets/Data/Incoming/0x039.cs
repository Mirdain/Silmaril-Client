namespace Silmaril_Client.Model.Silmaril.Packets.Data.Incoming
{
    internal class Incoming_0x039
    {
        //Environmental Animation
        public static List<Field> Packet { get; } =
        [
            new(){ Name = "ID",                 StartByte = 0x00, Type = DataType.bit_,      Bits = 9,                   Description = "Environmental Animation" },
            new(){ Name = "Size",               StartByte = 0x01, Type = DataType.bit_,      Bits = 7,   StartBit = 1,   Description = "Packet Size" },
            new(){ Name = "Sync",               StartByte = 0x02, Type = DataType.uint16_,                               Description = "Packet Sync" },
            new(){ Name = "Actor ID",           StartByte = 0x04, Type = DataType.uint32_,                               Description = "" },
            new(){ Name = "Target ID",          StartByte = 0x08, Type = DataType.uint32_,                               Description = "" },
            new(){ Name = "Animation",          StartByte = 0x0C, Type = DataType.uint32_,                               Description = "" },
            new(){ Name = "Actor Index",        StartByte = 0x10, Type = DataType.uint16_,                               Description = "" },
            new(){ Name = "Target Index",       StartByte = 0x12, Type = DataType.uint16_,                               Description = "" },
        ];
    }
}