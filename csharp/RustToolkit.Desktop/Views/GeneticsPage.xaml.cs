using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using RustToolkit.Desktop.Services;
using Brush = System.Windows.Media.Brush;
using Brushes = System.Windows.Media.Brushes;
using Button = System.Windows.Controls.Button;
using Color = System.Windows.Media.Color;
using FontFamily = System.Windows.Media.FontFamily;
using Orientation = System.Windows.Controls.Orientation;
using Panel = System.Windows.Controls.Panel;
using TextBox = System.Windows.Controls.TextBox;

namespace RustToolkit.Desktop.Views;

public partial class GeneticsPage : System.Windows.Controls.UserControl
{
    private static readonly Dictionary<char, Color> GeneColors = new()
    {
        ['G'] = Color.FromRgb(61, 176, 98),
        ['Y'] = Color.FromRgb(224, 160, 48),
        ['H'] = Color.FromRgb(72, 128, 214),
        ['W'] = Color.FromRgb(196, 82, 74),
        ['X'] = Color.FromRgb(92, 84, 76),
    };

    private readonly GenomeBankStore _bank = new();
    private readonly List<string> _plants = ["GGYYHX", "YGYGWY"];
    private bool _editing;

    public GeneticsPage()
    {
        InitializeComponent();
        Refresh();
    }

    private void AddPlant_Click(object sender, RoutedEventArgs e)
    {
        _plants.Add("GYHWXG");
        Refresh();
    }

    private void Bank_Click(object sender, RoutedEventArgs e)
    {
        var parents = GeneticsCalculator.PlantsNeeded(Genomes());
        var result = GeneticsCalculator.ExpectedGenome(Genomes());
        _bank.Save(BankNameBox.Text, parents, result);
        BankNameBox.Text = string.Empty;
        Refresh();
    }

    private IReadOnlyList<string> Genomes() =>
        _plants.Where(plant => plant.Length == 6).Select(GeneticsCalculator.Normalize).ToList();

    private void TargetBox_TextChanged(object sender, TextChangedEventArgs e)
    {
        if (_editing || ChanceText is null)
        {
            return;
        }

        var cleaned = CleanGenes(TargetBox.Text);
        if (TargetBox.Text != cleaned)
        {
            var caret = TargetBox.CaretIndex;
            _editing = true;
            TargetBox.Text = cleaned;
            TargetBox.CaretIndex = Math.Min(caret, cleaned.Length);
            _editing = false;
        }

        RefreshResults();
    }

    private void Refresh()
    {
        DrawPlants();
        RefreshResults();
        DrawBank();
    }

    private void RefreshResults()
    {
        DrawShares();
        DrawGenes(ExpectedHost, GeneticsCalculator.ExpectedGenome(Genomes()).ToCharArray(), null);
        var target = TargetBox.Text.Length == 6 ? TargetBox.Text : "GGYYYY";
        ChanceText.Text = GeneticsCalculator.FormatChance(GeneticsCalculator.TargetChance(Genomes(), target));
    }

    private void DrawPlants()
    {
        PlantHost.Children.Clear();
        for (var plantIndex = 0; plantIndex < _plants.Count; plantIndex++)
        {
            var index = plantIndex;
            var row = new DockPanel { Margin = new Thickness(0, 0, 0, 8) };
            var remove = new Button { Content = "Remove", Width = 88, Margin = new Thickness(8, 0, 0, 0) };
            remove.Click += (_, _) =>
            {
                _plants.RemoveAt(index);
                Refresh();
            };
            DockPanel.SetDock(remove, Dock.Right);
            row.Children.Add(remove);

            var card = new Border
            {
                Background = (Brush)FindResource("PanelBackground"),
                BorderBrush = (Brush)FindResource("PanelBorderBrush"),
                BorderThickness = new Thickness(1),
                CornerRadius = new CornerRadius(12),
                Padding = new Thickness(10, 8, 10, 8),
            };
            var genes = new StackPanel { Orientation = Orientation.Horizontal };
            var box = new TextBox
            {
                Text = _plants[index],
                MaxLength = 6,
                Width = 140,
                FontFamily = new FontFamily("Consolas"),
                FontSize = 18,
                VerticalContentAlignment = VerticalAlignment.Center,
            };
            box.PreviewTextInput += (_, args) =>
            {
                args.Handled = args.Text.Any(character => !GeneticsCalculator.GeneOrder.Contains(char.ToUpperInvariant(character)));
            };
            box.TextChanged += (_, _) =>
            {
                if (_editing)
                {
                    return;
                }

                var cleaned = CleanGenes(box.Text);
                if (box.Text != cleaned)
                {
                    var caret = box.CaretIndex;
                    _editing = true;
                    box.Text = cleaned;
                    box.CaretIndex = Math.Min(caret, cleaned.Length);
                    _editing = false;
                }

                _plants[index] = cleaned;
                RefreshResults();
            };
            genes.Children.Add(box);

            var number = new TextBlock
            {
                Text = (index + 1).ToString(),
                Width = 22,
                VerticalAlignment = VerticalAlignment.Center,
                Foreground = (Brush)FindResource("MutedBrush"),
            };
            var inner = new StackPanel { Orientation = Orientation.Horizontal };
            inner.Children.Add(number);
            inner.Children.Add(genes);
            card.Child = inner;
            row.Children.Add(card);
            PlantHost.Children.Add(row);
        }
    }

    private void DrawShares()
    {
        ShareHost.Children.Clear();
        var shares = GeneticsCalculator.SlotShares(Genomes());
        for (var slot = 0; slot < shares.Count; slot++)
        {
            var line = new StackPanel { Orientation = Orientation.Horizontal, Margin = new Thickness(0, 0, 0, 6) };
            line.Children.Add(new TextBlock
            {
                Text = (slot + 1).ToString(),
                Width = 16,
                VerticalAlignment = VerticalAlignment.Center,
                Foreground = (Brush)FindResource("MutedBrush"),
            });
            foreach (var share in shares[slot])
            {
                var bar = new Border
                {
                    Width = Math.Max(28, share.Share * 150),
                    Height = 22,
                    CornerRadius = new CornerRadius(6),
                    Background = new SolidColorBrush(GeneColors[share.Gene]),
                    Margin = new Thickness(4, 0, 0, 0),
                    ToolTip = $"{share.Gene} {share.Share:0%}",
                };
                bar.Child = new TextBlock
                {
                    Text = share.Gene.ToString(),
                    HorizontalAlignment = System.Windows.HorizontalAlignment.Center,
                    VerticalAlignment = VerticalAlignment.Center,
                    FontWeight = FontWeights.SemiBold,
                    Foreground = Brushes.White,
                };
                line.Children.Add(bar);
            }

            ShareHost.Children.Add(line);
        }
    }

    private void DrawGenes(Panel host, char[] genes, Action<int>? onClick)
    {
        host.Children.Clear();
        for (var slot = 0; slot < genes.Length; slot++)
        {
            var button = GeneButton(genes[slot]);
            if (onClick is null)
            {
                button.IsHitTestVisible = false;
            }
            else
            {
                var index = slot;
                button.Click += (_, _) => onClick(index);
            }

            host.Children.Add(button);
        }
    }

    private void DrawBank()
    {
        BankHost.Children.Clear();
        foreach (var saved in _bank.Load())
        {
            var row = new DockPanel { Margin = new Thickness(0, 0, 0, 8) };
            var actions = new StackPanel { Orientation = Orientation.Horizontal };
            var load = new Button { Content = "Load", Margin = new Thickness(0, 0, 6, 0) };
            var genes = saved.Output;
            load.Click += (_, _) =>
            {
                _plants.Clear();
                _plants.AddRange(saved.BreedingPlants);
                _editing = true;
                TargetBox.Text = saved.Output;
                _editing = false;
                Refresh();
            };
            var delete = new Button { Content = "Delete" };
            var id = saved.Id;
            delete.Click += (_, _) =>
            {
                _bank.Delete(id);
                Refresh();
            };
            actions.Children.Add(load);
            actions.Children.Add(delete);
            DockPanel.SetDock(actions, Dock.Right);
            row.Children.Add(actions);
            row.Children.Add(new TextBlock
            {
                Text = $"{saved.Name}   {string.Join(" + ", saved.BreedingPlants)}  →  {saved.Output}",
                VerticalAlignment = VerticalAlignment.Center,
                FontFamily = new FontFamily("Consolas"),
            });
            BankHost.Children.Add(row);
        }
    }

    private static string CleanGenes(string text) =>
        new string(text.ToUpperInvariant().Where(character => GeneticsCalculator.GeneOrder.Contains(character)).Take(6).ToArray());

    private static Button GeneButton(char gene)
    {
        return new Button
        {
            Content = gene.ToString(),
            Width = 36,
            Height = 36,
            Padding = new Thickness(0),
            Margin = new Thickness(0, 0, 6, 0),
            FontWeight = FontWeights.Bold,
            Foreground = Brushes.White,
            Background = new SolidColorBrush(GeneColors[gene]),
            BorderThickness = new Thickness(0),
        };
    }
}
