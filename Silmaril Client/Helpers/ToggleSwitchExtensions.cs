using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using System.Windows.Input;

namespace Silmaril_Client.Helpers
{
    public static class ToggleSwitchExtensions
    {
        public static readonly DependencyProperty CommandProperty =
                DependencyProperty.RegisterAttached(
                    "Command",
                    typeof(ICommand),
                    typeof(ToggleSwitchExtensions),
                    new PropertyMetadata(null, OnCommandChanged));

        public static ICommand GetCommand(DependencyObject obj) =>
            (ICommand)obj.GetValue(CommandProperty);

        public static void SetCommand(DependencyObject obj, ICommand value) =>
            obj.SetValue(CommandProperty, value);

        public static readonly DependencyProperty CommandParameterProperty =
            DependencyProperty.RegisterAttached(
                "CommandParameter",
                typeof(object),
                typeof(ToggleSwitchExtensions),
                new PropertyMetadata(null));

        public static object GetCommandParameter(DependencyObject obj) => obj.GetValue(CommandParameterProperty);

        public static void SetCommandParameter(DependencyObject obj, object value) => obj.SetValue(CommandParameterProperty, value);

        private static void OnCommandChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
        {
            if (d is not ToggleSwitch toggleSwitch) { return; }

            // Always unsubscribe first to avoid duplicate handlers
            toggleSwitch.Toggled -= OnToggleSwitchToggled;

            if (e.NewValue is ICommand) { toggleSwitch.Toggled += OnToggleSwitchToggled; }
        }

        private static void OnToggleSwitchToggled(object sender, RoutedEventArgs e)
        {
            if (sender is not ToggleSwitch toggleSwitch) { return; }

            ICommand command = GetCommand(toggleSwitch);
            if (command == null) { return; }

            // Fallback to toggleSwitch.IsOn if no explicit parameter is provided
            object parameter = GetCommandParameter(toggleSwitch) ?? toggleSwitch.IsOn;

            if (command.CanExecute(parameter)) { command.Execute(parameter); }
        }
    }
}