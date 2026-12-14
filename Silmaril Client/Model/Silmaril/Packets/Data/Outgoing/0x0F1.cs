namespace Silmaril_Client.Model.Silmaril.Packets.Data.Outgoing;

internal class Outgoing_0x0F1
{
    //Cancel Buff
    public static List<Field> Packet { get; } =
    [
        new(){ Name = "ID",                 StartByte = 0x00, Type = DataType.bit_,      Bits = 9,                   Description = "Cancel Buff Message" },
        new(){ Name = "Size",               StartByte = 0x01, Type = DataType.bit_,      Bits = 7,   StartBit = 1,   Description = "Packet Size" },
        new(){ Name = "Sync",               StartByte = 0x02, Type = DataType.uint16_,                               Description = "Packet Sync" },
        new(){ Name = "Buff ID",            StartByte = 0x04, Type = DataType.uint16_,                               Description = "Buff ID" },
        new(){ Name = "Padding 06",         StartByte = 0x06, Type = DataType.uint16_,                               Description = "" },
    ];
}