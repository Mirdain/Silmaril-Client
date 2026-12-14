namespace Silmaril_Client.Model.Silmaril.Packets.Data.Outgoing
{
    internal class Outgoing_0x0D8
    {
        //Private dungeon system
        public static List<Field> Packet { get; } =
        [
            new(){ Name = "ID",                 StartByte = 0x00, Type = DataType.bit_,      Bits = 9,                   Description = "Private dungeon system" },
            new(){ Name = "Size",               StartByte = 0x01, Type = DataType.bit_,      Bits = 7,   StartBit = 1,   Description = "Packet Size" },
            new(){ Name = "Sync",               StartByte = 0x02, Type = DataType.uint16_,                               Description = "Packet Sync" },
            new(){ Name = "Player Index",       StartByte = 0x04, Type = DataType.uint16_,                               Description = "" },
            new(){ Name = "Parameter 1",        StartByte = 0x06, Type = DataType.uint16_,                               Description = "" },
            new(){ Name = "Parameter 2",        StartByte = 0x08, Type = DataType.uint8_,                                Description = "" },
            new(){ Name = "Player ID",          StartByte = 0x0C, Type = DataType.uint32_,                               Description = "" },
            new(){ Name = "Data 1",             StartByte = 0x0D, Type = DataType.uint8_,                                Description = "Remaining 23 Bytes of Data X" },
        ];
    }
}