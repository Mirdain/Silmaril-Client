namespace Silmaril_Client.Model.Silmaril.Packets.Data.Outgoing
{
    internal class Outgoing_0x0CB
    {
        //Mog House Functions
        public static List<Field> Packet { get; } =
        [
            new(){ Name = "ID",                 StartByte = 0x00, Type = DataType.bit_,      Bits = 9,                   Description = "Mog House Functions" },
            new(){ Name = "Size",               StartByte = 0x01, Type = DataType.bit_,      Bits = 7,   StartBit = 1,   Description = "Packet Size" },
            new(){ Name = "Sync",               StartByte = 0x02, Type = DataType.uint16_,                               Description = "Packet Sync" },
            new(){ Name = "Kind",               StartByte = 0x04, Type = DataType.uint8_,                                Description = "1 - Open, 2 - Close, 5 - Remodel" },
            new(){ Name = "Parameter 1",        StartByte = 0x07, Type = DataType.uint8_,                                Description = "" },
            new(){ Name = "Parameter 2",        StartByte = 0x08, Type = DataType.uint16_,                               Description = "" },
        ];
    }
}