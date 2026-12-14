namespace Silmaril_Client.Model.Silmaril.Packets.Data.Outgoing
{
    internal class Outgoing_0x0F2
    {
        //Update Sub-Map Region
        public static List<Field> Packet { get; } =
        [
            new(){ Name = "ID",                 StartByte = 0x00, Type = DataType.bit_,      Bits = 9,                   Description = "Update Sub-Map Region" },
            new(){ Name = "Size",               StartByte = 0x01, Type = DataType.bit_,      Bits = 7,   StartBit = 1,   Description = "Packet Size" },
            new(){ Name = "Sync",               StartByte = 0x02, Type = DataType.uint16_,                               Description = "Packet Sync" },
            new(){ Name = "State",              StartByte = 0x04, Type = DataType.uint16_,                               Description = "1 - General, 2 - Event" },
            new(){ Name = "Sub Map Number",     StartByte = 0x06, Type = DataType.uint16_,                               Description = "" },
        ];
    }
}