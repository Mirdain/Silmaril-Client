namespace Silmaril_Client.Model.Silmaril.Packets.Data.Incoming
{
    internal class Incoming_0x00D
    {
        //Character Updates
        public static List<Field> Packet { get; } =
        [
            new(){ Index = 000, Name = "ID",                 StartByte = 0x00, Type = DataType.bit_,      Bits = 9,                      Description = "Entity Updates" },
            new(){ Index = 001, Name = "Size",               StartByte = 0x01, Type = DataType.bit_,      Bits = 7,   StartBit = 1,      Description = "Packet Size" },
            new(){ Index = 002, Name = "Sync",               StartByte = 0x02, Type = DataType.uint16_,                                  Description = "Packet Sync" },

            new(){ Index = 003, Name = "Entity ID",          StartByte = 0x04, Type = DataType.uint32_,                                  Description = "Unique Server ID" },
            new(){ Index = 004, Name = "Entity Index",       StartByte = 0x08, Type = DataType.uint16_,                                  Description = "Zone Index" },

            //sendflags_t
            new(){ Index = 005, Name = "Position Flag",      StartByte = 0x0A, Type = DataType.bit_,      Bits = 1,                      Description = "dir,x,y,z,Flags0,Flags1,Speed,SpeedBase" },
            new(){ Index = 006, Name = "Claim Flag",         StartByte = 0x0A, Type = DataType.bit_,      Bits = 1,   StartBit = 1,      Description = "BtTargetID, Flags1" },
            new(){ Index = 007, Name = "General Flag",       StartByte = 0x0A, Type = DataType.bit_,      Bits = 1,   StartBit = 2,      Description = "Hpp,server_status,Flags1,Flags2,Flags3" },
            new(){ Index = 008, Name = "Name Flag",          StartByte = 0x0A, Type = DataType.bit_,      Bits = 1,   StartBit = 3,      Description = "Name Change - Data[]" },
            new(){ Index = 009, Name = "Model Flag",         StartByte = 0x0A, Type = DataType.bit_,      Bits = 1,   StartBit = 4,      Description = "Model Change - Data[]" },
            new(){ Index = 010, Name = "Despawn Flag",       StartByte = 0x0A, Type = DataType.bit_,      Bits = 1,   StartBit = 5,      Description = "Enity to despawn" },
            new(){ Index = 011, Name = "Name 2 Flag",        StartByte = 0x0A, Type = DataType.bit_,      Bits = 1,   StartBit = 6,      Description = "Name 2 Change - Data[]" },
            new(){ Index = 012, Name = "Unknown 0-7",        StartByte = 0x0A, Type = DataType.bit_,      Bits = 1,   StartBit = 7,      Description = "Unused" },

            new(){ Index = 013, Name = "Rotation",           StartByte = 0x0B,  Type = DataType.uint8_,                                  Description = "Direction 0-255, 0-(2PI-1/255)" },
            new(){ Index = 014, Name = "X",                  StartByte = 0x0C,  Type = DataType.float_,                                  Description = "" },
            new(){ Index = 015, Name = "Z",                  StartByte = 0x10,  Type = DataType.float_,                                  Description = "" },
            new(){ Index = 016, Name = "Y",                  StartByte = 0x14,  Type = DataType.float_,                                  Description = "" },

            //flags0_t
            new(){ Index = 017, Name = "Move Time",          StartByte = 0x18, Type = DataType.bit_,      Bits = 13,                     Description = "" },
            new(){ Index = 018, Name = "Run Mode",           StartByte = 0x18, Type = DataType.bit_,      Bits = 1,   StartBit = 13,     Description = "" },
            new(){ Index = 019, Name = "Unknown 1-6",        StartByte = 0x18, Type = DataType.bit_,      Bits = 1,   StartBit = 14,     Description = "" },
            new(){ Index = 020, Name = "Ground Flag",        StartByte = 0x18, Type = DataType.bit_,      Bits = 1,   StartBit = 15,     Description = "" },
            new(){ Index = 021, Name = "King Flag",          StartByte = 0x1A, Type = DataType.bit_,      Bits = 1,                      Description = "" },
            new(){ Index = 022, Name = "Face Target",        StartByte = 0x1A, Type = DataType.bit_,      Bits = 15,   StartBit = 1,     Description = "" },

            new(){ Index = 023, Name = "Speed",              StartByte = 0x1C, Type = DataType.uint8_,                                   Description = "" },
            new(){ Index = 024, Name = "Animation Speed",    StartByte = 0x1D, Type = DataType.uint8_,                                   Description = "" },
            new(){ Index = 025, Name = "HP %",               StartByte = 0x1E, Type = DataType.uint8_,                                   Description = "" },
            new(){ Index = 026, Name = "Status",             StartByte = 0x1F, Type = DataType.uint8_,                                   Description = "" },
        ];
        public static List<Field> Retail { get; } =
        [
            //flags1_t
            new(){ Index = 027, Name = "Monster Flag",       StartByte = 0x20, Type = DataType.bit_,      Bits = 1,                      Description = "" },
            new(){ Index = 028, Name = "Hide Flag",          StartByte = 0x20, Type = DataType.bit_,      Bits = 1,   StartBit = 1,      Description = "" },
            new(){ Index = 029, Name = "Sleep Flag",         StartByte = 0x20, Type = DataType.bit_,      Bits = 1,   StartBit = 2,      Description = "" },
            new(){ Index = 030, Name = "Unknown 0-3",        StartByte = 0x20, Type = DataType.bit_,      Bits = 1,   StartBit = 3,      Description = "" },
            new(){ Index = 031, Name = "Unknown 0-4",        StartByte = 0x20, Type = DataType.bit_,      Bits = 1,   StartBit = 4,      Description = "" },
            new(){ Index = 032, Name = "Chocobo Index",      StartByte = 0x20, Type = DataType.bit_,      Bits = 3,   StartBit = 5,      Description = "" },

            new(){ Index = 033, Name = "Position Init",      StartByte = 0x21, Type = DataType.bit_,      Bits = 1,                      Description = "" },
            new(){ Index = 034, Name = "Graph Size",         StartByte = 0x21, Type = DataType.bit_,      Bits = 2,   StartBit = 1,      Description = "" },
            new(){ Index = 035, Name = "Party Flag",         StartByte = 0x21, Type = DataType.bit_,      Bits = 1,   StartBit = 3,      Description = "" },
            new(){ Index = 036, Name = "Anonymous Flag",     StartByte = 0x21, Type = DataType.bit_,      Bits = 1,   StartBit = 4,      Description = "" },
            new(){ Index = 037, Name = "Call For Help Flag", StartByte = 0x21, Type = DataType.bit_,      Bits = 1,   StartBit = 5,      Description = "" },
            new(){ Index = 038, Name = "Away Flag",          StartByte = 0x21, Type = DataType.bit_,      Bits = 1,   StartBit = 6,      Description = "" },
            new(){ Index = 039, Name = "Gender",             StartByte = 0x21, Type = DataType.bit_,      Bits = 1,   StartBit = 7,      Description = "" },

            new(){ Index = 040, Name = "PlayOneline Flag",   StartByte = 0x22, Type = DataType.bit_,      Bits = 1,                      Description = "" },
            new(){ Index = 041, Name = "Linkshell Flag",     StartByte = 0x22, Type = DataType.bit_,      Bits = 1,   StartBit = 1,      Description = "" },
            new(){ Index = 042, Name = "Disconnect Flag",    StartByte = 0x22, Type = DataType.bit_,      Bits = 1,   StartBit = 2,      Description = "Disconnecting / Timing Out" },
            new(){ Index = 043, Name = "Target Off Flag",    StartByte = 0x22, Type = DataType.bit_,      Bits = 1,   StartBit = 3,      Description = "Player should not be targetable" },
            new(){ Index = 044, Name = "Talk Off Flag",      StartByte = 0x22, Type = DataType.bit_,      Bits = 1,   StartBit = 4,      Description = "Used for Events" },
            new(){ Index = 045, Name = "Unknown 2-5",        StartByte = 0x22, Type = DataType.bit_,      Bits = 1,   StartBit = 5,      Description = "" },
            new(){ Index = 046, Name = "Unknown 2-6",        StartByte = 0x22, Type = DataType.bit_,      Bits = 1,   StartBit = 6,      Description = "" },
            new(){ Index = 047, Name = "Unknown 2-7",        StartByte = 0x22, Type = DataType.bit_,      Bits = 1,   StartBit = 7,      Description = "" },

            new(){ Index = 048, Name = "GM Level",           StartByte = 0x23, Type = DataType.bit_,      Bits = 3,                      Description = "" },
            new(){ Index = 049, Name = "Hack Move",          StartByte = 0x23, Type = DataType.bit_,      Bits = 1,   StartBit = 3,      Description = "" },
            new(){ Index = 050, Name = "Unknown 3-4",        StartByte = 0x23, Type = DataType.bit_,      Bits = 1,   StartBit = 4,      Description = "" },
            new(){ Index = 051, Name = "Invisible Flag",     StartByte = 0x23, Type = DataType.bit_,      Bits = 1,   StartBit = 5,      Description = "" },
            new(){ Index = 052, Name = "Turn Flag",          StartByte = 0x23, Type = DataType.bit_,      Bits = 1,   StartBit = 6,      Description = "" },
            new(){ Index = 053, Name = "Bazaar Flag",        StartByte = 0x23, Type = DataType.bit_,      Bits = 1,   StartBit = 7,      Description = "" },

            //flags2_t
            new(){ Index = 054, Name = "Linkshell Red",      StartByte = 0x24, Type = DataType.uint8_,                                   Description = "" },
            new(){ Index = 055, Name = "Linkshell Green",    StartByte = 0x25, Type = DataType.uint8_,                                   Description = "" },
            new(){ Index = 056, Name = "Linkshell Blue",     StartByte = 0x26, Type = DataType.uint8_,                                   Description = "" },

            new(){ Index = 057, Name = "PvP Flag",           StartByte = 0x27, Type = DataType.bit_,      Bits = 1,                      Description = "" },
            new(){ Index = 058, Name = "Shadow Flag",        StartByte = 0x27, Type = DataType.bit_,      Bits = 1,   StartBit = 1,      Description = "" },
            new(){ Index = 059, Name = "Ship Start Flag",    StartByte = 0x27, Type = DataType.bit_,      Bits = 1,   StartBit = 2,      Description = "" },
            new(){ Index = 060, Name = "Charm Flag",         StartByte = 0x27, Type = DataType.bit_,      Bits = 1,   StartBit = 3,      Description = "" },
            new(){ Index = 061, Name = "GM Icon Flag",       StartByte = 0x27, Type = DataType.bit_,      Bits = 1,   StartBit = 4,      Description = "" },
            new(){ Index = 062, Name = "Named Flag",         StartByte = 0x27, Type = DataType.bit_,      Bits = 1,   StartBit = 5,      Description = "" },
            new(){ Index = 063, Name = "Single Flag",        StartByte = 0x27, Type = DataType.bit_,      Bits = 1,   StartBit = 6,      Description = "" },
            new(){ Index = 064, Name = "Auto Party Flag",    StartByte = 0x27, Type = DataType.bit_,      Bits = 1,   StartBit = 7,      Description = "" },

            //flags3_t
            new(){ Index = 065, Name = "Trust Flag",         StartByte = 0x28, Type = DataType.bit_,      Bits = 1,                      Description = "" },
            new(){ Index = 066, Name = "LFG Master Party",   StartByte = 0x28, Type = DataType.bit_,      Bits = 1,   StartBit = 1,      Description = "" },
            new(){ Index = 067, Name = "Pet Spawn",          StartByte = 0x28, Type = DataType.bit_,      Bits = 1,   StartBit = 2,      Description = "" },
            new(){ Index = 068, Name = "Unknown 0-3",        StartByte = 0x28, Type = DataType.bit_,      Bits = 1,   StartBit = 3,      Description = "" },
            new(){ Index = 069, Name = "Motion Stop Flag",   StartByte = 0x28, Type = DataType.bit_,      Bits = 1,   StartBit = 4,      Description = "" },
            new(){ Index = 070, Name = "Draw Priority",      StartByte = 0x28, Type = DataType.bit_,      Bits = 1,   StartBit = 5,      Description = "" },
            new(){ Index = 071, Name = "Has Pet Flag",       StartByte = 0x28, Type = DataType.bit_,      Bits = 1,   StartBit = 6,      Description = "" },
            new(){ Index = 072, Name = "Occlusion Off Flag", StartByte = 0x28, Type = DataType.bit_,      Bits = 1,   StartBit = 7,      Description = "" },

            new(){ Index = 073, Name = "Ballista Team",      StartByte = 0x29, Type = DataType.uint8_,                                   Description = "" },

            new(){ Index = 074, Name = "Sub Animation",      StartByte = 0x2A, Type = DataType.bit_,      Bits = 3,                      Description = "" },
            new(){ Index = 075, Name = "Unknown 2-3",        StartByte = 0x2A, Type = DataType.bit_,      Bits = 1,   StartBit = 3,      Description = "" },
            new(){ Index = 076, Name = "Unknown 2-4",        StartByte = 0x2A, Type = DataType.bit_,      Bits = 1,   StartBit = 4,      Description = "" },
            new(){ Index = 077, Name = "Silence Flag",       StartByte = 0x2A, Type = DataType.bit_,      Bits = 1,   StartBit = 5,      Description = "" },
            new(){ Index = 078, Name = "Unknown 2-6",        StartByte = 0x2A, Type = DataType.bit_,      Bits = 1,   StartBit = 6,      Description = "" },
            new(){ Index = 079, Name = "New Character Flag", StartByte = 0x2A, Type = DataType.bit_,      Bits = 1,   StartBit = 7,      Description = "" },

            new(){ Index = 080, Name = "Mentor Flag",        StartByte = 0x2B, Type = DataType.bit_,      Bits = 1,                      Description = "" },
            new(){ Index = 081, Name = "Unknown 3-1",        StartByte = 0x2B, Type = DataType.bit_,      Bits = 1,   StartBit = 1,      Description = "" },
            new(){ Index = 082, Name = "Unknown 3-2",        StartByte = 0x2B, Type = DataType.bit_,      Bits = 1,   StartBit = 2,      Description = "" },
            new(){ Index = 083, Name = "Unknown 3-3",        StartByte = 0x2B, Type = DataType.bit_,      Bits = 1,   StartBit = 3,      Description = "" },
            new(){ Index = 084, Name = "Unknown 3-4",        StartByte = 0x2B, Type = DataType.bit_,      Bits = 1,   StartBit = 4,      Description = "" },
            new(){ Index = 085, Name = "Unknown 3-5",        StartByte = 0x2B, Type = DataType.bit_,      Bits = 1,   StartBit = 5,      Description = "" },
            new(){ Index = 086, Name = "Unknown 3-6",        StartByte = 0x2B, Type = DataType.bit_,      Bits = 1,   StartBit = 6,      Description = "" },
            new(){ Index = 087, Name = "Unknown 3-7",        StartByte = 0x2B, Type = DataType.bit_,      Bits = 1,   StartBit = 7,      Description = "" },
            new(){ Index = 088, Name = "Battle Target ID",   StartByte = 0x2C, Type = DataType.uint32_,                                  Description = "" },

            // PS2: GP_SERV_CHAR_PC remaining fields.
            new(){ Index = 089, Name = "Costume ID",         StartByte = 0x30, Type = DataType.uint16_,                                  Description = "" },
            new(){ Index = 090, Name = "Ballista Info",      StartByte = 0x32, Type = DataType.uint8_,                                   Description = "" },

            //flags4_t
            new(){ Index = 091, Name = "Unknown 0-0",        StartByte = 0x33, Type = DataType.bit_,      Bits = 1,                      Description = "" },
            new(){ Index = 092, Name = "Trial Flag",         StartByte = 0x33, Type = DataType.bit_,      Bits = 1,   StartBit = 1,      Description = "" },
            new(){ Index = 093, Name = "Unknown 0-2",        StartByte = 0x33, Type = DataType.bit_,      Bits = 2,   StartBit = 2,      Description = "" },
            new(){ Index = 094, Name = "Unknown 0-4",        StartByte = 0x33, Type = DataType.bit_,      Bits = 2,   StartBit = 4,      Description = "" },
            new(){ Index = 095, Name = "Job Master Flag",    StartByte = 0x33, Type = DataType.bit_,      Bits = 1,   StartBit = 6,      Description = "" },
            new(){ Index = 096, Name = "Unknown 0-7",        StartByte = 0x33, Type = DataType.bit_,      Bits = 1,   StartBit = 7,      Description = "" },

            new(){ Index = 097, Name = "Custom Mount 1",     StartByte = 0x34, Type = DataType.uint32_,                                  Description = "" },
            new(){ Index = 098, Name = "Custom Mount 2",     StartByte = 0x35, Type = DataType.uint32_,                                  Description = "" },

            new(){ Index = 099, Name = "Pet Index",          StartByte = 0x3C, Type = DataType.uint16_,                                  Description = "" },
            new(){ Index = 100, Name = "Monstrosity Species",StartByte = 0x3E, Type = DataType.uint16_,                                  Description = "" },
            new(){ Index = 101, Name = "Monstrosity ID #1",  StartByte = 0x40, Type = DataType.uint8_,                                   Description = "" },
            new(){ Index = 102, Name = "Monstrosity ID #2",  StartByte = 0x41, Type = DataType.uint8_,                                   Description = "" },

            //flags5_t
            new(){ Index = 103, Name = "Geo Indi Element",   StartByte = 0x42, Type = DataType.bit_,      Bits = 4,                      Description = "" },
            new(){ Index = 104, Name = "Geo Indi Size",      StartByte = 0x42, Type = DataType.bit_,      Bits = 2,   StartBit = 4,      Description = "" },
            new(){ Index = 105, Name = "Geo Indi Flag",      StartByte = 0x42, Type = DataType.bit_,      Bits = 1,   StartBit = 6,      Description = "" },
            new(){ Index = 106, Name = "Unknown 0-7",        StartByte = 0x42, Type = DataType.bit_,      Bits = 1,   StartBit = 7,      Description = "" },

            new(){ Index = 107, Name = "Hit Box Size",       StartByte = 0x43, Type = DataType.uint16_,                                  Description = "" },

            //flags6_t
            new(){ Index = 108, Name = "Gate ID",            StartByte = 0x44, Type = DataType.bit_,      Bits = 4,                      Description = "" },
            new(){ Index = 109, Name = "Mount Index",        StartByte = 0x44, Type = DataType.bit_,      Bits = 8,   StartBit = 4,      Description = "" },
            new(){ Index = 110, Name = "Unknown 1-3",        StartByte = 0x45, Type = DataType.bit_,      Bits = 20,  StartBit = 3,      Description = "" },

        ];
        public static List<Field> SubKind0 { get; } =
        [
            new(){ Index = 121, Name = "Name",               StartByte = 0x5A, Type = DataType.array_16,                                  Description = "" },
        ];
        public static List<Field> SubKind1 { get; } =
        [
            new(){ Index = 111, Name = "Face",               StartByte = 0x48, Type = DataType.uint8_,                                Description = "" },
            new(){ Index = 112, Name = "Race",               StartByte = 0x49, Type = DataType.uint8_,                                Description = "" },
            new(){ Index = 113, Name = "Head",               StartByte = 0x4A, Type = DataType.uint16_,                               Description = "" },
            new(){ Index = 114, Name = "Body",               StartByte = 0x4C, Type = DataType.uint16_,                               Description = "" },
            new(){ Index = 115, Name = "Hands",              StartByte = 0x4E, Type = DataType.uint16_,                               Description = "" },
            new(){ Index = 116, Name = "Legs",               StartByte = 0x50, Type = DataType.uint16_,                               Description = "" },
            new(){ Index = 117, Name = "Feet",               StartByte = 0x52, Type = DataType.uint16_,                               Description = "" },
            new(){ Index = 118, Name = "Main",               StartByte = 0x54, Type = DataType.uint16_,                               Description = "" },
            new(){ Index = 119, Name = "Sub",                StartByte = 0x56, Type = DataType.uint16_,                               Description = "" },
            new(){ Index = 120, Name = "Ranged",             StartByte = 0x58, Type = DataType.uint16_,                               Description = "" },
        ];
    }
}