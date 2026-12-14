using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Silmaril_Client.Connection;
using Silmaril_Client.Model.Applicaiton;

namespace Silmaril_Client.ViewModels;

public partial class MainPageViewModel : ObservableObject
{
    [ObservableProperty] public partial ClientCommand? LastCommand { get; set; }
    [ObservableProperty] public partial ClientCommand CurrentCommand { get; set; } = new();
    [ObservableProperty] public partial bool SubObjectVisible { get; set; }
    [ObservableProperty] public partial bool SpeedVisible { get; set; }
    [ObservableProperty] public partial List<string> SubObjects { get; set; } = [];

    public MainPageViewModel()
    {
        Instance.Session.PropertyChanged += Connection_PropertyChanged;
    }
    private void Connection_PropertyChanged(object? sender, System.ComponentModel.PropertyChangedEventArgs e)
    {
        PulseCommand.NotifyCanExecuteChanged();
    }

    [RelayCommand]
    private static async Task Server(bool state)
    {
        if (state) { await ServerConnect.Run(); }
        else
        {
            Instance.Session.Stream?.Close();
            Instance.Session.TCPSession?.Close();
            Instance.Session.Connected = false;
        }
    }
    [RelayCommand(CanExecute = nameof(CanPulse))]
    private async Task Pulse()
    {
        if (!Instance.Session.Connected) { return; }

        ClientCommand command = new()
        {
            Command = ClientCommandType.Request,
            Style = ClientStyleType.Game,
            Update = ClientUpdateType.Once,
            Object = nameof(GameData.Items),
        };

        CurrentCommand ??= command;

        await SendData.ToServer(CurrentCommand);
        LastCommand = CurrentCommand.Clone();
    }
    private static bool CanPulse() { return Instance.Session.Connected; }
}