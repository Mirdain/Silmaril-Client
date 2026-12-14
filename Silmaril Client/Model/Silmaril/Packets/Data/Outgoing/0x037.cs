namespace Silmaril_Client.Model.Silmaril.Packets.Data.Outgoing
{
    internal class Outgoing_0x037
    {
        //Use Item
        public static List<Field> Packet { get; } =
        [
            new(){ Name = "ID",                 StartByte = 0x00, Type = DataType.bit_,      Bits = 9,                   Description = "Use Item"  },
            new(){ Name = "Size",               StartByte = 0x01, Type = DataType.bit_,      Bits = 7,   StartBit = 1,   Description = "Packet Size" },
            new(){ Name = "Sync",               StartByte = 0x02, Type = DataType.uint16_,                               Description = "Packet Sync" },
            new(){ Name = "Player ID",          StartByte = 0x04, Type = DataType.uint32_,                               Description = "Player Server ID" },
            new(){ Name = "Player Index",       StartByte = 0x0C, Type = DataType.uint16_,                               Description = "Player Zone Index" },
            new(){ Name = "Slot",               StartByte = 0x0E, Type = DataType.uint8_,                                Description = "Inventory Slot Item is in" },
            new(){ Name = "Bag",                StartByte = 0x10, Type = DataType.uint8_,                                Description = "Number of Items Trading" },
        ];
    }
}
