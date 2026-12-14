namespace Silmaril_Client.Model.Silmaril.Packets.Data.Outgoing
{
    internal class Outgoing_0x102
    {
        public static List<Field> BlueMage { get; } =
        [
            new(){ Name = "Spell ID",           StartByte = 0x04, Type = DataType.uint8_,                                Description = "Spell ID -512 and 0 is unequip" },
            new(){ Name = "Job Index",          StartByte = 0x08, Type = DataType.uint8_,                                Description = "Slot in Inventory" },
            new(){ Name = "Support Job Flag",   StartByte = 0x09, Type = DataType.uint8_,                                Description = "0 - Main Job, 1 - Support Job" },
            new(){ Name = "Spell #1",           StartByte = 0x0B, Type = DataType.uint8_,                                Description = "" },
            new(){ Name = "Spell #2",           StartByte = 0x0C, Type = DataType.uint8_,                                Description = "" },
            new(){ Name = "Spell #3",           StartByte = 0x0D, Type = DataType.uint8_,                                Description = "" },
            new(){ Name = "Spell #4",           StartByte = 0x0E, Type = DataType.uint8_,                                Description = "" },
            new(){ Name = "Spell #5",           StartByte = 0x0F, Type = DataType.uint8_,                                Description = "" },
            new(){ Name = "Spell #6",           StartByte = 0x10, Type = DataType.uint8_,                                Description = "" },
            new(){ Name = "Spell #7",           StartByte = 0x11, Type = DataType.uint8_,                                Description = "" },
            new(){ Name = "Spell #8",           StartByte = 0x12, Type = DataType.uint8_,                                Description = "" },
            new(){ Name = "Spell #9",           StartByte = 0x13, Type = DataType.uint8_,                                Description = "" },
            new(){ Name = "Spell #10",          StartByte = 0x14, Type = DataType.uint8_,                                Description = "" },
            new(){ Name = "Spell #11",          StartByte = 0x15, Type = DataType.uint8_,                                Description = "" },
            new(){ Name = "Spell #12",          StartByte = 0x16, Type = DataType.uint8_,                                Description = "" },
            new(){ Name = "Spell #13",          StartByte = 0x17, Type = DataType.uint8_,                                Description = "" },
            new(){ Name = "Spell #14",          StartByte = 0x18, Type = DataType.uint8_,                                Description = "" },
            new(){ Name = "Spell #15",          StartByte = 0x19, Type = DataType.uint8_,                                Description = "" },
            new(){ Name = "Spell #16",          StartByte = 0x1A, Type = DataType.uint8_,                                Description = "" },
            new(){ Name = "Spell #17",          StartByte = 0x1B, Type = DataType.uint8_,                                Description = "" },
            new(){ Name = "Spell #18",          StartByte = 0x1C, Type = DataType.uint8_,                                Description = "" },
            new(){ Name = "Spell #19",          StartByte = 0x1D, Type = DataType.uint8_,                                Description = "" },
            new(){ Name = "Spell #20",          StartByte = 0x1E, Type = DataType.uint8_,                                Description = "" },
        ];

        public static List<Field> PuppetMaster { get; } =
        [
            new(){ Name = "Spell ID",           StartByte = 0x04, Type = DataType.uint8_,                                Description = "Spell ID -512 and 0 is unequip" },
            new(){ Name = "Job Index",          StartByte = 0x08, Type = DataType.uint8_,                                Description = "Slot in Inventory" },
            new(){ Name = "Support Job Flag",   StartByte = 0x09, Type = DataType.uint8_,                                Description = "0 - Main Job, 1 - Support Job" },
            new(){ Name = "Slot #1",            StartByte = 0x0B, Type = DataType.uint8_,                                Description = "Head" },
            new(){ Name = "Slot #2",            StartByte = 0x0C, Type = DataType.uint8_,                                Description = "Frame" },
            new(){ Name = "Slot #3",            StartByte = 0x0D, Type = DataType.uint8_,                                Description = "Attachment 1" },
            new(){ Name = "Slot #4",            StartByte = 0x0E, Type = DataType.uint8_,                                Description = "Attachment 2" },
            new(){ Name = "Slot #5",            StartByte = 0x0F, Type = DataType.uint8_,                                Description = "Attachment 3" },
            new(){ Name = "Slot #6",            StartByte = 0x10, Type = DataType.uint8_,                                Description = "Attachment 4" },
            new(){ Name = "Slot #7",            StartByte = 0x11, Type = DataType.uint8_,                                Description = "Attachment 5" },
            new(){ Name = "Slot #8",            StartByte = 0x12, Type = DataType.uint8_,                                Description = "Attachment 6" },
            new(){ Name = "Slot #9",            StartByte = 0x13, Type = DataType.uint8_,                                Description = "Attachment 7" },
            new(){ Name = "Slot #10",           StartByte = 0x14, Type = DataType.uint8_,                                Description = "Attachment 8" },
            new(){ Name = "Slot #11",           StartByte = 0x15, Type = DataType.uint8_,                                Description = "Attachment 9" },
            new(){ Name = "Slot #12",           StartByte = 0x16, Type = DataType.uint8_,                                Description = "Attachment 10" },
            new(){ Name = "Slot #13",           StartByte = 0x17, Type = DataType.uint8_,                                Description = "Attachment 11" },
            new(){ Name = "Slot #14",           StartByte = 0x18, Type = DataType.uint8_,                                Description = "Attachment 12" },
        ];

        //Extended job-specific system
        public static List<Field> Packet { get; } =
        [
            new(){ Name = "ID",                 StartByte = 0x00, Type = DataType.bit_,      Bits = 9,                   Description = "Extended job-specific system" },
            new(){ Name = "Size",               StartByte = 0x01, Type = DataType.bit_,      Bits = 7,   StartBit = 1,   Description = "Packet Size" },
            new(){ Name = "Sync",               StartByte = 0x02, Type = DataType.uint16_,                               Description = "Packet Sync" },
        ];
    }
}