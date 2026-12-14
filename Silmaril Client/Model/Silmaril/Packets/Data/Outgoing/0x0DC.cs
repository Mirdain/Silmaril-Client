namespace Silmaril_Client.Model.Silmaril.Packets.Data.Outgoing
{
    internal class Outgoing_0x0DC
    {
        //Update Configuration Settings
        public static List<Field> Packet { get; } =
        [
            new(){ Name = "ID",                 StartByte = 0x00, Type = DataType.bit_,      Bits = 9,                   Description = "Update Configuration Settings"  },
            new(){ Name = "Size",               StartByte = 0x01, Type = DataType.bit_,      Bits = 7,   StartBit = 1,   Description = "Packet Size" },
            new(){ Name = "Sync",               StartByte = 0x02, Type = DataType.uint16_,                               Description = "Packet Sync" },

            new(){ Name = "Invite Flag",        StartByte = 0x04, Type = DataType.bit_,      Bits = 1,   StartBit = 0,   Description = "" },
            new(){ Name = "Away Flag",          StartByte = 0x04, Type = DataType.bit_,      Bits = 1,   StartBit = 1,   Description = "" },
            new(){ Name = "Anon Flag",          StartByte = 0x04, Type = DataType.bit_,      Bits = 1,   StartBit = 2,   Description = "" },
            new(){ Name = "Language",           StartByte = 0x04, Type = DataType.bit_,      Bits = 2,   StartBit = 3,   Description = "" },

            new(){ Name = "Auto Target",        StartByte = 0x05, Type = DataType.bit_,      Bits = 1,   StartBit = 6,   Description = "" },
            new(){ Name = "Auto Party",         StartByte = 0x05, Type = DataType.bit_,      Bits = 1,   StartBit = 7,   Description = "" },

            new(){ Name = "Mentor Flag",        StartByte = 0x07, Type = DataType.bit_,      Bits = 1,   StartBit = 1,   Description = "" },
            new(){ Name = "New Adventurer",     StartByte = 0x07, Type = DataType.bit_,      Bits = 1,   StartBit = 2,   Description = "" },
            new(){ Name = "Head Gear Display",  StartByte = 0x07, Type = DataType.bit_,      Bits = 1,   StartBit = 3,   Description = "" },
            new(){ Name = "Recruit Flag",       StartByte = 0x07, Type = DataType.bit_,      Bits = 1,   StartBit = 5,   Description = "" },

            new(){ Name = "Set Flag",           StartByte = 0x0F, Type = DataType.uint8_,                                Description = "" },
        ];
    }
}