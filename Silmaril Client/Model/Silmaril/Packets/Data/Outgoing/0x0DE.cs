namespace Silmaril_Client.Model.Silmaril.Packets.Data.Outgoing
{
    internal class Outgoing_0x0DE
    {
        //Set Bazaar Message
        public static List<Field> Packet { get; } =
        [
            new(){ Name = "ID",                 StartByte = 0x00, Type = DataType.bit_,      Bits = 9,                   Description = "Set Bazaar Message" },
            new(){ Name = "Size",               StartByte = 0x01, Type = DataType.bit_,      Bits = 7,   StartBit = 1,   Description = "Packet Size" },
            new(){ Name = "Sync",               StartByte = 0x02, Type = DataType.uint16_,                               Description = "Packet Sync" },

            new(){ Name = "Bazaar Message 1",   StartByte = 0x04, Type = DataType.array_40,                              Description = "The search message." },
            new(){ Name = "Bazaar Message 2",   StartByte = 0x2C, Type = DataType.array_40,                              Description = "The search message." },
            new(){ Name = "Bazaar Message 3",   StartByte = 0x54, Type = DataType.array_40,                              Description = "The search message." },
        ];
    }
}