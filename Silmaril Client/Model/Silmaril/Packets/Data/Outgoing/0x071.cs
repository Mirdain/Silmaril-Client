namespace Silmaril_Client.Model.Silmaril.Packets.Data.Outgoing
{
    internal class Outgoing_0x071
    {
        //Kick Member
        public static List<Field> Packet { get; } =
        [
            new(){ Name = "ID",                 StartByte = 0x00, Type = DataType.bit_,      Bits = 9,                   Description = "Kick Member" },
            new(){ Name = "Size",               StartByte = 0x01, Type = DataType.bit_,      Bits = 7,   StartBit = 1,   Description = "Packet Size" },
            new(){ Name = "Sync",               StartByte = 0x02, Type = DataType.uint16_,                               Description = "Packet Sync" },
            new(){ Name = "Player ID",          StartByte = 0x04, Type = DataType.uint32_,                               Description = "Server ID of the Player" },
            new(){ Name = "Player Index",       StartByte = 0x08, Type = DataType.uint16_,                               Description = "Zone Index of the Player" },
            new(){ Name = "Kind",               StartByte = 0x0A, Type = DataType.uint8_,                                Description = "The kind of kick." },
            new(){ Name = "Name",               StartByte = 0x0C, Type = DataType.array_16,                              Description = "Name of player" },
        ];
    }
}