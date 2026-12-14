namespace Silmaril_Client.Model.Silmaril.Packets.Data.Outgoing
{
    internal class Outgoing_0x017
    {
        //Entity State Error
        public static List<Field> Packet { get; } =
        [
            new(){ Name = "ID",                 StartByte = 0x00, Type = DataType.bit_,      Bits = 9,                   Description = "Entity State Error"  },
            new(){ Name = "Size",               StartByte = 0x01, Type = DataType.bit_,      Bits = 7,   StartBit = 1,   Description = "Packet Size" },
            new(){ Name = "Sync",               StartByte = 0x02, Type = DataType.uint16_,                               Description = "Packet Sync" },
            new(){ Name = "Entity Index",       StartByte = 0x04, Type = DataType.uint16_,                               Description = "Entity Zone Index" },
            new(){ Name = "Entity ID (Packet)", StartByte = 0x08, Type = DataType.uint32_,                               Description = "Entity ID from 0x00D or 0x00E" },
            new(){ Name = "Entity ID (Client)", StartByte = 0x0C, Type = DataType.uint32_,                               Description = "Entity ID local client" },
        ];
    }
}
