namespace Silmaril_Client.Model.Silmaril.Packets.Data.Outgoing
{
    internal class Outgoing_0x0D3
    {
        //Help Desk system
        public static List<Field> Packet { get; } =
        [
            new(){ Name = "ID",                 StartByte = 0x00, Type = DataType.bit_,      Bits = 9,                   Description = "Help Desk system" },
            new(){ Name = "Size",               StartByte = 0x01, Type = DataType.bit_,      Bits = 7,   StartBit = 1,   Description = "Packet Size" },
            new(){ Name = "Sync",               StartByte = 0x02, Type = DataType.uint16_,                               Description = "Packet Sync" },
            new(){ Name = "Type",               StartByte = 0x04, Type = DataType.bit_,      Bits = 4,   StartBit = 0,   Description = "1 - Add History, 2 - GM Call, 3 - GM Notice" },
            new(){ Name = "Version",            StartByte = 0x04, Type = DataType.bit_,      Bits = 4,   StartBit = 4,   Description = "" },
            new(){ Name = "Packet Count",       StartByte = 0x04, Type = DataType.bit_,      Bits = 8,   StartBit = 8,   Description = "GM call count" },
            new(){ Name = "Sequence Count",     StartByte = 0x06, Type = DataType.bit_,      Bits = 7,   StartBit = 0,   Description = "GM sequence counter" },
            new(){ Name = "End of Sequence",    StartByte = 0x06, Type = DataType.bit_,      Bits = 1,   StartBit = 7,   Description = "Set for final packet" },
            new(){ Name = "Packet Block Count", StartByte = 0x06, Type = DataType.bit_,      Bits = 8,   StartBit = 8,   Description = "Number of sub blocks" },
            new(){ Name = "Data Array",         StartByte = 0x08, Type = DataType.uint8_,                                Description = "Start of the data based off type (not completed)" },
        ];
    }
}