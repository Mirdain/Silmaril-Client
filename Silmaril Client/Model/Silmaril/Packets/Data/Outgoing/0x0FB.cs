namespace Silmaril_Client.Model.Silmaril.Packets.Data.Outgoing
{
    internal class Outgoing_0x0FB
    {
        //Remove furniture
        public static List<Field> Packet { get; } =
        [
            new(){ Name = "ID",                 StartByte = 0x00, Type = DataType.bit_,      Bits = 9,                   Description = "Remove furniture" },
            new(){ Name = "Size",               StartByte = 0x01, Type = DataType.bit_,      Bits = 7,   StartBit = 1,   Description = "Packet Size" },
            new(){ Name = "Sync",               StartByte = 0x02, Type = DataType.uint16_,                               Description = "Packet Sync" },

            new(){ Name = "Item ID",            StartByte = 0x04, Type = DataType.uint16_,                               Description = "" },
            new(){ Name = "Item Index",         StartByte = 0x06, Type = DataType.uint8_,                                Description = "" },
            new(){ Name = "Category",           StartByte = 0x07, Type = DataType.uint8_,                                Description = "" },
        ];
    }
}