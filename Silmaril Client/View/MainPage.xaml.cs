using Microsoft.UI.Xaml.Controls;
using Silmaril_Client.Model.Applicaiton;
using Silmaril_Client.ViewModels;

namespace Silmaril_Client
{
    public sealed partial class MainPage : Page
    {
        public MainPageViewModel ViewModel { get; } = new();

        public MainPage()
        {
            InitializeComponent();
        }

        private void UpdateType_ComboBox_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (sender is not ComboBox comboBox) { return; }
            ViewModel.SpeedVisible = (ClientUpdateType)comboBox.SelectedItem != ClientUpdateType.Once;
        }
        private void Style_ComboBox_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (sender is not ComboBox comboBox) { return; }
            if (comboBox.SelectedItem is null) { return; }
            switch (comboBox.SelectedItem.ToString())
            {
                case "Settings":
                    Object_ComboBox.ItemsSource = SettingObjects.Settings.Keys;
                    PlayerName.Visibility = Microsoft.UI.Xaml.Visibility.Visible;
                    SubObject_StackPanel.Visibility = Microsoft.UI.Xaml.Visibility.Visible;
                    break;
                case "Game":
                    Object_ComboBox.ItemsSource = GameObjects.Game.Keys;
                    PlayerName.Visibility = Microsoft.UI.Xaml.Visibility.Collapsed;
                    ViewModel.CurrentCommand.PlayerName = string.Empty;
                    ViewModel.CurrentCommand.SubObject = string.Empty;
                    SubObject_StackPanel.Visibility = Microsoft.UI.Xaml.Visibility.Collapsed;
                    break;
                case "Player":
                    Object_ComboBox.ItemsSource = PlayerObjects.Player.Keys;
                    PlayerName.Visibility = Microsoft.UI.Xaml.Visibility.Visible;
                    SubObject_StackPanel.Visibility = Microsoft.UI.Xaml.Visibility.Collapsed;
                    ViewModel.CurrentCommand.SubObject = string.Empty;
                    break;
            }
        }
        private void Object_ComboBox_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (sender is not ComboBox comboBox) { return; }
            if (comboBox.SelectedItem is null) { return; }
            switch (comboBox.SelectedItem.ToString())
            {
                case "Config":
                    ViewModel.SubObjectVisible = false;
                    break;
                case "Priority":
                    ViewModel.SubObjectVisible = false;
                    break;
                case "Movement":
                    ViewModel.SubObjectVisible = true;
                    SubObject_ComboBox.ItemsSource = SettingObjects.Movement.Keys;
                    break;
                case "Combat":
                    ViewModel.SubObjectVisible = true;
                    SubObject_ComboBox.ItemsSource = SettingObjects.Combat.Keys;
                    break;
                case "Healing":
                    ViewModel.SubObjectVisible = true;
                    SubObject_ComboBox.ItemsSource = SettingObjects.Healing.Keys;
                    break;
                case "Debuff":
                    ViewModel.SubObjectVisible = true;
                    SubObject_ComboBox.ItemsSource = SettingObjects.Debuff.Keys;
                    break;
                case "Enhancing":
                    ViewModel.SubObjectVisible = true;
                    SubObject_ComboBox.ItemsSource = SettingObjects.Enhancing.Keys;
                    break;
                case "JobAbilities":
                    ViewModel.SubObjectVisible = false;
                    break;
                case "Fighting":
                    ViewModel.SubObjectVisible = true;
                    SubObject_ComboBox.ItemsSource = SettingObjects.Fighting.Keys;
                    break;
                case "Scripts":
                    ViewModel.SubObjectVisible = true;
                    SubObject_ComboBox.ItemsSource = SettingObjects.Scripts.Keys;
                    break;
                case "SettingOptions":
                    ViewModel.SubObjectVisible = true;
                    SubObject_ComboBox.ItemsSource = SettingObjects.SettingOptions.Keys;
                    break;
                case "Game":
                    ViewModel.SubObjectVisible = false;
                    break;
            }
        }
    }
}