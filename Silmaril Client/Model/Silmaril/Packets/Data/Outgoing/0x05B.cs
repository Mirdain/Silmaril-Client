namespace Silmaril_Client.Model.Silmaril.Packets.Data.Outgoing
{
    internal class Outgoing_0x05B
    {
        //Event Update or End
        public static List<Field> Packet { get; } =
        [
            new(){ Index = 0, Name = "ID",                 StartByte = 0x00, Type = DataType.bit_,      Bits = 9,                   Description = "Event Update or End" },
            new(){ Index = 1, Name = "Size",               StartByte = 0x01, Type = DataType.bit_,      Bits = 7,   StartBit = 1,   Description = "Packet Size" },
            new(){ Index = 2, Name = "Sync",               StartByte = 0x02, Type = DataType.uint16_,                               Description = "Packet Sync" },
            new(){ Index = 3, Name = "NPC ID",             StartByte = 0x04, Type = DataType.uint32_,                               Description = "ID of event (Normally Target)" },
            new(){ Index = 4, Name = "End Parameter",      StartByte = 0x08, Type = DataType.uint32_,                               Description = "0x40000000 if Cancel" },
            new(){ Index = 5, Name = "NPC Index",          StartByte = 0x0C, Type = DataType.uint16_,                               Description = "Index of event (Normally Target)" },
            new(){ Index = 6, Name = "Mode",               StartByte = 0x0E, Type = DataType.uint16_,                               Description = "0 - End Event, 1 - Update Event" },
            new(){ Index = 7, Name = "Zone ID",            StartByte = 0x10, Type = DataType.uint16_,                               Description = "Normally the Zone ID" },
            new(){ Index = 8, Name = "Menu ID",            StartByte = 0x12, Type = DataType.uint16_,                               Description = "" },
        ];
    }
}