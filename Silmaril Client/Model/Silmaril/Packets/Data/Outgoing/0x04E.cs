namespace Silmaril_Client.Model.Silmaril.Packets.Data.Outgoing
{
    internal class Outgoing_0x04E
    {
        public static List<Field> Packet { get; } =
        [
            new(){ Name = "ID",                 StartByte = 0x00, Type = DataType.bit_,      Bits = 9,                   Description = "Auction House"  },
            new(){ Name = "Size",               StartByte = 0x01, Type = DataType.bit_,      Bits = 7,   StartBit = 1,   Description = "Packet Size" },
            new(){ Name = "Sync",               StartByte = 0x02, Type = DataType.uint16_,                               Description = "Packet Sync" },
            new(){ Name = "Command",            StartByte = 0x04, Type = DataType.uint8_,                                Description = "Command" },
            new(){ Name = "Auction Index",      StartByte = 0x05, Type = DataType.int8_,                                 Description = "Slot on the Auction House" },
        ];
        private static List<Field> Sell { get; } =
        [
            new(){ Name = "Price",              StartByte = 0x08, Type = DataType.uint32_,                               Description = "Item's Price" },
            new(){ Name = "Inventory Index",    StartByte = 0x0C, Type = DataType.uint16_,                               Description = "Slot in Inventory" },
            new(){ Name = "Item ID",            StartByte = 0x0E, Type = DataType.uint16_,                               Description = "Item being Sold" },
            new(){ Name = "Item Stack",         StartByte = 0x10, Type = DataType.uint32_,                               Description = "0 - Stack, 1 - Individual" },
        ];
        private static List<Field> Confirm { get; } =
        [
            new(){ Name = "Price",              StartByte = 0x08, Type = DataType.uint32_,                               Description = "Item's Price" },
            new(){ Name = "Inventory Index",    StartByte = 0x0C, Type = DataType.uint16_,                               Description = "Slot in Inventory" },
            new(){ Name = "Item Stack",         StartByte = 0x10, Type = DataType.uint32_,                               Description = "0 - Stack, 1 - Individual" },
        ];
        private static List<Field> Bid { get; } =
        [
            new(){ Name = "Price",              StartByte = 0x08, Type = DataType.uint32_,                               Description = "Item's Price" },
            new(){ Name = "Item ID",            StartByte = 0x0C, Type = DataType.uint16_,                               Description = "Item ID" },
            new(){ Name = "Item Stack",         StartByte = 0x10, Type = DataType.uint32_,                               Description = "0 - Stack, 1 - Individual" },
        ];
    }
}