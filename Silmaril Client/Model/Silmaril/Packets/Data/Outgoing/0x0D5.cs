namespace Silmaril_Client.Model.Silmaril.Packets.Data.Outgoing
{
    internal class Outgoing_0x0D5
    {
        //Help Desk system
        public static List<Field> Packet { get; } =
        [
            new(){ Name = "ID",                 StartByte = 0x00, Type = DataType.bit_,      Bits = 9,                   Description = "Help Desk system" },
            new(){ Name = "Size",               StartByte = 0x01, Type = DataType.bit_,      Bits = 7,   StartBit = 1,   Description = "Packet Size" },
            new(){ Name = "Sync",               StartByte = 0x02, Type = DataType.uint16_,                               Description = "Packet Sync" },
            new(){ Name = "Message ID",         StartByte = 0x04, Type = DataType.uint32_,                               Description = "" },
            new(){ Name = "Sequence ID",        StartByte = 0x08, Type = DataType.uint16_,                               Description = "" },
            new(){ Name = "Sequence Number",    StartByte = 0x10, Type = DataType.uint16_,                               Description = "" },
        ];
    }
}