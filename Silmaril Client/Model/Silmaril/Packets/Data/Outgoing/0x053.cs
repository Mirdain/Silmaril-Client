namespace Silmaril_Client.Model.Silmaril.Packets.Data.Outgoing
{
    internal class Outgoing_0x053
    {
        //Lockstyle
        public static List<Field> Packet { get; } =
        [
            new(){ Name = "ID",                 StartByte = 0x00, Type = DataType.bit_,      Bits = 9,                   Description = "Lockstyle"  },
            new(){ Name = "Size",               StartByte = 0x01, Type = DataType.bit_,      Bits = 7,   StartBit = 1,   Description = "Packet Size" },
            new(){ Name = "Sync",               StartByte = 0x02, Type = DataType.uint16_,                               Description = "Packet Sync" },
            new(){ Name = "Slot Count",         StartByte = 0x04, Type = DataType.uint8_,                                Description = "Count of items to lock" },
            new(){ Name = "Mode",               StartByte = 0x06, Type = DataType.uint8_,                                Description = "Kind of lockstyle" },
        ];
    }
}