namespace Silmaril_Client.Model.Silmaril.Packets.Data.Outgoing
{
    internal class Outgoing_0x03D
    {
        //Blacklist (Add/Delete)
        public static List<Field> Packet { get; } =
        [
            new(){ Name = "ID",                 StartByte = 0x00, Type = DataType.bit_,      Bits = 9,                   Description = "Blacklist (Add/Delete)"  },
            new(){ Name = "Size",               StartByte = 0x01, Type = DataType.bit_,      Bits = 7,   StartBit = 1,   Description = "Packet Size" },
            new(){ Name = "Sync",               StartByte = 0x02, Type = DataType.uint16_,                               Description = "Packet Sync" },
            new(){ Name = "Character ID",       StartByte = 0x04, Type = DataType.uint32_,                               Description = "Server ID of Character" },
            new(){ Name = "Character Name",     StartByte = 0x08, Type = DataType.char16_,                               Description = "Name of Character" },
            new(){ Name = "Mode",               StartByte = 0x18, Type = DataType.uint8_,                                Description = "0 - Add, 1- Remove" },
        ];
    }
}