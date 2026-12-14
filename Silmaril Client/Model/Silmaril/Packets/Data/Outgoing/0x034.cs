namespace Silmaril_Client.Model.Silmaril.Packets.Data.Outgoing
{
    internal class Outgoing_0x034
    {
        //Trade Offer
        public static List<Field> Packet { get; } =
        [
            new(){ Name = "ID",                 StartByte = 0x00, Type = DataType.bit_,      Bits = 9,                   Description = "Trade Offer"  },
            new(){ Name = "Size",               StartByte = 0x01, Type = DataType.bit_,      Bits = 7,   StartBit = 1,   Description = "Packet Size" },
            new(){ Name = "Sync",               StartByte = 0x02, Type = DataType.uint16_,                               Description = "Packet Sync" },
            new(){ Name = "Count",              StartByte = 0x04, Type = DataType.uint32_,                               Description = "Number of Items to trade" },
            new(){ Name = "Item",               StartByte = 0x08, Type = DataType.uint16_,                               Description = "Item Trading" },
            new(){ Name = "Inventory Index",    StartByte = 0x0A, Type = DataType.uint8_,                                Description = "Location in inventory" },
            new(){ Name = "Trade Slot",         StartByte = 0x0B, Type = DataType.uint8_,                                Description = "Position in trade window" },
        ];
    }
}
