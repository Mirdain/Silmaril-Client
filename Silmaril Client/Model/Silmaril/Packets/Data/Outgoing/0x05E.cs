namespace Silmaril_Client.Model.Silmaril.Packets.Data.Outgoing
{
    internal class Outgoing_0x05E
    {
        //Zone Line
        public static List<Field> Packet { get; } =
        [
            new(){ Name = "ID",                 StartByte = 0x00, Type = DataType.bit_,      Bits = 9,                   Description = "Player Zone Request"  },
            new(){ Name = "Size",               StartByte = 0x01, Type = DataType.bit_,      Bits = 7,   StartBit = 1,   Description = "Packet Size" },
            new(){ Name = "Sync",               StartByte = 0x02, Type = DataType.uint16_,                               Description = "Packet Sync" },
            new(){ Name = "Zone Line",          StartByte = 0x04, Type = DataType.uint32_,                               Description = "The Zone line crossed" },
            new(){ Name = "Room Exit Zone",     StartByte = 0x16, Type = DataType.uint8_,                                Description = "The mog house exit Zone" },
            new(){ Name = "Room Exit Type",     StartByte = 0x17, Type = DataType.uint8_,                                Description = "The mog house exit Type" },
        ];
    }
}