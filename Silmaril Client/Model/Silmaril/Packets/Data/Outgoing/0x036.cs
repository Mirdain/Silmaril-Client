namespace Silmaril_Client.Model.Silmaril.Packets.Data.Outgoing
{
    internal class Outgoing_0x036
    {
        //NPC Trade
        public static List<Field> Packet { get; } =
        [
            new(){ Name = "ID",                 StartByte = 0x00, Type = DataType.bit_,      Bits = 9,                   Description = "NPC Trade"  },
            new(){ Name = "Size",               StartByte = 0x01, Type = DataType.bit_,      Bits = 7,   StartBit = 1,   Description = "Packet Size" },
            new(){ Name = "Sync",               StartByte = 0x02, Type = DataType.uint16_,                               Description = "Packet Sync" },
            new(){ Name = "Entity ID",          StartByte = 0x04, Type = DataType.uint32_,                               Description = "NPC server ID to trade" },

            new(){ Name = "Slot 0 Count",       StartByte = 0x08, Type = DataType.uint32_,                               Description = "Number of Items Trading" },
            new(){ Name = "Slot 1 Count",       StartByte = 0x0C, Type = DataType.uint32_,                               Description = "Number of Items Trading" },
            new(){ Name = "Slot 2 Count",       StartByte = 0x10, Type = DataType.uint32_,                               Description = "Number of Items Trading" },
            new(){ Name = "Slot 3 Count",       StartByte = 0x14, Type = DataType.uint32_,                               Description = "Number of Items Trading" },
            new(){ Name = "Slot 4 Count",       StartByte = 0x18, Type = DataType.uint32_,                               Description = "Number of Items Trading" },
            new(){ Name = "Slot 5 Count",       StartByte = 0x1C, Type = DataType.uint32_,                               Description = "Number of Items Trading" },
            new(){ Name = "Slot 6 Count",       StartByte = 0x20, Type = DataType.uint32_,                               Description = "Number of Items Trading" },
            new(){ Name = "Slot 7 Count",       StartByte = 0x24, Type = DataType.uint32_,                               Description = "Number of Items Trading" },
            new(){ Name = "Slot 8 Count",       StartByte = 0x28, Type = DataType.uint32_,                               Description = "Number of Items Trading" },
            new(){ Name = "Slot 9 (Unused)",    StartByte = 0x2C, Type = DataType.uint32_,                               Description = "Number of Items Trading" },

            new(){ Name = "Slot 0 Item Index",  StartByte = 0x30, Type = DataType.uint8_,                                Description = "Inventory Index of Item" },
            new(){ Name = "Slot 1 Item Index",  StartByte = 0x31, Type = DataType.uint8_,                                Description = "Inventory Index of Item" },
            new(){ Name = "Slot 2 Item Index",  StartByte = 0x32, Type = DataType.uint8_,                                Description = "Inventory Index of Item" },
            new(){ Name = "Slot 3 Item Index",  StartByte = 0x33, Type = DataType.uint8_,                                Description = "Inventory Index of Item" },
            new(){ Name = "Slot 4 Item Index",  StartByte = 0x34, Type = DataType.uint8_,                                Description = "Inventory Index of Item" },
            new(){ Name = "Slot 5 Item Index",  StartByte = 0x35, Type = DataType.uint8_,                                Description = "Inventory Index of Item" },
            new(){ Name = "Slot 6 Item Index",  StartByte = 0x36, Type = DataType.uint8_,                                Description = "Inventory Index of Item" },
            new(){ Name = "Slot 7 Item Index",  StartByte = 0x37, Type = DataType.uint8_,                                Description = "Inventory Index of Item" },
            new(){ Name = "Slot 8 Item Index",  StartByte = 0x38, Type = DataType.uint8_,                                Description = "Inventory Index of Item" },
            new(){ Name = "Slot 9 (Unused)",    StartByte = 0x39, Type = DataType.uint8_,                                Description = "Inventory Index of Item" },

            new(){ Name = "Entity Index",       StartByte = 0x3A, Type = DataType.uint16_,                               Description = "NPC Zone Index" },
            new(){ Name = "Number of Items",    StartByte = 0x3C, Type = DataType.uint8_,                                Description = "Number of Items trading" },
            new(){ Name = "Padding 0x03D",      StartByte = 0x3D, Type = DataType.uint8_,                                Description = "" },
            new(){ Name = "Padding 0x03E",      StartByte = 0x3D, Type = DataType.uint8_,                                Description = "" },
            new(){ Name = "Padding 0x03F",      StartByte = 0x3D, Type = DataType.uint8_,                                Description = "" },
        ];
    }
}