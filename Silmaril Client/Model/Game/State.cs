using CommunityToolkit.Mvvm.ComponentModel;

namespace Silmaril_Client.Model.Game;

public partial class State : ObservableObject
{
    [ObservableProperty] public partial bool Enabled { get; set; }
    [ObservableProperty] public partial bool Alive { get; set; }
    [ObservableProperty] public partial bool NeedRaise { get; set; }
    [ObservableProperty] public partial bool LockedOn { get; set; }
    [ObservableProperty] public partial bool Engaged { get; set; }              //Player is in combat
    [ObservableProperty] public partial bool Fighting { get; set; }             //Need to fix as this is unassigned and not used anywhere
    [ObservableProperty] public partial bool Following { get; set; }            //Follow Movement
    [ObservableProperty] public partial bool Tether { get; set; }               //Tether Movement
    [ObservableProperty] public partial bool Battle { get; set; }               //Battle Movement
    [ObservableProperty] public partial bool Navigation { get; set; }           //Navigation Movement
    [ObservableProperty] public partial bool CampSite { get; set; }             //Camp Site Movement
    [ObservableProperty] public partial bool TetherLeader { get; set; }
    [ObservableProperty] public partial bool MirrorEnabled { get; set; }
    [ObservableProperty] public partial bool Moving { get; set; }
    [ObservableProperty] public partial bool Casting { get; set; }
    [ObservableProperty] public partial bool Busy { get; set; }
    [ObservableProperty] public partial bool Paused { get; set; }
    [ObservableProperty] public partial bool Que { get; set; }
    [ObservableProperty] public partial bool Unlocked { get; set; }
    [ObservableProperty] public partial bool Zoning { get; set; }
    [ObservableProperty] public partial bool RunToZone { get; set; }
    [ObservableProperty] public partial string OldZoneName { get; set; } = "Unknown";
    [ObservableProperty] public partial string OldZoneID { get; set; } = "0";
}