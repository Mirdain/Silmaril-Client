using CommunityToolkit.Mvvm.ComponentModel;
using System.Collections.ObjectModel;

namespace Silmaril_Client.Model.Settings;

public partial class Priority : ObservableObject
{
    [ObservableProperty] public partial ObservableCollection<string> Actions { get; set; } = [];
}