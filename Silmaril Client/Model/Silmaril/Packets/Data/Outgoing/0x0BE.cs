namespace Silmaril_Client.Model.Silmaril.Packets.Data.Outgoing
{
    internal class Outgoing_0x0BE
    {
        //Merit System
        public static List<Field> Packet { get; } =
        [
            new(){ Name = "ID",                 StartByte = 0x00, Type = DataType.bit_,      Bits = 9,                   Description = "Merit System" },
            new(){ Name = "Size",               StartByte = 0x01, Type = DataType.bit_,      Bits = 7,   StartBit = 1,   Description = "Packet Size" },
            new(){ Name = "Sync",               StartByte = 0x02, Type = DataType.uint16_,                               Description = "Packet Sync" },
            new(){ Name = "Mode",               StartByte = 0x04, Type = DataType.uint8_,                                Description = "Mode 2 - Change, Mode 3 - Edit" },
            new(){ Name = "Parameter 1",        StartByte = 0x05, Type = DataType.uint8_,                                Description = "Mode 2 - EXP/Limit, Mode 3 - Lower/Raise" },
            new(){ Name = "Parameter 2",        StartByte = 0x06, Type = DataType.uint16_,                               Description = "Mode 2 - EXP/Limit, Mode 3 - Lower/Raise" },
            new(){ Name = "Parameter 3",        StartByte = 0x08, Type = DataType.uint32_,                               Description = "" },
        ];
    }
}