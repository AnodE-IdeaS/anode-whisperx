// Small modal dialogs styled with F-UI's mineral matte card & button tokens.

using System.Threading.Tasks;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Layout;
using Avalonia.Media;

namespace WhisperLite.App
{
    public static class Dialogs
    {
        public static async Task<bool> Confirm(Window owner, string question, string yes, string no)
        {
            bool result = false;
            var w = new Window
            {
                Title = "AnodE WhisperX",
                SizeToContent = SizeToContent.WidthAndHeight,
                CanResize = false,
                WindowStartupLocation = WindowStartupLocation.CenterOwner,
                FlowDirection = owner.FlowDirection,
                FontFamily = owner.FontFamily,
                ShowInTaskbar = false,
            };
            w.Bind(Window.BackgroundProperty, w.GetResourceObservable("CardBackground"));

            var text = new TextBlock
            {
                Text = question,
                TextWrapping = TextWrapping.Wrap,
                MaxWidth = 360,
                FontSize = 13.5,
                LineHeight = 20,
            };
            text.Bind(TextBlock.ForegroundProperty, text.GetResourceObservable("InkPrimary"));

            var yesButton = new Button { Content = yes, Padding = new Thickness(14, 6) };
            yesButton.Classes.Add("fui-primary");
            var noButton = new Button { Content = no, Padding = new Thickness(14, 6), IsDefault = true, IsCancel = true };
            noButton.Classes.Add("fui-ghost");
            yesButton.Click += (s, e) => { result = true; w.Close(); };
            noButton.Click += (s, e) => w.Close();

            var buttons = new StackPanel
            {
                Orientation = Orientation.Horizontal,
                Spacing = 8,
                HorizontalAlignment = HorizontalAlignment.Right,
            };
            buttons.Children.Add(noButton);
            buttons.Children.Add(yesButton);

            var panel = new StackPanel { Margin = new Thickness(20), Spacing = 18 };
            panel.Children.Add(text);
            panel.Children.Add(buttons);
            w.Content = panel;
            await w.ShowDialog(owner);
            return result;
        }
    }
}
