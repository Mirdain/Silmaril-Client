namespace Silmaril_Client.Model.Silmaril.Packets.Data.Outgoing
{
    internal class Outgoing_0x063
    {
        //Digging Finished
        public static List<Field> Packet { get; } =
        [
            new(){ Name = "ID",                 StartByte = 0x00, Type = DataType.bit_,      Bits = 9,                   Description = "Digging Finished" },
            new(){ Name = "Size",               StartByte = 0x01, Type = DataType.bit_,      Bits = 7,   StartBit = 1,   Description = "Packet Size" },
            new(){ Name = "Sync",               StartByte = 0x02, Type = DataType.uint16_,                               Description = "Packet Sync" },
            new(){ Name = "Player ID",          StartByte = 0x04, Type = DataType.uint32_,                               Description = "Server ID of the Player" },
            new(){ Name = "Parameter",          StartByte = 0x08, Type = DataType.uint32_,                               Description = "The client always sets this value to 0x00." },
            new(){ Name = "Target Index",       StartByte = 0x0C, Type = DataType.uint16_,                               Description = "Player Zone index" },
            new(){ Name = "Mode",               StartByte = 0x0E, Type = DataType.uint8_,                                Description = "The client always sets this value to 0x11" },
        ];
    }
}