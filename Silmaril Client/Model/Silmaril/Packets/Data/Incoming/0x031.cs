namespace Silmaril_Client.Model.Silmaril.Packets.Data.Incoming
{
    internal class Incoming_0x031
    {
        //Recipe Request
        public static List<Field> RecipeRequest { get; } =
        [
            new(){ Name = "Crafted Item",       StartByte = 0x04, Type = DataType.uint16_,                               Description = "" },
            new(){ Name = "Required Skill 1",   StartByte = 0x06, Type = DataType.uint16_,                               Description = "" },
            new(){ Name = "Required Skill 2",   StartByte = 0x08, Type = DataType.uint16_,                               Description = "" },
            new(){ Name = "Required Skill 3",   StartByte = 0x0A, Type = DataType.uint16_,                               Description = "" },
            new(){ Name = "Required Item",      StartByte = 0x0C, Type = DataType.uint16_,                               Description = "" },
            new(){ Name = "Required Key Item",  StartByte = 0x0E, Type = DataType.uint16_,                               Description = "" },
        ];
        //Synth List / Synth Recipe
        public static List<Field> Packet { get; } =
        [
            new(){ Name = "ID",                 StartByte = 0x00, Type = DataType.bit_,      Bits = 9,                   Description = "Synth List / Synth Recipe" },
            new(){ Name = "Size",               StartByte = 0x01, Type = DataType.bit_,      Bits = 7,   StartBit = 1,   Description = "Packet Size" },
            new(){ Name = "Sync",               StartByte = 0x02, Type = DataType.uint16_,                               Description = "Packet Sync" },
            new(){ Name = "Type",               StartByte = 0x2C, Type = DataType.uint16_,                               Description = "1/3 - Individual Recipes, 2 - List" },
        ];
    }
}