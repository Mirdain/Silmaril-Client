namespace Silmaril_Client.Model.Silmaril.Packets.Data.Outgoing
{
    internal class Outgoing_0x084
    {
        //Item Sell
        public static List<Field> Packet { get; } =
        [
            new(){ Name = "ID",                 StartByte = 0x00, Type = DataType.bit_,      Bits = 9,                   Description = "Item Sell" },
            new(){ Name = "Size",               StartByte = 0x01, Type = DataType.bit_,      Bits = 7,   StartBit = 1,   Description = "Packet Size" },
            new(){ Name = "Sync",               StartByte = 0x02, Type = DataType.uint16_,                               Description = "Packet Sync" },
            new(){ Name = "Count",              StartByte = 0x04, Type = DataType.uint32_,                               Description = "Quantity of the item to be sold." },
            new(){ Name = "Item ID",            StartByte = 0x08, Type = DataType.uint16_,                               Description = "" },
            new(){ Name = "Item Index",         StartByte = 0x0A, Type = DataType.uint16_,                               Description = "Position in inventory" },
        ];
    }
}