namespace Silmaril_Client.Model.Silmaril.Packets.Data.Outgoing
{
    internal class Outgoing_0x0A0
    {
        //Proposal
        public static List<Field> Packet { get; } =
        [
            new(){ Name = "ID",                 StartByte = 0x00, Type = DataType.bit_,      Bits = 9,                   Description = "Proposal" },
            new(){ Name = "Size",               StartByte = 0x01, Type = DataType.bit_,      Bits = 7,   StartBit = 1,   Description = "Packet Size" },
            new(){ Name = "Sync",               StartByte = 0x02, Type = DataType.uint16_,                               Description = "Packet Sync" },
            new(){ Name = "Kind",               StartByte = 0x04, Type = DataType.uint8_,                                Description = "Party/LS1/LS2/Say/Shout" },
            new(){ Name = "Message",            StartByte = 0x05, Type = DataType.array_150,                             Description = "Poll Message" },
        ];
    }
}