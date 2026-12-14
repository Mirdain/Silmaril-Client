namespace Silmaril_Client.Model.Silmaril.Packets.Data.Outgoing
{
    internal class Outgoing_0x03B
    {
        //Interact with Mannequins
        public static List<Field> Packet { get; } =
        [
            new(){ Name = "ID",                 StartByte = 0x00, Type = DataType.bit_,      Bits = 9,                   Description = "Interact with Mannequins"  },
            new(){ Name = "Size",               StartByte = 0x01, Type = DataType.bit_,      Bits = 7,   StartBit = 1,   Description = "Packet Size" },
            new(){ Name = "Sync",               StartByte = 0x02, Type = DataType.uint16_,                               Description = "Packet Sync" },
            new(){ Name = "Kind",               StartByte = 0x04, Type = DataType.uint32_,                               Description = "The inventory container" },
            new(){ Name = "Category 1",         StartByte = 0x08, Type = DataType.uint32_,                               Description = "Category of interaction" },
            new(){ Name = "Item Index 1",       StartByte = 0x0C, Type = DataType.uint8_,                                Description = "Position in bag" },
            new(){ Name = "Bag",                StartByte = 0x0D, Type = DataType.uint8_,                                Description = "Bag where Item resides" },
            new(){ Name = "Category 2",         StartByte = 0x10, Type = DataType.uint32_,                               Description = "Category of interaction" },
            new(){ Name = "Item Index 2",       StartByte = 0x14, Type = DataType.uint8_,                                Description = "Position in bag" },
            new(){ Name = "Category 3",         StartByte = 0x17, Type = DataType.uint32_,                               Description = "Category of interaction" },
            new(){ Name = "Item Index 3",       StartByte = 0x1B, Type = DataType.uint8_,                                Description = "Position in bag" },
        ];
    }
}