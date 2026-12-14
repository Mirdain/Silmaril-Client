namespace Silmaril_Client.Model.Silmaril.Packets.Data.Incoming
{
    internal class Incoming_0x020
    {
        //Item Updates
        public static List<Field> Packet { get; } =
        [
            new(){ Name = "ID",                 StartByte = 0x00, Type = DataType.bit_,      Bits = 9,                   Description = "Item Updates"  },
            new(){ Name = "Size",               StartByte = 0x01, Type = DataType.bit_,      Bits = 7,   StartBit = 1,   Description = "Packet Size" },
            new(){ Name = "Sync",               StartByte = 0x02, Type = DataType.uint16_,                               Description = "Packet Sync" },
            new(){ Name = "Count",              StartByte = 0x04, Type = DataType.uint32_,                               Description = "" },
            new(){ Name = "Bazaar",             StartByte = 0x08, Type = DataType.uint32_,                               Description = "" },
            new(){ Name = "Item",               StartByte = 0x0C, Type = DataType.uint16_,                               Description = "" },
            new(){ Name = "Bag",                StartByte = 0x0E, Type = DataType.uint8_,                                Description = "" },
            new(){ Name = "Index",              StartByte = 0x0F, Type = DataType.uint8_,                                Description = "" },
            new(){ Name = "Locked",             StartByte = 0x10, Type = DataType.uint8_,                                Description = "" },
        ];
    }
}