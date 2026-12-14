namespace Silmaril_Client.Model.Silmaril.Packets.Data.Incoming
{
    internal class Incoming_0x01D
    {
        //Finish Inventory
        public static List<Field> Packet { get; } =
        [
            new(){ Name = "ID",                 StartByte = 0x00, Type = DataType.bit_,      Bits = 9,                   Description = "Inventory Loading Status"  },
            new(){ Name = "Size",               StartByte = 0x01, Type = DataType.bit_,      Bits = 7,   StartBit = 1,   Description = "Packet Size" },
            new(){ Name = "Sync",               StartByte = 0x02, Type = DataType.uint16_,                               Description = "Packet Sync" },
            new(){ Name = "All Loaded",         StartByte = 0x04, Type = DataType.uint8_,                                Description = "" },
            new(){ Name = "Update Number",      StartByte = 0x05, Type = DataType.uint8_,                                Description = "" },
            new(){ Name = "Inventory Loaded",   StartByte = 0x08, Type = DataType.bit_,      Bits = 1,                   Description = "" },
            new(){ Name = "Safe Loaded",        StartByte = 0x08, Type = DataType.bit_,      Bits = 1,   StartBit = 1,   Description = "" },
            new(){ Name = "Storage Loaded",     StartByte = 0x08, Type = DataType.bit_,      Bits = 1,   StartBit = 2,   Description = "" },
            new(){ Name = "Temporary Loaded",   StartByte = 0x08, Type = DataType.bit_,      Bits = 1,   StartBit = 3,   Description = "" },
            new(){ Name = "Locker Loaded",      StartByte = 0x08, Type = DataType.bit_,      Bits = 1,   StartBit = 4,   Description = "" },
            new(){ Name = "Satchel Loaded",     StartByte = 0x08, Type = DataType.bit_,      Bits = 1,   StartBit = 5,   Description = "" },
            new(){ Name = "Sack Loaded",        StartByte = 0x08, Type = DataType.bit_,      Bits = 1,   StartBit = 6,   Description = "" },
            new(){ Name = "Case Loaded",        StartByte = 0x08, Type = DataType.bit_,      Bits = 1,   StartBit = 7,   Description = "" },
            new(){ Name = "Wardrobe Loaded",    StartByte = 0x08, Type = DataType.bit_,      Bits = 1,   StartBit = 8,   Description = "" },
            new(){ Name = "Safe 2 Loaded",      StartByte = 0x08, Type = DataType.bit_,      Bits = 1,   StartBit = 9,   Description = "" },
            new(){ Name = "Wardrobe 2 Loaded",  StartByte = 0x08, Type = DataType.bit_,      Bits = 1,   StartBit = 10,  Description = "" },
            new(){ Name = "Wardrobe 3 Loaded",  StartByte = 0x08, Type = DataType.bit_,      Bits = 1,   StartBit = 11,  Description = "" },
            new(){ Name = "Wardrobe 4 Loaded",  StartByte = 0x08, Type = DataType.bit_,      Bits = 1,   StartBit = 12,  Description = "" },
            new(){ Name = "Wardrobe 5 Loaded",  StartByte = 0x08, Type = DataType.bit_,      Bits = 1,   StartBit = 13,  Description = "" },
            new(){ Name = "Wardrobe 6 Loaded",  StartByte = 0x08, Type = DataType.bit_,      Bits = 1,   StartBit = 14,  Description = "" },
            new(){ Name = "Wardrobe 7 Loaded",  StartByte = 0x08, Type = DataType.bit_,      Bits = 1,   StartBit = 15,  Description = "" },
            new(){ Name = "Wardrobe 8 Loaded",  StartByte = 0x08, Type = DataType.bit_,      Bits = 1,   StartBit = 16,  Description = "" },
            new(){ Name = "Recycle Loaded",     StartByte = 0x08, Type = DataType.bit_,      Bits = 1,   StartBit = 17,  Description = "" },
        ];
    }
}