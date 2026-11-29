using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using RustToolkit.Desktop.Models;
using Brush = System.Windows.Media.Brush;
using Button = System.Windows.Controls.Button;
using Clipboard = System.Windows.Clipboard;
using FontFamily = System.Windows.Media.FontFamily;
using Image = System.Windows.Controls.Image;

namespace RustToolkit.Desktop.Views;

public partial class CamerasPage : System.Windows.Controls.UserControl
{
    public CamerasPage()
    {
        InitializeComponent();
        Rebuild();
    }

    private void SearchBox_TextChanged(object sender, TextChangedEventArgs e) => Rebuild();

    private void Rebuild()
    {
        CardsHost.Children.Clear();
        var query = SearchBox.Text?.Trim() ?? string.Empty;
        foreach (var spot in CameraCatalog.All)
        {
            var codes = spot.Codes
                .Where(code => string.IsNullOrEmpty(query)
                    || spot.Monument.Contains(query, StringComparison.OrdinalIgnoreCase)
                    || code.Contains(query, StringComparison.OrdinalIgnoreCase))
                .ToList();
            if (codes.Count == 0)
            {
                continue;
            }

            var card = new Border
            {
                Width = 280,
                Margin = new Thickness(0, 0, 12, 12),
                Padding = new Thickness(14),
                Background = (Brush)FindResource("PanelBackground"),
                BorderBrush = (Brush)FindResource("PanelBorderBrush"),
                BorderThickness = new Thickness(1),
                CornerRadius = new CornerRadius(16),
            };
            var stack = new StackPanel();
            stack.Children.Add(new Image
            {
                Source = new System.Windows.Media.Imaging.BitmapImage(new Uri(spot.ImageUri)),
                Height = 120,
                Stretch = Stretch.Uniform,
                HorizontalAlignment = System.Windows.HorizontalAlignment.Left,
                Margin = new Thickness(0, 0, 0, 10),
            });
            stack.Children.Add(new TextBlock
            {
                Text = spot.Monument,
                FontSize = 18,
                FontWeight = FontWeights.SemiBold,
            });
            if (!string.IsNullOrEmpty(spot.Note))
            {
                stack.Children.Add(new TextBlock
                {
                    Text = spot.Note,
                    TextWrapping = TextWrapping.Wrap,
                    Foreground = (Brush)FindResource("MutedBrush"),
                    Margin = new Thickness(0, 6, 0, 0),
                });
            }

            foreach (var code in codes)
            {
                var button = new Button
                {
                    Content = code,
                    Tag = code,
                    Margin = new Thickness(0, 8, 0, 0),
                    HorizontalContentAlignment = System.Windows.HorizontalAlignment.Left,
                    FontFamily = new FontFamily("Consolas"),
                };
                button.Click += CopyCode_Click;
                stack.Children.Add(button);
            }

            card.Child = stack;
            CardsHost.Children.Add(card);
        }
    }

    private void CopyCode_Click(object sender, RoutedEventArgs e)
    {
        if (sender is not Button button || button.Tag is not string code)
        {
            return;
        }

        Clipboard.SetText(code.Replace("****", "", StringComparison.Ordinal));
        button.Content = "Copied";
        var timer = new System.Windows.Threading.DispatcherTimer { Interval = TimeSpan.FromMilliseconds(900) };
        timer.Tick += (_, _) =>
        {
            button.Content = code;
            timer.Stop();
        };
        timer.Start();
    }
}
