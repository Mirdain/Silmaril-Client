namespace Silmaril_Client.Model.Silmaril.Packets.Data.Incoming
{
    internal class Incoming_0x026
    {
        //Item Update
        public static List<Field> Packet { get; } =
        [
            new(){ Name = "ID",                 StartByte = 0x00, Type = DataType.bit_,      Bits = 9,                   Description = "Item Update" },
            new(){ Name = "Size",               StartByte = 0x01, Type = DataType.bit_,      Bits = 7,   StartBit = 1,   Description = "Packet Size" },
            new(){ Name = "Sync",               StartByte = 0x02, Type = DataType.uint16_,                               Description = "Packet Sync" },
            new(){ Name = "In Use",             StartByte = 0x04, Type = DataType.uint8_,                                Description = "" },
            new(){ Name = "Bag",                StartByte = 0x05, Type = DataType.uint8_,                                Description = "" },
            new(){ Name = "Index",              StartByte = 0x06, Type = DataType.uint8_,                                Description = "" },
            new(){ Name = "Face",               StartByte = 0x09, Type = DataType.uint8_,                                Description = "" },
            new(){ Name = "Race",               StartByte = 0x0A, Type = DataType.uint8_,                                Description = "" },
            new(){ Name = "Head",               StartByte = 0x0C, Type = DataType.uint16_,                               Description = "" },
            new(){ Name = "Body",               StartByte = 0x0E, Type = DataType.uint16_,                               Description = "" },
            new(){ Name = "Hands",              StartByte = 0x10, Type = DataType.uint16_,                               Description = "" },
            new(){ Name = "Legs",               StartByte = 0x12, Type = DataType.uint16_,                               Description = "" },
            new(){ Name = "Feet",               StartByte = 0x14, Type = DataType.uint16_,                               Description = "" },
            new(){ Name = "Main",               StartByte = 0x16, Type = DataType.uint16_,                               Description = "" },
            new(){ Name = "Sub",                StartByte = 0x18, Type = DataType.uint16_,                               Description = "" },
            new(){ Name = "Ranged",             StartByte = 0x1A, Type = DataType.uint16_,                               Description = "" },
        ];
    }
}