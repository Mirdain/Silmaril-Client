namespace Silmaril_Client.Model.Silmaril.Packets.Data.Outgoing
{
    internal class Outgoing_0x058
    {
        //Crafting NPC Recipes
        public static List<Field> Packet { get; } =
        [
            new(){ Name = "ID",                 StartByte = 0x00, Type = DataType.bit_,      Bits = 9,                   Description = "Crafting NPC Recipes"  },
            new(){ Name = "Size",               StartByte = 0x01, Type = DataType.bit_,      Bits = 7,   StartBit = 1,   Description = "Packet Size" },
            new(){ Name = "Sync",               StartByte = 0x02, Type = DataType.uint16_,                               Description = "Packet Sync" },
            new(){ Name = "Skill",              StartByte = 0x04, Type = DataType.uint16_,                               Description = "Skill" },
            new(){ Name = "Level",              StartByte = 0x06, Type = DataType.uint16_,                               Description = "Level" },
            new(){ Name = "Param",              StartByte = 0x08, Type = DataType.uint16_,                               Description = "Param" },
            new(){ Name = "Mode",               StartByte = 0x10, Type = DataType.uint16_,                               Description = "Mode" },
            new(){ Name = "Param1",             StartByte = 0x12, Type = DataType.uint16_,                               Description = "Param1" },
            new(){ Name = "Param2",             StartByte = 0x14, Type = DataType.uint16_,                               Description = "Param2" },
            new(){ Name = "Param3",             StartByte = 0x16, Type = DataType.uint16_,                               Description = "Param3" },
            new(){ Name = "Param4",             StartByte = 0x18, Type = DataType.uint16_,                               Description = "Param4" },
        ];
    }
}