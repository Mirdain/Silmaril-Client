namespace Silmaril_Client.Model.Silmaril.Packets.Data.Incoming
{
    internal class Incoming_0x067
    {
        //Entity Update
        public static List<Field> Packet { get; } =
        [
            new(){ Name = "ID",                 StartByte = 0x00, Type = DataType.bit_,      Bits = 9,                   Description = "Updates"  },
            new(){ Name = "Size",               StartByte = 0x01, Type = DataType.bit_,      Bits = 7,   StartBit = 1,   Description = "Packet Size" },
            new(){ Name = "Sync",               StartByte = 0x02, Type = DataType.uint16_,                               Description = "Packet Sync" },
            new(){ Name = "Message Type",       StartByte = 0x04, Type = DataType.bit_,      Bits = 6,                   Description = "2-Player, 3-NPC, 4-Pet" },
            new(){ Name = "Message Length",     StartByte = 0x04, Type = DataType.bit_,      Bits = 10,  StartBit = 6,   Description = "Size of message" },
        ];
        //Player Data
        public static List<Field> Type_2 { get; } =
        [
            new(){ Name = "Player Index",       StartByte = 0x06, Type = DataType.uint16_,                               Description = "Zone Index" },
            new(){ Name = "Player ID",          StartByte = 0x08, Type = DataType.uint32_,                               Description = "Unique Server ID" },
            new(){ Name = "Fellow Index",       StartByte = 0x0C, Type = DataType.uint16_,                               Description = "The players fellow NPC" },
            new(){ Name = "Name Flags",         StartByte = 0x10, Type = DataType.uint32_,                               Description = "The entity name flags data." },
            new(){ Name = "Name Icon",          StartByte = 0x14, Type = DataType.uint32_,                               Description = "The entity name icon data." },
            new(){ Name = "Custom Properties",  StartByte = 0x18, Type = DataType.uint32_,                               Description = "Model information (Chocobo?)." },
            new(){ Name = "Mog House ID",       StartByte = 0x20, Type = DataType.uint32_,                               Description = "Moghouse that is being visited" },
            new(){ Name = "Mog House Flag",     StartByte = 0x24, Type = DataType.uint8_,                                Description = "Moghouse is open/closed" },
            new(){ Name = "Main Job Level",     StartByte = 0x25, Type = DataType.uint8_,                                Description = "Players current Job level" },
            new(){ Name = "Mog Expansion",      StartByte = 0x27, Type = DataType.uint8_,                                Description = "Safe 2/2nd Floor/Mog Exit" },
        ];
        //Entity Data
        public static List<Field> Type_3 { get; } =
        [
            new(){ Name = "Entity Index",       StartByte = 0x06, Type = DataType.uint16_,                               Description = "Zone Index" },
            new(){ Name = "Entity ID",          StartByte = 0x08, Type = DataType.uint32_,                               Description = "Unique Server ID" },
            new(){ Name = "Pet/Trust Owner",    StartByte = 0x0C, Type = DataType.uint16_,                               Description = "The PC associated with the NPC" },
            new(){ Name = "Name Flags",         StartByte = 0x10, Type = DataType.uint32_,                               Description = "The entity name flags data." },
            new(){ Name = "Name",               StartByte = 0x14, Type = DataType.char24_,                               Description = "Name of the Entity." },
        ];
        //Pet Updates
        public static List<Field> Type_4 { get; } =
        [
            new(){ Name = "Player Index",       StartByte = 0x06, Type = DataType.uint16_,                               Description = "Zone Index" },
            new(){ Name = "Player ID",          StartByte = 0x08, Type = DataType.uint32_,                               Description = "Unique Server ID" },
            new(){ Name = "Pet Owner",          StartByte = 0x0C, Type = DataType.uint16_,                               Description = "The PC associated with the PET" },
            new(){ Name = "HP %",               StartByte = 0x0E, Type = DataType.uint8_,                                Description = "The Pet's HP Percent" },
            new(){ Name = "MP %",               StartByte = 0x0F, Type = DataType.uint8_,                                Description = "The Pet's MP Percent" },
            new(){ Name = "TP",                 StartByte = 0x10, Type = DataType.uint32_,                               Description = "The Pet's TP" },
            new(){ Name = "Pet Target",         StartByte = 0x14, Type = DataType.uint32_,                               Description = "The Pet's Target" },
            new(){ Name = "Pet's Name",         StartByte = 0x18, Type = DataType.uint32_,                               Description = "The Pet's Name" },
        ];
    }
}