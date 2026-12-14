namespace Silmaril_Client.Model.Silmaril.Packets.Data.Outgoing
{
    internal class Outgoing_0x0E4
    {
        //Alter LS Access Level
        public static List<Field> Packet { get; } =
        [
            new(){ Name = "ID",                 StartByte = 0x00, Type = DataType.bit_,      Bits = 9,                   Description = "Alter LS Access Level" },
            new(){ Name = "Size",               StartByte = 0x01, Type = DataType.bit_,      Bits = 7,   StartBit = 1,   Description = "Packet Size" },
            new(){ Name = "Sync",               StartByte = 0x02, Type = DataType.uint16_,                               Description = "Packet Sync" },

            new(){ Name = "Read Level",         StartByte = 0x04, Type = DataType.uint8_,    Bits = 2,   StartBit = 0,   Description = "" },
            new(){ Name = "Write Level",        StartByte = 0x04, Type = DataType.uint8_,    Bits = 2,   StartBit = 2,   Description = "" },
            new(){ Name = "Edit Level",         StartByte = 0x04, Type = DataType.uint8_,    Bits = 2,   StartBit = 4,   Description = "" },
            new(){ Name = "Linkshell ID",       StartByte = 0x05, Type = DataType.uint8_,    Bits = 2,   StartBit = 6,   Description = "" },
            new(){ Name = "Bag",                StartByte = 0x06, Type = DataType.uint8_,                                Description = "The container holding the linkshell item." },
            new(){ Name = "Item Index",         StartByte = 0x07, Type = DataType.uint8_,                                Description = "" },

            new(){ Name = "Sequence ID",        StartByte = 0x0A, Type = DataType.uint16_,                               Description = "The linkshell message sequence ID." },
            new(){ Name = "Unique Number",      StartByte = 0x0C, Type = DataType.uint32_,                               Description = "" },
            new(){ Name = "Message",            StartByte = 0x10, Type = DataType.array_128,                             Description = "" },
        ];
    }
}