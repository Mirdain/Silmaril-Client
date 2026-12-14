namespace Silmaril_Client.Model.Silmaril.Packets.Data.Outgoing
{
    internal class Outgoing_0x096
    {
        //Requesting to synthesize
        public static List<Field> Packet { get; } =
        [
            new(){ Name = "ID",                 StartByte = 0x00, Type = DataType.bit_,      Bits = 9,                   Description = "Requesting to synthesize" },
            new(){ Name = "Size",               StartByte = 0x01, Type = DataType.bit_,      Bits = 7,   StartBit = 1,   Description = "Packet Size" },
            new(){ Name = "Sync",               StartByte = 0x02, Type = DataType.uint16_,                               Description = "Packet Sync" },
            new(){ Name = "Hash Number",        StartByte = 0x04, Type = DataType.uint8_,                                Description = "Prevent and detect tampering" },
            new(){ Name = "Crystal",            StartByte = 0x06, Type = DataType.uint16_,                               Description = "" },
            new(){ Name = "Crystal Index",      StartByte = 0x08, Type = DataType.uint8_,                                Description = "Location in inventory" },
            new(){ Name = "Ingredient count",   StartByte = 0x09, Type = DataType.uint8_,                                Description = "" },
            new(){ Name = "Ingredient 1",       StartByte = 0x0A, Type = DataType.uint16_,                               Description = "" },
            new(){ Name = "Ingredient 2",       StartByte = 0x0C, Type = DataType.uint16_,                               Description = "" },
            new(){ Name = "Ingredient 3",       StartByte = 0x0E, Type = DataType.uint16_,                               Description = "" },
            new(){ Name = "Ingredient 4",       StartByte = 0x10, Type = DataType.uint16_,                               Description = "" },
            new(){ Name = "Ingredient 5",       StartByte = 0x12, Type = DataType.uint16_,                               Description = "" },
            new(){ Name = "Ingredient 6",       StartByte = 0x14, Type = DataType.uint16_,                               Description = "" },
            new(){ Name = "Ingredient 7",       StartByte = 0x16, Type = DataType.uint16_,                               Description = "" },
            new(){ Name = "Ingredient 8",       StartByte = 0x18, Type = DataType.uint16_,                               Description = "" },
            new(){ Name = "Inventory Index 1",  StartByte = 0x1A, Type = DataType.uint8_,                                Description = "" },
            new(){ Name = "Inventory Index 2",  StartByte = 0x1B, Type = DataType.uint8_,                                Description = "" },
            new(){ Name = "Inventory Index 3",  StartByte = 0x1C, Type = DataType.uint8_,                                Description = "" },
            new(){ Name = "Inventory Index 4",  StartByte = 0x1D, Type = DataType.uint8_,                                Description = "" },
            new(){ Name = "Inventory Index 5",  StartByte = 0x1E, Type = DataType.uint8_,                                Description = "" },
            new(){ Name = "Inventory Index 6",  StartByte = 0x1F, Type = DataType.uint8_,                                Description = "" },
            new(){ Name = "Inventory Index 5",  StartByte = 0x20, Type = DataType.uint8_,                                Description = "" },
            new(){ Name = "Inventory Index 6",  StartByte = 0x21, Type = DataType.uint8_,                                Description = "" },
        ];
    }
}