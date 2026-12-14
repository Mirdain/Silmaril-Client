namespace Silmaril_Client.Model.Silmaril.Packets.Data.Outgoing
{
    internal class Outgoing_0x050
    {
        //Equip
        public static List<Field> Packet { get; } =
        [
            new(){ Name = "ID",                 StartByte = 0x00, Type = DataType.bit_,      Bits = 9,                   Description = "Player Equip"  },
            new(){ Name = "Size",               StartByte = 0x01, Type = DataType.bit_,      Bits = 7,   StartBit = 1,   Description = "Packet Size" },
            new(){ Name = "Sync",               StartByte = 0x02, Type = DataType.uint16_,                               Description = "Packet Sync" },
            new(){ Name = "Bag Index",          StartByte = 0x04, Type = DataType.uint8_,                                Description = "Position within the players bag" },
            new(){ Name = "Equipment Slot",     StartByte = 0x05, Type = DataType.uint8_,                                Description = "Which equipment slot to equip" },
            new(){ Name = "Bag",                StartByte = 0x06, Type = DataType.uint8_,                                Description = "Container the item is in" },
        ];
    }
}