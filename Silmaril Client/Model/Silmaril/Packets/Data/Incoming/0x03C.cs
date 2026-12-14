namespace Silmaril_Client.Model.Silmaril.Packets.Data.Incoming
{
    internal class Incoming_0x03C
    {
        //Open Shop
        public static List<Field> Packet { get; } =
        [
            new(){ Name = "ID",                 StartByte = 0x00, Type = DataType.bit_,      Bits = 9,                   Description = "Open Shop" },
            new(){ Name = "Size",               StartByte = 0x01, Type = DataType.bit_,      Bits = 7,   StartBit = 1,   Description = "Packet Size" },
            new(){ Name = "Sync",               StartByte = 0x02, Type = DataType.uint16_,                               Description = "Packet Sync" },
            new(){ Name = "Starting Index",     StartByte = 0x04, Type = DataType.uint16_,                               Description = "" },
            new(){ Name = "Flags",              StartByte = 0x06, Type = DataType.uint8_,                                Description = "" },
        ];
    }
}