namespace Silmaril_Client.Model.Silmaril.Packets.Data.Outgoing
{
    internal class Outgoing_0x033
    {
        //Trade Confirm
        public static List<Field> Packet { get; } =
        [
            new(){ Name = "ID",                 StartByte = 0x00, Type = DataType.bit_,      Bits = 9,                   Description = "Trade Confirm"  },
            new(){ Name = "Size",               StartByte = 0x01, Type = DataType.bit_,      Bits = 7,   StartBit = 1,   Description = "Packet Size" },
            new(){ Name = "Sync",               StartByte = 0x02, Type = DataType.uint16_,                               Description = "Packet Sync" },
            new(){ Name = "Type",               StartByte = 0x04, Type = DataType.uint32_,                               Description = "0-Accept, 1-Cancel, 2-Confirm" },
            new(){ Name = "Trade Counter",      StartByte = 0x08, Type = DataType.uint16_,                               Description = "From incoming packet 0x023" },
        ];
    }
}