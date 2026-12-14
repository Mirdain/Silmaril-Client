namespace Silmaril_Client.Model.Silmaril.Packets.Data.Outgoing
{
    internal class Outgoing_0x0B7
    {
        //Unity Actions
        public static List<Field> Packet { get; } =
        [
            new(){ Name = "ID",                 StartByte = 0x00, Type = DataType.bit_,      Bits = 9,                   Description = "Unity Actions" },
            new(){ Name = "Size",               StartByte = 0x01, Type = DataType.bit_,      Bits = 7,   StartBit = 1,   Description = "Packet Size" },
            new(){ Name = "Sync",               StartByte = 0x02, Type = DataType.uint16_,                               Description = "Packet Sync" },
            new(){ Name = "Kind",               StartByte = 0x04, Type = DataType.uint8_,                                Description = "Thumbs Up, Warning, Mute, Remove Mute" },
            new(){ Name = "To",                 StartByte = 0x06, Type = DataType.array_15,                              Description = "Target Player" },
            new(){ Name = "Message",            StartByte = 0x15, Type = DataType.array_150,                             Description = "Single Space" },
        ];
    }
}