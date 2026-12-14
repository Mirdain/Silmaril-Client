using CommunityToolkit.Mvvm.ComponentModel;
using System.Collections.ObjectModel;

namespace Silmaril_Client.Model.Game;

public class ChatLog
{
    public ObservableCollection<Chat> FromGame { get; set; } = [];
    public ObservableCollection<Chat> ToGame { get; set; } = [];
    public ObservableCollection<Chat> Battle { get; set; } = [];
    public ObservableCollection<Chat> Yell { get; set; } = [];
    public ObservableCollection<Chat> Shout { get; set; } = [];
    public ObservableCollection<Chat> Party { get; set; } = [];
    public ObservableCollection<Chat> Say { get; set; } = [];
    public ObservableCollection<Chat> Tell { get; set; } = [];
    public ObservableCollection<Chat> Linkshell1 { get; set; } = [];
    public ObservableCollection<Chat> Linkshell2 { get; set; } = [];
    public ObservableCollection<Chat> Unity { get; set; } = [];
    public ObservableCollection<Chat> Assist { get; set; } = [];
    public ObservableCollection<Chat> System { get; set; } = [];
}
public partial class Chat : ObservableObject
{
    [ObservableProperty] public partial string Source { get; set; } = string.Empty;
    [ObservableProperty] public partial string Message { get; set; } = string.Empty;
    [ObservableProperty] public partial DateTime Time { get; set; }
    [ObservableProperty] public partial string? To { get; set; }
    [ObservableProperty] public partial string? From { get; set; }
}
public enum ChatLogType
{
    FromGame,
    ToGame,
    Battle,
    Yell,
    Shout,
    Party,
    Say,
    Tell,
    Linkshell1,
    Linkshell2,
    Unity,
    Assist,
    System,
    Error
}
