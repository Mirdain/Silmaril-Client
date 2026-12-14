namespace Silmaril_Client.Model.Silmaril.Packets.Data.Outgoing
{
    internal class Outgoing_0x00A
    {
        //Login Packet
        public static List<Field> Packet { get; } =
        [
            new(){ Name = "ID",                 StartByte = 0x00, Type = DataType.bit_,      Bits = 9,                   Description = "Login Packet"  },
            new(){ Name = "Size",               StartByte = 0x01, Type = DataType.bit_,      Bits = 7,   StartBit = 1,   Description = "Packet Size" },
            new(){ Name = "Sync",               StartByte = 0x02, Type = DataType.uint16_,                               Description = "Packet Sync" },
            new(){ Name = "Login Packet",       StartByte = 0x04, Type = DataType.uint8_,                                Description = "Checksum for tampering" },
            new(){ Name = "Player ID",          StartByte = 0x0C, Type = DataType.uint32_,                               Description = "Unique ID" },
        ];
    }
}