namespace Silmaril_Client.Model.Silmaril.Packets.Data.Outgoing
{
    internal class Outgoing_0x0C3
    {
        //Create Link Pearl
        public static List<Field> Packet { get; } =
        [
            new(){ Name = "ID",                 StartByte = 0x00, Type = DataType.bit_,      Bits = 9,                   Description = "Create Link Pearl"  },
            new(){ Name = "Size",               StartByte = 0x01, Type = DataType.bit_,      Bits = 7,   StartBit = 1,   Description = "Packet Size" },
            new(){ Name = "Sync",               StartByte = 0x02, Type = DataType.uint16_,                               Description = "Packet Sync" },
            new(){ Name = "State",              StartByte = 0x04, Type = DataType.uint8_,                                Description = "" },
            new(){ Name = "Linkshell ID",       StartByte = 0x05, Type = DataType.uint8_,                                Description = "" },
        ];
    }
}