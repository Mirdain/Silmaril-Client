namespace Silmaril_Client.Model.Silmaril.Packets.Data.Outgoing
{
    internal class Outgoing_0x077
    {
        //Change Permissions
        public static List<Field> Packet { get; } =
        [
            new(){ Name = "ID",                 StartByte = 0x00, Type = DataType.bit_,      Bits = 9,                   Description = "Change Permissions" },
            new(){ Name = "Size",               StartByte = 0x01, Type = DataType.bit_,      Bits = 7,   StartBit = 1,   Description = "Packet Size" },
            new(){ Name = "Sync",               StartByte = 0x02, Type = DataType.uint16_,                               Description = "Packet Sync" },
            new(){ Name = "Name",               StartByte = 0x04, Type = DataType.array_16,                              Description = "Name of Player" },
            new(){ Name = "Kind",               StartByte = 0x14, Type = DataType.uint8_,                                Description = "0 = party, 01 = linkshell, 02 = alliance" },
            new(){ Name = "Type",               StartByte = 0x15, Type = DataType.uint8_,                                Description = "Type" },
        ];
    }
}