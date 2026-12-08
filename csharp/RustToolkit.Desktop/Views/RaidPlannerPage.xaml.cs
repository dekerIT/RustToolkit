using System.IO;
using System.Net.Http;
using System.Text.Json;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media.Imaging;
using RustToolkit.Desktop.Models;
using RustToolkit.Desktop.Services;
using Image = System.Windows.Controls.Image;

namespace RustToolkit.Desktop.Views;

public partial class RaidPlannerPage : System.Windows.Controls.UserControl
{
    private readonly RustHelpItemService _items;
    private List<RaidTarget> _targets = [];
    private int _loadVersion;

    public RaidPlannerPage(RustHelpItemService items)
    {
        InitializeComponent();
        _items = items;
    }

    private async void RaidPlannerPage_Loaded(object sender, RoutedEventArgs e)
    {
        if (_targets.Count > 0)
        {
            return;
        }

        try
        {
            _targets = RaidTargets.Build(catalog: null);
            ApplyFilter();
            StatusText.Text = "Loading doors, windows, and turrets…";

            RustHelpCatalog? catalog = null;
            try
            {
                catalog = await _items.EnsureCatalogAsync();
            }
            catch (Exception exception) when (IsLoadError(exception))
            {
                StatusText.Text = "RustHelp items are unavailable. Walls and foundations are still listed.";
            }

            _targets = RaidTargets.Build(catalog);
            ApplyFilter();
            if (catalog is not null)
            {
                StatusText.Text = "Search a wall, door, or turret.";
            }
        }
        catch (Exception exception)
        {
            StatusText.Text = $"Could not open the raid list: {exception.Message}";
        }
    }

    private void SearchBox_TextChanged(object sender, TextChangedEventArgs e) => ApplyFilter();

    private void ApplyFilter()
    {
        var query = SearchBox.Text?.Trim() ?? string.Empty;
        TargetList.ItemsSource = _targets
            .Where(target => string.IsNullOrEmpty(query)
                || target.Name.Contains(query, StringComparison.OrdinalIgnoreCase))
            .ToList();
    }

    private void TargetList_SelectionChanged(object sender, SelectionChangedEventArgs e)
    {
        if (TargetList.SelectedItem is not RaidTarget item)
        {
            return;
        }

        SelectedName.Text = item.Name;
        TrySetIcon(item.IconUrl);
        _ = LoadAsync(item);
    }

    private async Task LoadAsync(RaidTarget item)
    {
        var version = ++_loadVersion;
        StatusText.Text = "Loading the RustHelp raiding table…";
        RaidRows.Items.Clear();
        try
        {
            var details = item.Section == "building"
                ? await _items.GetBuildingDetailsAsync(item.PageSlug)
                : await _items.GetItemDetailsAsync(item.PageSlug);
            if (version != _loadVersion)
            {
                return;
            }

            SelectedName.Text = details.Item.Name;
            var rows = details.Item.Sections
                .Where(section => IsRaidSection(section.Name))
                .SelectMany(section => section.Rows)
                .ToList();
            StatusText.Text = rows.Count == 0
                ? "RustHelp has no raiding table for this item."
                : details.IsCached ? "Cached RustHelp page" : "RustHelp page";
            foreach (var row in rows)
            {
                RaidRows.Items.Add(BuildRow(row));
            }
        }
        catch (Exception exception) when (IsLoadError(exception))
        {
            if (version == _loadVersion)
            {
                StatusText.Text = exception is HttpRequestException
                    ? "RustHelp could not open this page."
                    : $"Could not load the raiding table: {exception.Message}";
            }
        }
    }

    private static bool IsRaidSection(string name) =>
        name.Contains("raid", StringComparison.OrdinalIgnoreCase)
        || name.Contains("explosive", StringComparison.OrdinalIgnoreCase)
        || name.Contains("destroy", StringComparison.OrdinalIgnoreCase);

    private UIElement BuildRow(RustHelpSectionRow row)
    {
        var stack = new StackPanel { Margin = new Thickness(0, 0, 0, 8) };
        stack.Children.Add(new TextBlock
        {
            Text = row.Title,
            FontWeight = FontWeights.SemiBold,
            TextWrapping = TextWrapping.Wrap,
            Margin = new Thickness(0, 0, 0, 6),
        });
        foreach (var cell in row.Cells)
        {
            if (!string.IsNullOrWhiteSpace(cell.Label))
            {
                stack.Children.Add(new TextBlock
                {
                    Text = cell.Label,
                    Foreground = (System.Windows.Media.Brush)FindResource("MutedBrush"),
                    FontSize = 11,
                });
            }

            var wrap = new WrapPanel();
            foreach (var entry in cell.Entries)
            {
                var chip = new StackPanel { Width = 96, Margin = new Thickness(0, 4, 8, 8) };
                chip.Children.Add(new Image { Source = ImageSource(entry.IconUrl), Height = 48, Stretch = System.Windows.Media.Stretch.Uniform });
                chip.Children.Add(new TextBlock { Text = entry.Name, FontSize = 11, TextAlignment = TextAlignment.Center, TextWrapping = TextWrapping.Wrap });
                chip.Children.Add(new TextBlock
                {
                    Text = entry.Quantity,
                    FontSize = 13,
                    FontWeight = FontWeights.Bold,
                    Foreground = (System.Windows.Media.Brush)FindResource("AccentBrush"),
                    TextAlignment = TextAlignment.Center,
                });
                wrap.Children.Add(chip);
            }

            if (!string.IsNullOrWhiteSpace(cell.Text) && cell.Entries.Count == 0)
            {
                stack.Children.Add(new TextBlock { Text = cell.Text, TextWrapping = TextWrapping.Wrap, Margin = new Thickness(0, 2, 0, 6) });
            }

            stack.Children.Add(wrap);
        }

        return new Border
        {
            Background = (System.Windows.Media.Brush)FindResource("PanelBackground"),
            CornerRadius = new CornerRadius(10),
            Padding = new Thickness(12),
            Child = stack,
        };
    }

    private void TrySetIcon(string? url)
    {
        SelectedIcon.Source = ImageSource(url);
    }

    private static BitmapImage? ImageSource(string? url)
    {
        if (string.IsNullOrWhiteSpace(url) || !Uri.TryCreate(url, UriKind.Absolute, out var uri))
        {
            return null;
        }

        try
        {
            return new BitmapImage(uri);
        }
        catch (Exception exception) when (exception is IOException or InvalidOperationException or NotSupportedException)
        {
            return null;
        }
    }

    private static bool IsLoadError(Exception exception) =>
        exception is HttpRequestException
            or TaskCanceledException
            or InvalidDataException
            or IOException
            or JsonException
            or InvalidOperationException
            or TimeoutException
            or UnauthorizedAccessException;
}
