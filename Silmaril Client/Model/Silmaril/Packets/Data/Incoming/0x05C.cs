namespace Silmaril_Client.Model.Silmaril.Packets.Data.Incoming
{
    internal class Incoming_0x05C
    {
        //Dialogue Information
        public static List<Field> Packet { get; } =
        [
            new(){ Name = "ID",                 StartByte = 0x00, Type = DataType.bit_,      Bits = 9,                   Description = "Dialogue Information"  },
            new(){ Name = "Size",               StartByte = 0x01, Type = DataType.bit_,      Bits = 7,   StartBit = 1,   Description = "Packet Size" },
            new(){ Name = "Sync",               StartByte = 0x02, Type = DataType.uint16_,                               Description = "Packet Sync" },
            new(){ Name = "Menu Data 1",        StartByte = 0x04, Type = DataType.uint32_,                               Description = "" },
            new(){ Name = "Menu Data 2",        StartByte = 0x08, Type = DataType.uint32_,                               Description = "" },
            new(){ Name = "Menu Data 3",        StartByte = 0x0C, Type = DataType.uint32_,                               Description = "" },
            new(){ Name = "Menu Data 4",        StartByte = 0x10, Type = DataType.uint32_,                               Description = "" },
            new(){ Name = "Menu Data 5",        StartByte = 0x14, Type = DataType.uint32_,                               Description = "" },
            new(){ Name = "Menu Data 6",        StartByte = 0x18, Type = DataType.uint32_,                               Description = "" },
            new(){ Name = "Menu Data 7",        StartByte = 0x1C, Type = DataType.uint32_,                               Description = "" },
            new(){ Name = "Menu Data 8",        StartByte = 0x20, Type = DataType.uint32_,                               Description = "" },
        ];
    }
}