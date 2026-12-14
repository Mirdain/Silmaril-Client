namespace Silmaril_Client.Model.Silmaril.Packets.Data.Incoming
{
    internal class Incoming_0x037
    {
        //Player update
        public static List<Field> Packet { get; } =
        [
            new(){ Name = "ID",                 StartByte = 0x00, Type = DataType.bit_,      Bits = 9,                      Description = "Player Updates"  },
            new(){ Name = "Size",               StartByte = 0x01, Type = DataType.bit_,      Bits = 7,   StartBit = 1,      Description = "Packet Size" },
            new(){ Name = "Sync",               StartByte = 0x02, Type = DataType.uint16_,                                  Description = "Packet Sync" },
            new(){ Name = "Buff Status",        StartByte = 0x04, Type = DataType.uint8_,                                   Description = "Buff" },
            new(){ Name = "Player ID",          StartByte = 0x24, Type = DataType.uint32_,                                  Description = "Player" },

            new(){ Name = "Hide Flag",          StartByte = 0x28, Type = DataType.bit_,      Bits = 1,                      Description = "Cause the local player to be hidden" },
            new(){ Name = "Sleep Flag",         StartByte = 0x28, Type = DataType.bit_,      Bits = 1,   StartBit = 1,      Description = "Cause the local player to be hidden" },
            new(){ Name = "Ground Flag",        StartByte = 0x28, Type = DataType.bit_,      Bits = 1,   StartBit = 2,      Description = "Flag set if the Player should ignore world collision" },
            new(){ Name = "Render Flag",        StartByte = 0x28, Type = DataType.bit_,      Bits = 1,   StartBit = 3,      Description = "Ready for rendering and movement" },
            new(){ Name = "LFG Flag",           StartByte = 0x28, Type = DataType.bit_,      Bits = 1,   StartBit = 4,      Description = "Looking for party" },
            new(){ Name = "Anonymous Flag",     StartByte = 0x28, Type = DataType.bit_,      Bits = 1,   StartBit = 5,      Description = "Player is anonymous. (/anon)" },
            new(){ Name = "Call For Help Flag", StartByte = 0x28, Type = DataType.bit_,      Bits = 1,   StartBit = 6,      Description = "Called for help" },
            new(){ Name = "Away Flag",          StartByte = 0x28, Type = DataType.bit_,      Bits = 1,   StartBit = 7,      Description = "Player is away. (/away - POL status.)" },

            new(){ Name = "Gender Flag",        StartByte = 0x29, Type = DataType.bit_,      Bits = 1,                      Description = "0 - Female, 1 - Male" },
            new(){ Name = "Unknown 0x29-1",     StartByte = 0x29, Type = DataType.bit_,      Bits = 1,   StartBit = 1,      Description = "" },
            new(){ Name = "Unknown 0x29-2",     StartByte = 0x29, Type = DataType.bit_,      Bits = 1,   StartBit = 2,      Description = "" },
            new(){ Name = "Model Size",         StartByte = 0x29, Type = DataType.bit_,      Bits = 2,   StartBit = 3,      Description = "0 - Small, 1 - Medium, 2 - Large" },
            new(){ Name = "Mount Style",        StartByte = 0x29, Type = DataType.bit_,      Bits = 3,   StartBit = 5,      Description = "1 - is Chocobo" },

            new(){ Name = "HP %",               StartByte = 0x2A, Type = DataType.uint8_,                                   Description = "Player HP %" },

            new(){ Name = "PlayOnline",         StartByte = 0x2B, Type = DataType.bit_,      Bits = 1,                      Description = "Entity is logged out to PlayOnline" },
            new(){ Name = "Link Shell Flag",    StartByte = 0x2B, Type = DataType.bit_,      Bits = 1,   StartBit = 1,      Description = "Wearing a linkshell item" },
            new(){ Name = "Disconnect",         StartByte = 0x2B, Type = DataType.bit_,      Bits = 1,   StartBit = 2,      Description = "Player is disconnecting / timing out" },
            new(){ Name = "Target Off Flag",    StartByte = 0x2B, Type = DataType.bit_,      Bits = 1,   StartBit = 3,      Description = "Player should not be targetable" },
            new(){ Name = "Unknown 0x2B-4",     StartByte = 0x2B, Type = DataType.bit_,      Bits = 1,   StartBit = 4,      Description = "" },
            new(){ Name = "Icon Level",         StartByte = 0x2B, Type = DataType.bit_,      Bits = 3,   StartBit = 5,      Description = "Changes player Icon" },

            new(){ Name = "Movement Speed",     StartByte = 0x2C, Type = DataType.bit_,      Bits = 12,                     Description = "Movement Speed / 2" },
            new(){ Name = "Hack Move",          StartByte = 0x2C, Type = DataType.bit_,      Bits = 1,   StartBit = 12,     Description = "Ignore world collision" },
            new(){ Name = "Freeze Move",        StartByte = 0x2C, Type = DataType.bit_,      Bits = 1,   StartBit = 13,     Description = "Locked in place" },
            new(){ Name = "Unknown 0x2C-14",    StartByte = 0x2C, Type = DataType.bit_,      Bits = 1,   StartBit = 14,     Description = "" },
            new(){ Name = "Invisible",          StartByte = 0x2C, Type = DataType.bit_,      Bits = 1,   StartBit = 15,     Description = "Player is invisible" },

            new(){ Name = "Gate Breach",        StartByte = 0x2E, Type = DataType.bit_,      Bits = 1,                      Description = "Gate Breach status during Ballista" },
            new(){ Name = "Speed Base",         StartByte = 0x2E, Type = DataType.bit_,      Bits = 8,   StartBit = 1,      Description = "Animation speed" },
            new(){ Name = "Unknown 0x2E-9",     StartByte = 0x2E, Type = DataType.bit_,      Bits = 4,   StartBit = 9,      Description = "" },
            new(){ Name = "Bazzar",             StartByte = 0x2E, Type = DataType.bit_,      Bits = 1,   StartBit = 13,     Description = "Player has bazzar active" },
            new(){ Name = "Charmed",            StartByte = 0x2E, Type = DataType.bit_,      Bits = 1,   StartBit = 14,     Description = "Player is charmed" },
            new(){ Name = "GM Icon",            StartByte = 0x2E, Type = DataType.bit_,      Bits = 1,   StartBit = 15,     Description = "Player is GM but is hiding their icon" },

            new(){ Name = "Status",             StartByte = 0x30, Type = DataType.uint8_,                                   Description = "Player status" },
            new(){ Name = "LS Color Red",       StartByte = 0x31, Type = DataType.uint8_,                                   Description = "Linkshell RGB (Red)" },
            new(){ Name = "LS Color Green",     StartByte = 0x32, Type = DataType.uint8_,                                   Description = "Linkshell RGB (Green)" },
            new(){ Name = "LS Color Blue",      StartByte = 0x33, Type = DataType.uint8_,                                   Description = "Linkshell RGB (Blue)" },

            new(){ Name = "Named Flag",         StartByte = 0x34, Type = DataType.bit_,      Bits = 1,                      Description = "Enemy NM (changes name in log)" },
            new(){ Name = "Single Flag",        StartByte = 0x34, Type = DataType.bit_,      Bits = 1,   StartBit = 1,      Description = "Plural flag" },
            new(){ Name = "Auto Party Flag",    StartByte = 0x34, Type = DataType.bit_,      Bits = 1,   StartBit = 2,      Description = "Auto Party (Red Icon)" },
            new(){ Name = "Pet Index",          StartByte = 0x34, Type = DataType.bit_,      Bits = 16,  StartBit = 3,      Description = "Pet Target Index" },
            new(){ Name = "Motion Stop",        StartByte = 0x34, Type = DataType.bit_,      Bits = 1,   StartBit = 19,     Description = "Petrified or Terrorized" },
            new(){ Name = "Render Priority",    StartByte = 0x34, Type = DataType.bit_,      Bits = 1,   StartBit = 20,     Description = "Override render limit" },
            new(){ Name = "Ballista Flag",      StartByte = 0x34, Type = DataType.bit_,      Bits = 8,   StartBit = 21,     Description = "Ballista flags" },
            new(){ Name = "Unknown 0x34-29",    StartByte = 0x34, Type = DataType.bit_,      Bits = 3,   StartBit = 29,      Description = "" },

            new(){ Name = "LFG Master Flag",    StartByte = 0x38, Type = DataType.bit_,      Bits = 1,                      Description = "Player is seeking a master party." },
            new(){ Name = "Trial Flag",         StartByte = 0x38, Type = DataType.bit_,      Bits = 1,   StartBit = 1,      Description = "Trial Account" },
            new(){ Name = "Unknown 0x38-2",     StartByte = 0x38, Type = DataType.bit_,      Bits = 1,   StartBit = 2,      Description = "" },
            new(){ Name = "New Character",      StartByte = 0x38, Type = DataType.bit_,      Bits = 1,   StartBit = 3,      Description = "Red question mark icon." },
            new(){ Name = "Mentor",             StartByte = 0x38, Type = DataType.bit_,      Bits = 1,   StartBit = 4,      Description = "Change icon to the mentor 'M' icon." },
            new(){ Name = "Unknown 0x38-5",     StartByte = 0x38, Type = DataType.bit_,      Bits = 3,   StartBit = 5,      Description = "" },

            new(){ Name = "Ballista Team",      StartByte = 0x39, Type = DataType.uint8_,                                   Description = "The entities current Ballista team ID." },
            new(){ Name = "Unknown 0x3A",       StartByte = 0x3A, Type = DataType.uint8_,                                   Description = "" },
            new(){ Name = "Unknown 0x3B",       StartByte = 0x3B, Type = DataType.uint8_,                                   Description = "" },
            new(){ Name = "Death Time",         StartByte = 0x3C, Type = DataType.uint32_,                                  Description = "" },
            new(){ Name = "Timestamp",          StartByte = 0x40, Type = DataType.uint32_,                                  Description = "" },
            new(){ Name = "Costume ID",         StartByte = 0x44, Type = DataType.uint16_,                                  Description = "" },
            new(){ Name = "Warp Target",        StartByte = 0x46, Type = DataType.uint16_,                                  Description = "" },
            new(){ Name = "Fellow Index",       StartByte = 0x48, Type = DataType.uint16_,                                  Description = "" },
            new(){ Name = "Fishing Timer",      StartByte = 0x4A, Type = DataType.uint8_,                                   Description = "" },
            new(){ Name = "Buff Mask",          StartByte = 0x4C, Type = DataType.uint64_,                                  Description = "" },
            new(){ Name = "Monstrosity Species",StartByte = 0x54, Type = DataType.uint16_,                                  Description = "" },
            new(){ Name = "Monstrosity Name 1", StartByte = 0x56, Type = DataType.uint8_,                                   Description = "" },
            new(){ Name = "Monstrosity Name 2", StartByte = 0x57, Type = DataType.uint8_,                                   Description = "" },

            new(){ Name = "Indi Element",       StartByte = 0x58, Type = DataType.bit_,      Bits = 4,                      Description = "" },
            new(){ Name = "Indi Size",          StartByte = 0x58, Type = DataType.bit_,      Bits = 2,   StartBit = 4,      Description = "The Player Indi size" },
            new(){ Name = "Indi Flag",          StartByte = 0x58, Type = DataType.bit_,      Bits = 1,   StartBit = 6,      Description = "Player has active indicolure spell" },
            new(){ Name = "Job Master Flag",    StartByte = 0x58, Type = DataType.bit_,      Bits = 1,   StartBit = 7,      Description = "Player mastered their current job" },

            new(){ Name = "Hit Box Size",       StartByte = 0x59, Type = DataType.uint8_,                                   Description = "Attack Distance" },
            new(){ Name = "Mount",              StartByte = 0x5B, Type = DataType.uint8_,                                   Description = "Mount ID" },

            new(){ Name = "Wardrobe 3",         StartByte = 0x5C, Type = DataType.bit_,      Bits = 1,                      Description = "Wardrobe Unlocked" },
            new(){ Name = "Wardrobe 4",         StartByte = 0x5C, Type = DataType.bit_,      Bits = 1,   StartBit = 1,      Description = "Wardrobe Unlocked" },
            new(){ Name = "Unknown 0x5C-2",     StartByte = 0x5C, Type = DataType.bit_,      Bits = 1,   StartBit = 2,      Description = "" },
            new(){ Name = "Wardrobe 5",         StartByte = 0x5C, Type = DataType.bit_,      Bits = 1,   StartBit = 3,      Description = "Wardrobe Unlocked" },
            new(){ Name = "Wardrobe 6",         StartByte = 0x5C, Type = DataType.bit_,      Bits = 1,   StartBit = 4,      Description = "Wardrobe Unlocked" },
            new(){ Name = "Wardrobe 7",         StartByte = 0x5C, Type = DataType.bit_,      Bits = 1,   StartBit = 5,      Description = "Wardrobe Unlocked" },
            new(){ Name = "Wardrobe 8",         StartByte = 0x5C, Type = DataType.bit_,      Bits = 1,   StartBit = 6,      Description = "Wardrobe Unlocked" },
            new(){ Name = "Unknown 0x5C-7",     StartByte = 0x5C, Type = DataType.bit_,      Bits = 1,   StartBit = 7,      Description = "" },
            new(){ Name = "Padding 0x5D",       StartByte = 0x5D, Type = DataType.uint8_,                                   Description = "" },
            new(){ Name = "Padding 0x5E",       StartByte = 0x5E, Type = DataType.uint8_,                                   Description = "" },
            new(){ Name = "Padding 0x5F",       StartByte = 0x5F, Type = DataType.uint8_,                                   Description = "" },
        ];
    }
}