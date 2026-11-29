using System.Windows;
using System.Windows.Controls;
using RustToolkit.Desktop.Models;

namespace RustToolkit.Desktop.Views;

public partial class MonumentsPage : System.Windows.Controls.UserControl
{
    private string _tier = "All";

    public MonumentsPage()
    {
        InitializeComponent();
        ApplyFilter();
    }

    private void SearchBox_TextChanged(object sender, TextChangedEventArgs e) => ApplyFilter();

    private void Filter_Click(object sender, RoutedEventArgs e)
    {
        _tier = sender switch
        {
            _ when ReferenceEquals(sender, GreenFilter) => "Green",
            _ when ReferenceEquals(sender, BlueFilter) => "Blue",
            _ when ReferenceEquals(sender, RedFilter) => "Red",
            _ => "All",
        };
        AllFilter.IsChecked = _tier == "All";
        GreenFilter.IsChecked = _tier == "Green";
        BlueFilter.IsChecked = _tier == "Blue";
        RedFilter.IsChecked = _tier == "Red";
        ApplyFilter();
    }

    private void ApplyFilter()
    {
        var query = SearchBox.Text?.Trim() ?? string.Empty;
        var items = MonumentPuzzleCatalog.All
            .Where(puzzle => _tier == "All" || puzzle.Tier == _tier)
            .Where(puzzle => string.IsNullOrEmpty(query)
                || puzzle.Name.Contains(query, StringComparison.OrdinalIgnoreCase)
                || puzzle.Needs.Contains(query, StringComparison.OrdinalIgnoreCase))
            .ToList();
        var previous = MonumentList.SelectedItem as MonumentPuzzle;
        MonumentList.ItemsSource = items;
        MonumentList.SelectedItem = items.FirstOrDefault(puzzle => ReferenceEquals(puzzle, previous))
            ?? items.FirstOrDefault();
        if (MonumentList.SelectedItem is null)
        {
            Show(null);
        }
    }

    private void MonumentList_SelectionChanged(object sender, SelectionChangedEventArgs e) =>
        Show(MonumentList.SelectedItem as MonumentPuzzle);

    private void Show(MonumentPuzzle? puzzle)
    {
        if (puzzle is null)
        {
            MonumentImage.Source = null;
            MonumentName.Text = "No monument matches";
            TierText.Text = string.Empty;
            NeedsText.Text = string.Empty;
            RadiationText.Text = string.Empty;
            RewardText.Text = string.Empty;
            BringList.ItemsSource = null;
            LootList.ItemsSource = null;
            StepsList.ItemsSource = null;
            return;
        }

        MonumentImage.Source = new System.Windows.Media.Imaging.BitmapImage(new Uri(puzzle.ImageUri));
        MonumentName.Text = puzzle.Name;
        TierText.Text = puzzle.TierLabel;
        NeedsText.Text = puzzle.Needs;
        RadiationText.Text = puzzle.Radiation;
        RewardText.Text = puzzle.Reward;
        BringList.ItemsSource = puzzle.Bring;
        LootList.ItemsSource = puzzle.Loot;
        StepsList.ItemsSource = puzzle.Steps
            .Select((step, index) => $"{index + 1}.  {step}")
            .ToList();
    }
}
