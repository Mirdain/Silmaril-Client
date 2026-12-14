namespace Silmaril_Client.Model.Silmaril.Packets.Data.Outgoing
{
    internal class Outgoing_0x0FA
    {
        //Rearranging furniture
        public static List<Field> Packet { get; } =
        [
            new(){ Name = "ID",                 StartByte = 0x00, Type = DataType.bit_,      Bits = 9,                   Description = "Rearranging furniture" },
            new(){ Name = "Size",               StartByte = 0x01, Type = DataType.bit_,      Bits = 7,   StartBit = 1,   Description = "Packet Size" },
            new(){ Name = "Sync",               StartByte = 0x02, Type = DataType.uint16_,                               Description = "Packet Sync" },

            new(){ Name = "Item ID",            StartByte = 0x04, Type = DataType.uint16_,                               Description = "" },
            new(){ Name = "Item Index",         StartByte = 0x06, Type = DataType.uint8_,                                Description = "" },
            new(){ Name = "Category",           StartByte = 0x07, Type = DataType.uint8_,                                Description = "" },
            new(){ Name = "Floor",              StartByte = 0x08, Type = DataType.uint8_,                                Description = "" },
            new(){ Name = "X",                  StartByte = 0x09, Type = DataType.uint8_,                                Description = "" },
            new(){ Name = "Y",                  StartByte = 0x0A, Type = DataType.uint8_,                                Description = "" },
            new(){ Name = "Z",                  StartByte = 0x0B, Type = DataType.uint8_,                                Description = "" },
            new(){ Name = "V",                  StartByte = 0x0C, Type = DataType.uint8_,                                Description = "" },
        ];
    }
}