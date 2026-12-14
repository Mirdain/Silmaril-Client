namespace Silmaril_Client.Model.Silmaril.Packets.Data.Incoming
{
    internal class Incoming_0x057
    {
        //Item Assign
        public static List<Field> Packet { get; } =
        [
            new(){ Name = "ID",                 StartByte = 0x00, Type = DataType.bit_,      Bits = 9,                   Description = "Item Assignment"  },
            new(){ Name = "Size",               StartByte = 0x01, Type = DataType.bit_,      Bits = 7,   StartBit = 1,   Description = "Packet Size" },
            new(){ Name = "Sync",               StartByte = 0x02, Type = DataType.uint16_,                               Description = "Packet Sync" },
            new(){ Name = "Vanadiel Start Time",StartByte = 0x04, Type = DataType.uint32_,                               Description = "" },
            new(){ Name = "Weather",            StartByte = 0x08, Type = DataType.uint16_,                               Description = "" },
            new(){ Name = "Time",               StartByte = 0x0A, Type = DataType.uint16_,                               Description = "" },
        ];
    }
}