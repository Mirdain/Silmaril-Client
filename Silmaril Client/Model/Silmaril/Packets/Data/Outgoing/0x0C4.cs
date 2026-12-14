namespace Silmaril_Client.Model.Silmaril.Packets.Data.Outgoing
{
    internal class Outgoing_0x0C4
    {
        //Create/Equip Linkshell
        public static List<Field> Packet { get; } =
        [
            new(){ Name = "ID",                 StartByte = 0x00, Type = DataType.bit_,      Bits = 9,                   Description = "Create/Equip Linkshell"  },
            new(){ Name = "Size",               StartByte = 0x01, Type = DataType.bit_,      Bits = 7,   StartBit = 1,   Description = "Packet Size" },
            new(){ Name = "Sync",               StartByte = 0x02, Type = DataType.uint16_,                               Description = "Packet Sync" },
            new(){ Name = "Red",                StartByte = 0x04, Type = DataType.bit_,      Bits = 4,   StartBit = 0,   Description = "" },
            new(){ Name = "Green",              StartByte = 0x04, Type = DataType.bit_,      Bits = 4,   StartBit = 4,   Description = "" },
            new(){ Name = "Blue",               StartByte = 0x04, Type = DataType.bit_,      Bits = 4,   StartBit = 8,   Description = "" },
            new(){ Name = "Alpha",              StartByte = 0x04, Type = DataType.bit_,      Bits = 4,   StartBit = 12,  Description = "" },
            new(){ Name = "Bag Index",          StartByte = 0x06, Type = DataType.uint8_,                                Description = "Index where pearl is in bag" },
            new(){ Name = "Bag",                StartByte = 0x07, Type = DataType.uint8_,                                Description = "The bag the LS is in" },
            new(){ Name = "Active",             StartByte = 0x08, Type = DataType.uint8_,                                Description = "0 - Unequip, 1 - Equip or Create" },
            new(){ Name = "Linkshell Name",     StartByte = 0x0B, Type = DataType.array_15,                              Description = "" },
            new(){ Name = "Linkshell ID",       StartByte = 0x1B, Type = DataType.uint8_,                                Description = "" },
        ];
    }
}