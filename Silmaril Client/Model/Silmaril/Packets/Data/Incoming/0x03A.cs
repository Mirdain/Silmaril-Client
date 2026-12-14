namespace Silmaril_Client.Model.Silmaril.Packets.Data.Incoming
{
    internal class Incoming_0x03A
    {
        //Independent Animation
        public static List<Field> Packet { get; } =
        [
            new(){ Name = "ID",                 StartByte = 0x00, Type = DataType.bit_,      Bits = 9,                   Description = "Independent Animation" },
            new(){ Name = "Size",               StartByte = 0x01, Type = DataType.bit_,      Bits = 7,   StartBit = 1,   Description = "Packet Size" },
            new(){ Name = "Sync",               StartByte = 0x02, Type = DataType.uint16_,                               Description = "Packet Sync" },
            new(){ Name = "Actor ID",           StartByte = 0x04, Type = DataType.uint32_,                               Description = "" },
            new(){ Name = "Target ID",          StartByte = 0x08, Type = DataType.uint32_,                               Description = "" },
            new(){ Name = "Actor Index",        StartByte = 0x0C, Type = DataType.uint16_,                               Description = "" },
            new(){ Name = "Target Index",       StartByte = 0x0E, Type = DataType.uint16_,                               Description = "" },
            new(){ Name = "Animation",          StartByte = 0x10, Type = DataType.uint16_,                               Description = "" },
            new(){ Name = "Type",               StartByte = 0x12, Type = DataType.uint8_,                                Description = "0 = Magic, 1 = Item, 2 = JA, 3 = Environment" },
        ];
    }
}