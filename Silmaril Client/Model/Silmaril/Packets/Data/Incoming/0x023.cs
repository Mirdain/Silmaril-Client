namespace Silmaril_Client.Model.Silmaril.Packets.Data.Incoming
{
    internal class Incoming_0x023
    {
        //Trade Item
        public static List<Field> Packet { get; } =
        [
            new(){ Name = "ID",                 StartByte = 0x00, Type = DataType.bit_,      Bits = 9,                   Description = "Trade Item" },
            new(){ Name = "Size",               StartByte = 0x01, Type = DataType.bit_,      Bits = 7,   StartBit = 1,   Description = "Packet Size" },
            new(){ Name = "Sync",               StartByte = 0x02, Type = DataType.uint16_,                               Description = "Packet Sync" },
            new(){ Name = "Count",              StartByte = 0x04, Type = DataType.uint32_,                               Description = "" },
            new(){ Name = "Trade Count",        StartByte = 0x08, Type = DataType.uint16_,                               Description = "" },
            new(){ Name = "Item",               StartByte = 0x0A, Type = DataType.uint16_,                               Description = "" },
            new(){ Name = "Free Space",         StartByte = 0x0C, Type = DataType.uint8_,                                Description = "" },
            new(){ Name = "Slot",               StartByte = 0x0D, Type = DataType.uint8_,                                Description = "" },
        ];
    }
}