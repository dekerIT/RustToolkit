using System.IO;
using System.Net.Http;
using System.Text.Json;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media.Imaging;
using RustToolkit.Desktop.Models;
using RustToolkit.Desktop.Services;

namespace RustToolkit.Desktop.Views;

public sealed class CategoryViewModel
{
    public CategoryViewModel(string name, IReadOnlyList<RustHelpItemSummary> items, bool isExpanded)
    {
        Name = name;
        Items = items;
        IsExpanded = isExpanded;
    }

    public string Name { get; }

    public IReadOnlyList<RustHelpItemSummary> Items { get; }

    public bool IsExpanded { get; set; }
}

public partial class RecyclingPage : System.Windows.Controls.UserControl
{
    private static readonly string[] CategoryOrder =
    [
        "Components",
        "Construction",
        "Resources",
        "Clothing",
        "Tools",
        "Medical",
        "Food",
        "Weapons",
        "Ammo",
        "Traps",
        "Electrical",
        "Misc",
        "Other",
    ];

    private readonly RustHelpItemService _service;
    private RustHelpCatalog? _catalog;
    private RustHelpItemDetails? _selected;
    private bool _catalogReady;
    private int _loadVersion;

    public RecyclingPage(RustHelpItemService service)
    {
        InitializeComponent();
        _service = service;
    }

    private async void RecyclingPage_Loaded(object sender, RoutedEventArgs e)
    {
        if (_catalogReady)
        {
            return;
        }

        try
        {
            StatusText.Text = "Loading the item catalog…";
            _catalog = await _service.EnsureCatalogAsync();
            _catalogReady = true;
            StatusText.Text = $"{_catalog.Items.Count:N0} items";
            ApplyFilter();
        }
        catch (Exception exception) when (IsCatalogError(exception))
        {
            StatusText.Text = $"Could not load the item catalog: {exception.Message}";
        }
    }

    private void SearchBox_TextChanged(object sender, TextChangedEventArgs e) => ApplyFilter();

    private void ApplyFilter()
    {
        if (_catalog is null)
        {
            return;
        }

        var query = SearchBox.Text?.Trim() ?? string.Empty;
        var grouped = _catalog.Items
            .Where(item => string.IsNullOrEmpty(query)
                || item.DisplayName.Contains(query, StringComparison.OrdinalIgnoreCase)
                || item.ShortName.Contains(query, StringComparison.OrdinalIgnoreCase))
            .GroupBy(CategoryName)
            .Select(group => new CategoryViewModel(
                group.Key,
                group.OrderBy(item => item.DisplayName, StringComparer.CurrentCultureIgnoreCase).ToList(),
                isExpanded: !string.IsNullOrEmpty(query) || group.Key == "A"))
            .OrderBy(group =>
            {
                var index = Array.IndexOf(CategoryOrder, group.Name);
                return index >= 0 ? index : CategoryOrder.Length;
            })
            .ThenBy(group => group.Name, StringComparer.CurrentCultureIgnoreCase)
            .ToList();

        ItemTree.ItemsSource = grouped;
    }

    private static string CategoryName(RustHelpItemSummary item) =>
        string.IsNullOrWhiteSpace(item.DisplayName) ? "#" : char.ToUpperInvariant(item.DisplayName[0]).ToString();

    private void ItemTree_SelectedItemChanged(object sender, RoutedPropertyChangedEventArgs<object> e)
    {
        if (ItemTree.SelectedItem is not RustHelpItemSummary item)
        {
            return;
        }

        TrySetIcon(SelectedItemIcon, item.IconUrl);
        SelectedItemName.Text = item.DisplayName;
        _ = LoadItemDetailsAsync(item);
    }

    private async Task LoadItemDetailsAsync(RustHelpItemSummary item)
    {
        var version = ++_loadVersion;
        RecyclerNote.Text = "Loading recycling data…";
        RecyclerRows.ItemsSource = null;
        try
        {
            var result = await _service.GetItemDetailsAsync(item.PageSlug);
            if (version != _loadVersion)
            {
                return;
            }

            _selected = result.Item;
            SelectedItemName.Text = _selected.Name;
            TrySetIcon(SelectedItemIcon, item.IconUrl);
            ShowOutputs();
        }
        catch (Exception exception) when (IsCatalogError(exception) || exception is TimeoutException)
        {
            if (version != _loadVersion)
            {
                return;
            }

            _selected = null;
            RecyclerRows.ItemsSource = null;
            RecyclerNote.Text = $"Could not load recycling data: {exception.Message}";
        }
    }

    private void QuantityBox_TextChanged(object sender, TextChangedEventArgs e) => ShowOutputs();

    private void ShowOutputs()
    {
        if (_selected is null)
        {
            return;
        }

        var quantity = int.TryParse(QuantityBox.Text, out var parsed) && parsed > 0 ? parsed : 1;
        var section = _selected.Sections.FirstOrDefault(candidate =>
            candidate.Name.Contains("recycl", StringComparison.OrdinalIgnoreCase)
            && !candidate.Name.Contains("recycled from", StringComparison.OrdinalIgnoreCase));
        if (section is null || section.Rows.Count == 0)
        {
            RecyclerRows.ItemsSource = null;
            RecyclerNote.Text = "RustHelp has no recycler rows for this item.";
            return;
        }

        RecyclerNote.Text = string.IsNullOrWhiteSpace(section.Description)
            ? "Amounts are for one item, multiplied by the quantity."
            : section.Description;
        RecyclerRows.ItemsSource = section.Rows.Select(row => new RecyclerRowView(
            row.Title,
            row.IconUrl,
            row.Cells.Select(cell => new RecyclerCellView(
                cell.Label,
                cell.Text,
                cell.Entries.Select(entry => new RecyclerEntryView(
                    entry.Name,
                    entry.IconUrl,
                    ScaleQuantity(entry.Quantity, quantity))).ToList())).ToList())).ToList();
    }

    private static string ScaleQuantity(string quantity, int count)
    {
        if (count == 1 || !RecyclingOutputCalculator.TryParse(quantity, out var low, out var high))
        {
            return quantity;
        }

        var scaledLow = (long)Math.Round(low * count, MidpointRounding.AwayFromZero);
        var scaledHigh = (long)Math.Round(high * count, MidpointRounding.AwayFromZero);
        return scaledLow == scaledHigh ? $"×{scaledLow:N0}" : $"×{scaledLow:N0}–{scaledHigh:N0}";
    }

    private sealed record RecyclerEntryView(string Name, string IconUrl, string Quantity);

    private sealed record RecyclerCellView(string Label, string Text, IReadOnlyList<RecyclerEntryView> Entries);

    private sealed record RecyclerRowView(string Title, string IconUrl, IReadOnlyList<RecyclerCellView> Cells)
    {
        public string Initials => new(Title.Where(char.IsLetterOrDigit).Take(2).Select(char.ToUpperInvariant).ToArray());
    }

    private static void TrySetIcon(System.Windows.Controls.Image image, string? url)
    {
        if (string.IsNullOrWhiteSpace(url) || !Uri.TryCreate(url, UriKind.Absolute, out var uri))
        {
            image.Source = null;
            return;
        }

        try
        {
            image.Source = new BitmapImage(uri);
        }
        catch (Exception exception) when (
            exception is IOException or InvalidOperationException or UriFormatException or NotSupportedException)
        {
            image.Source = null;
        }
    }

    private static bool IsCatalogError(Exception exception) =>
        exception is HttpRequestException
            or TaskCanceledException
            or InvalidDataException
            or IOException
            or JsonException
            or InvalidOperationException
            or TimeoutException
            or UnauthorizedAccessException;
}
