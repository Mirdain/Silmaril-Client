namespace Silmaril_Client.Model.Silmaril.Packets.Data.Outgoing
{
    internal class Outgoing_0x0AC
    {
        //Guild NPC Sell
        public static List<Field> Packet { get; } =
        [
            new(){ Name = "ID",                 StartByte = 0x00, Type = DataType.bit_,      Bits = 9,                   Description = "Guild NPC Sell" },
            new(){ Name = "Size",               StartByte = 0x01, Type = DataType.bit_,      Bits = 7,   StartBit = 1,   Description = "Packet Size" },
            new(){ Name = "Sync",               StartByte = 0x02, Type = DataType.uint16_,                               Description = "Packet Sync" },
            new(){ Name = "Item ID",            StartByte = 0x04, Type = DataType.uint16_,                               Description = "" },
            new(){ Name = "Inventory Index",    StartByte = 0x06, Type = DataType.uint8_,                                Description = "Always 0" },
            new(){ Name = "Count",              StartByte = 0x07, Type = DataType.uint8_,                                Description = "Quantity of the item to be purchased." },
        ];
    }
}