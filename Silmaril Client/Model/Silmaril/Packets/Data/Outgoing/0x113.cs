namespace Silmaril_Client.Model.Silmaril.Packets.Data.Outgoing
{
    internal class Outgoing_0x113
    {
        //Sit in Chair
        public static List<Field> Packet { get; } =
        [
            new(){ Name = "ID",                 StartByte = 0x00, Type = DataType.bit_,      Bits = 9,                   Description = "Sit in Chair" },
            new(){ Name = "Size",               StartByte = 0x01, Type = DataType.bit_,      Bits = 7,   StartBit = 1,   Description = "Packet Size" },
            new(){ Name = "Sync",               StartByte = 0x02, Type = DataType.uint16_,                               Description = "Packet Sync" },

            new(){ Name = "Mode",               StartByte = 0x04, Type = DataType.uint32_,                               Description = "0 - Toggle, 1 - On, 2 - Off" },
            new(){ Name = "Chair ID",           StartByte = 0x08, Type = DataType.uint32_,                               Description = "" },
        ];
    }
}