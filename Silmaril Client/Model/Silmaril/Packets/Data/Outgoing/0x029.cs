namespace Silmaril_Client.Model.Silmaril.Packets.Data.Outgoing
{
    internal class Outgoing_0x029
    {
        //Move Item
        public static List<Field> Packet { get; } =
        [
            new(){ Name = "ID",                 StartByte = 0x00, Type = DataType.bit_,      Bits = 9,                   Description = "Move Item"  },
            new(){ Name = "Size",               StartByte = 0x01, Type = DataType.bit_,      Bits = 7,   StartBit = 1,   Description = "Packet Size" },
            new(){ Name = "Sync",               StartByte = 0x02, Type = DataType.uint16_,                               Description = "Packet Sync" },
            new(){ Name = "Count",              StartByte = 0x04, Type = DataType.uint32_,                               Description = "Number of Items to move" },
            new(){ Name = "Source Bag",         StartByte = 0x08, Type = DataType.uint8_,                                Description = "Bag to move item from" },
            new(){ Name = "Destination Bag",    StartByte = 0x09, Type = DataType.uint8_,                                Description = "Bag to move item to" },
            new(){ Name = "Source Index",       StartByte = 0x0A, Type = DataType.uint8_,                                Description = "Position in bag" },
            new(){ Name = "Destination Index",  StartByte = 0x0B, Type = DataType.uint8_,                                Description = "0x52 when moving between bags" },
        ];
    }
}
