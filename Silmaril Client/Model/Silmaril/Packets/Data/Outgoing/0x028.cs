namespace Silmaril_Client.Model.Silmaril.Packets.Data.Outgoing
{
    internal class Outgoing_0x028
    {
        //Drop Item
        public static List<Field> Packet { get; } =
        [
            new(){ Name = "ID",                 StartByte = 0x00, Type = DataType.bit_,      Bits = 9,                   Description = "Drop Item"  },
            new(){ Name = "Size",               StartByte = 0x01, Type = DataType.bit_,      Bits = 7,   StartBit = 1,   Description = "Packet Size" },
            new(){ Name = "Sync",               StartByte = 0x02, Type = DataType.uint16_,                               Description = "Packet Sync" },
            new(){ Name = "Count",              StartByte = 0x04, Type = DataType.uint32_,                               Description = "Number of Items to drop" },
            new(){ Name = "Bag",                StartByte = 0x08, Type = DataType.uint8_,                                Description = "Bag to drop item from" },
            new(){ Name = "Bag Index",          StartByte = 0x09, Type = DataType.uint8_,                                Description = "Position in bag" },
        ];
    }
}
