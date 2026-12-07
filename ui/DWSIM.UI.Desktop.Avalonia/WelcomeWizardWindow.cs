//    The welcome screen of the cross-platform interface: the window that draws the wizard of a card.
//    Copyright 2026 Daniel Wagner Oliveira de Medeiros
//
//    This file is part of DWSIM.
//
//    DWSIM is free software: you can redistribute it and/or modify
//    it under the terms of the GNU General Public License as published by
//    the Free Software Foundation, either version 3 of the License, or
//    (at your option) any later version.
//
//    DWSIM is distributed in the hope that it will be useful,
//    but WITHOUT ANY WARRANTY; without even the implied warranty of
//    MERCHANTABILITY or FITNESS FOR A PARTICULAR PURPOSE.  See the
//    GNU General Public License for more details.
//
//    You should have received a copy of the GNU General Public License
//    along with DWSIM.  If not, see <http://www.gnu.org/licenses/>.

using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Globalization;
using System.Linq;
using System.Threading.Tasks;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Controls.Templates;
using Avalonia.Input;
using Avalonia.Layout;
using Avalonia.Media;
using Avalonia.Platform.Storage;
using DWSIM.Interfaces;
using DWSIM.Interfaces.Enums;
using DWSIM.Localization;
using DWSIM.SharedClasses.SystemsOfUnits;
using DWSIM.UI.Shared.Avalonia;

namespace DWSIM.UI.Desktop.Avalonia;

/// <summary>
/// Draws a <see cref="WelcomeWizard"/> with Avalonia controls: the steps on the left, the fields of the current
/// step on the right, and the buttons Cancel, Back and Next (Finish on the last step) at the bottom.
/// </summary>
internal sealed class WelcomeWizardWindow : Window
{
    private readonly WelcomeWizard _wizard;
    private readonly StackPanel _stepRows = new();
    private readonly TextBlock _stepTitle;
    private readonly TextBlock _stepDescription;
    private readonly StackPanel _fieldsHost;
    private readonly ScrollViewer _scroll;
    private readonly TextBlock _error;
    private readonly Button _cancel;
    private readonly Button _back;
    private readonly Button _next;
    private readonly List<FieldView> _views = new();
    private WizardStep? _current;
    private bool _finished;

    /// <summary>Shows the wizard over the owner. Returns True when the user clicked Finish.</summary>
    public static async Task<bool> RunAsync(Window owner, WelcomeWizard wizard)
    {
        var w = new WelcomeWizardWindow(wizard);
        if (!w.ShowFirstStep()) return false;
        await w.ShowDialog(owner);
        return w._finished;
    }

    internal WelcomeWizardWindow(WelcomeWizard wizard)
    {
        _wizard = wizard;
        Title = wizard.Title;
        Width = S(900);
        Height = S(620);
        MinWidth = S(720);
        MinHeight = S(480);
        WindowStartupLocation = WindowStartupLocation.CenterOwner;
        ShowInTaskbar = false;
        CanResize = true;
        // the icon of the tool that the wizard opens, or the DWSIM icon
        IconHelper.ApplyWindowIcon(this);
        if (wizard.Icon != null)
        {
            try { Icon = new WindowIcon(new System.IO.MemoryStream(wizard.Icon)); }
            catch (Exception) { }
        }
        Dyn(this, BackgroundProperty, "WelcomeContentBackground");

        // the steps on the left
        var wizardTitle = new TextBlock
        {
            Text = wizard.Title,
            FontSize = Px(12),
            FontWeight = FontWeight.SemiBold,
            Foreground = Brushes.White,
            TextWrapping = TextWrapping.Wrap,
            Margin = new Thickness(S(20), S(24), S(20), S(24))
        };
        var sideStack = new StackPanel();
        sideStack.Children.Add(wizardTitle);
        sideStack.Children.Add(_stepRows);
        var sidebar = new Border { Name = "WizardSteps", Width = S(232), Background = Brush("#1E2733"), Child = sideStack };
        DockPanel.SetDock(sidebar, global::Avalonia.Controls.Dock.Left);

        // the bar at the bottom: the message on the left, the buttons on the right
        _error = new TextBlock
        {
            Name = "WizardError",
            FontSize = Px(9.5),
            TextTrimming = TextTrimming.CharacterEllipsis,
            VerticalAlignment = VerticalAlignment.Center,
            Margin = new Thickness(0, 0, S(12), 0)
        };
        Dyn(_error, TextBlock.ForegroundProperty, "WelcomeErrorForeground");
        _cancel = BarButton("WizardCancel", L10n.T("Cancel"), false, 96);
        _cancel.Click += (_, _) => Close();
        _back = BarButton("WizardBack", L10n.T("Back"), false, 96);
        _back.Click += (_, _) => GoBack();
        _next = BarButton("WizardNext", L10n.T("Next"), true, 110);
        _next.Click += (_, _) => GoNext();
        var barGrid = new Grid { ColumnDefinitions = new ColumnDefinitions("*,Auto,Auto,Auto"), Margin = new Thickness(S(28), 0) };
        barGrid.Children.Add(_error);
        AddToColumn(barGrid, _cancel, 1);
        AddToColumn(barGrid, _back, 2);
        AddToColumn(barGrid, _next, 3);
        _back.Margin = _next.Margin = new Thickness(S(10), 0, 0, 0);
        // the line on top of the bar lies over it, so that the buttons and the message are centred in the whole height
        var line = new Border { Height = 1, VerticalAlignment = VerticalAlignment.Top };
        Dyn(line, Border.BackgroundProperty, "WelcomeCardBorder");
        var bottomBar = new Panel { Name = "WizardBar", Height = S(68) };
        bottomBar.Children.Add(barGrid);
        bottomBar.Children.Add(line);
        DockPanel.SetDock(bottomBar, global::Avalonia.Controls.Dock.Bottom);

        // the step: its title, its description and its fields
        _stepTitle = new TextBlock
        {
            FontSize = Px(15),
            FontWeight = FontWeight.SemiBold,
            TextWrapping = TextWrapping.Wrap,
            Margin = new Thickness(S(26), S(22), S(28), 0)
        };
        Dyn(_stepTitle, TextBlock.ForegroundProperty, "WelcomeTitleForeground");
        _stepDescription = new TextBlock
        {
            FontSize = Px(9.5),
            TextWrapping = TextWrapping.Wrap,
            Margin = new Thickness(S(28), S(4), S(28), 0)
        };
        Dyn(_stepDescription, TextBlock.ForegroundProperty, "WelcomeSubtitleForeground");
        _fieldsHost = new StackPanel { Spacing = S(20), Margin = new Thickness(S(28), 0, S(28), S(16)) };
        _scroll = new ScrollViewer
        {
            Content = _fieldsHost,
            HorizontalScrollBarVisibility = global::Avalonia.Controls.Primitives.ScrollBarVisibility.Disabled,
            Margin = new Thickness(0, S(18), 0, 0)
        };
        var content = new Grid { RowDefinitions = new RowDefinitions("Auto,Auto,*") };
        content.Children.Add(_stepTitle);
        Grid.SetRow(_stepDescription, 1);
        content.Children.Add(_stepDescription);
        Grid.SetRow(_scroll, 2);
        content.Children.Add(_scroll);

        var root = new DockPanel();
        root.Children.Add(sidebar);
        root.Children.Add(bottomBar);
        root.Children.Add(content);
        // the handler translated the texts of the wizard already, and the names of files must stay as they are
        UiTranslator.SetNoTranslate(root, true);
        Content = root;
    }

    // -------------------------------------------------------------------------
    // Steps
    // -------------------------------------------------------------------------

    private List<WizardStep> VisibleSteps() => _wizard.Steps.Where(st => st.Visible()).ToList();

    /// <summary>Shows the first visible step. Returns false when the wizard doesn't have any visible step.</summary>
    internal bool ShowFirstStep()
    {
        var first = VisibleSteps().FirstOrDefault();
        if (first == null) return false;
        ShowStep(first);
        return true;
    }

    protected override void OnOpened(EventArgs e)
    {
        base.OnOpened(e);
        _views.FirstOrDefault(v => v.Field.Visible())?.FocusFirst();
    }

    protected override void OnKeyDown(KeyEventArgs e)
    {
        base.OnKeyDown(e);
        // an open drop-down handles Esc first, and then it only closes the list
        if (!e.Handled && e.Key == Key.Escape)
        {
            e.Handled = true;
            Close();
        }
    }

    private void ShowStep(WizardStep st)
    {
        _current = st;
        st.Entering?.Invoke();
        _views.Clear();
        _fieldsHost.Children.Clear();
        foreach (var f in st.Fields)
        {
            var v = FieldView.Create(f, this);
            if (v == null) continue;
            _views.Add(v);
            _fieldsHost.Children.Add(v.Root);
        }
        _stepTitle.Text = st.Title;
        _stepDescription.Text = st.Description;
        _stepDescription.IsVisible = !string.IsNullOrEmpty(st.Description);
        _error.Text = "";
        UpdateVisibility();
        UpdateButtons();
        BuildStepList();
        _scroll.Offset = default;
        if (IsVisible) _views.FirstOrDefault(v => v.Field.Visible())?.FocusFirst();
    }

    private void UpdateVisibility()
    {
        foreach (var v in _views) v.Root.IsVisible = v.Field.Visible();
    }

    private void UpdateButtons()
    {
        var steps = VisibleSteps();
        var i = steps.IndexOf(_current!);
        _back.IsEnabled = i > 0;
        _next.Content = i == steps.Count - 1 ? L10n.T("Finish") : L10n.T("Next");
    }

    private void GoBack()
    {
        var steps = VisibleSteps();
        var i = steps.IndexOf(_current!);
        if (i > 0) ShowStep(steps[i - 1]);
    }

    private void GoNext()
    {
        if (_current == null) return;
        var msg = _current.Check();
        if (msg != null)
        {
            _error.Text = msg;
            return;
        }
        var steps = VisibleSteps();
        var i = steps.IndexOf(_current);
        if (i < steps.Count - 1)
        {
            ShowStep(steps[i + 1]);
            return;
        }
        var cursor = Cursor;
        try
        {
            Cursor = new Cursor(StandardCursorType.Wait);
            msg = _wizard.Finishing?.Invoke();
        }
        catch (Exception ex)
        {
            msg = ex.Message;
        }
        finally
        {
            Cursor = cursor;
        }
        if (msg != null)
        {
            _error.Text = msg;
            return;
        }
        _finished = true;
        Close();
    }

    /// <summary>A field changed: the visibility of the fields and of the steps may change with it.</summary>
    private void FieldChanged(WizardField f)
    {
        f.RaiseChanged();
        _error.Text = "";
        foreach (var v in _views) v.Refresh();
        UpdateVisibility();
        UpdateButtons();
        BuildStepList();
    }

    /// <summary>The steps on the left: one row per visible step, with its number, or a check mark once it is done.</summary>
    private void BuildStepList()
    {
        _stepRows.Children.Clear();
        var steps = VisibleSteps();
        var ci = steps.IndexOf(_current!);
        for (int i = 0; i < steps.Count; i++)
        {
            var done = i < ci;
            var current = i == ci;
            Control mark;
            if (done)
            {
                // the check mark is drawn on the 24 x 24 grid of the circle, scaled with the interface
                mark = new global::Avalonia.Controls.Shapes.Path
                {
                    Data = Geometry.Parse(FormattableString.Invariant($"M{S(7)},{S(12)} L{S(10.5)},{S(15.5)} L{S(17)},{S(9)}")),
                    Stroke = Brushes.White,
                    StrokeThickness = S(1.8),
                    StrokeLineCap = PenLineCap.Round,
                    StrokeJoin = PenLineJoin.Round,
                    Width = S(24),
                    Height = S(24),
                    Stretch = Stretch.None
                };
            }
            else
            {
                mark = new TextBlock
                {
                    Text = (i + 1).ToString(CultureInfo.CurrentCulture),
                    FontSize = Px(8.5),
                    FontWeight = FontWeight.SemiBold,
                    Foreground = current ? Brushes.White : Brush("#9AA5B4"),
                    HorizontalAlignment = HorizontalAlignment.Center,
                    VerticalAlignment = VerticalAlignment.Center
                };
            }
            var circle = new Border
            {
                Width = S(24),
                Height = S(24),
                CornerRadius = new CornerRadius(S(12)),
                BorderThickness = new Thickness(done ? 0 : S(1.4)),
                BorderBrush = current ? Brush("#3B82F6") : Brush("#9AA5B4"),
                Background = done ? Brush("#3B82F6") : Brushes.Transparent,
                VerticalAlignment = VerticalAlignment.Center,
                Child = mark
            };
            var title = new TextBlock
            {
                Text = steps[i].Title,
                FontSize = Px(9.5),
                FontWeight = current ? FontWeight.SemiBold : FontWeight.Normal,
                Foreground = i <= ci ? Brushes.White : Brush("#D6DCE4"),
                TextTrimming = TextTrimming.CharacterEllipsis,
                VerticalAlignment = VerticalAlignment.Center,
                Margin = new Thickness(S(12), 0, 0, 0)
            };
            var grid = new Grid { ColumnDefinitions = new ColumnDefinitions("Auto,*") };
            grid.Children.Add(circle);
            AddToColumn(grid, title, 1);
            _stepRows.Children.Add(new Border
            {
                Height = S(40),
                Padding = new Thickness(S(17), 0, S(8), 0),
                BorderThickness = new Thickness(S(3), 0, 0, 0),
                BorderBrush = current ? Brush("#3B82F6") : Brushes.Transparent,
                Background = current ? Brush("#2B3746") : Brushes.Transparent,
                Child = grid
            });
        }
    }

    // -------------------------------------------------------------------------
    // Helpers
    // -------------------------------------------------------------------------

    /// <summary>A font size in points, as the welcome screen gives it, in pixels that follow the scaling of the interface.</summary>
    private static double Px(double points) => UiScale.Font(points * 4.0 / 3.0);

    private static double S(double size) => UiScale.Size(size);

    /// <summary>The width of a text in the font of the table cells.</summary>
    private static double TextWidth(string text) => CellText(text, double.PositiveInfinity).Width;

    /// <summary>The text in the font of the table cells, wrapped at a width (a TextBlock outside the window measures nothing).</summary>
    private static FormattedText CellText(string text, double maxWidth)
    {
        var font = Application.Current?.FindResource("ContentControlThemeFontFamily") as FontFamily ?? FontFamily.Default;
        var formatted = new FormattedText(text ?? "", System.Globalization.CultureInfo.CurrentCulture, FlowDirection.LeftToRight, new Typeface(font), Px(9.5), Brushes.Black);
        if (!double.IsInfinity(maxWidth)) formatted.MaxTextWidth = maxWidth;
        return formatted;
    }

    private static IBrush Brush(string hex) => new SolidColorBrush(Color.Parse(hex));

    /// <summary>Binds a property to a brush of the theme, so that it follows the light or dark variant.</summary>
    private static void Dyn(Control control, AvaloniaProperty property, string key) =>
        control[!property] = control.GetResourceObservable(key).ToBinding();

    private static void AddToColumn(Grid grid, Control c, int column)
    {
        Grid.SetColumn(c, column);
        grid.Children.Add(c);
    }

    private static Button BarButton(string name, string text, bool accent, double minWidth)
    {
        var b = new Button
        {
            Name = name,
            Content = text,
            MinWidth = S(minWidth),
            Height = S(34),
            Padding = new Thickness(S(16), 0),
            HorizontalContentAlignment = HorizontalAlignment.Center,
            VerticalContentAlignment = VerticalAlignment.Center,
            VerticalAlignment = VerticalAlignment.Center
        };
        // the accent button is the one the welcome screen uses for Open in its details panel
        b.Classes.Add(accent ? "detailsOpen" : "dialog");
        return b;
    }

    private static Button LinkButton(string text, double fontSize)
    {
        var b = new Button { Content = text, FontSize = fontSize, Cursor = new Cursor(StandardCursorType.Hand) };
        b.Classes.Add("link");
        Dyn(b, Button.ForegroundProperty, "WelcomeLinkForeground");
        return b;
    }

    /// <summary>Converts a value from SI to a unit; an empty unit keeps it.</summary>
    private static double FromSI(string unit, double v) =>
        string.IsNullOrEmpty(unit) || double.IsNaN(v) ? v : Converter.ConvertFromSI(unit, v);

    private static double ToSI(string unit, double v) =>
        string.IsNullOrEmpty(unit) || double.IsNaN(v) ? v : Converter.ConvertToSI(unit, v);

    private static List<string> Units(UnitOfMeasure kind)
    {
        if (kind == UnitOfMeasure.none) return new List<string>();
        try { return new DWSIM.SharedClasses.SystemsOfUnits.Units().GetUnitSet(kind); }
        catch { return new List<string>(); }
    }

    private static string DefaultUnit(UnitOfMeasure kind, string preferred)
    {
        if (kind == UnitOfMeasure.none) return "";
        if (!string.IsNullOrEmpty(preferred)) return preferred;
        return new SI().GetCurrentUnits(kind);
    }

    private static string Format(double v) => double.IsNaN(v) ? "" : v.ToString("G6", CultureInfo.CurrentCulture);

    private static double Parse(string? text)
    {
        if (double.TryParse(text, NumberStyles.Float, CultureInfo.CurrentCulture, out var v)) return v;
        if (double.TryParse(text, NumberStyles.Float, CultureInfo.InvariantCulture, out v)) return v;
        return double.NaN;
    }

    /// <summary>The glyphs of the options of the tiles, on a 24 x 24 grid, by the icon names of the welcome screen.</summary>
    private static string Glyph(string? icon) => icon switch
    {
        "active-sim" => "M2,3.5 L22,3.5 L22,20.5 L2,20.5 Z M2,7.5 L22,7.5 M5.5,11.5 L9.5,11.5 L9.5,15.5 L5.5,15.5 Z M14.5,11.5 L18.5,11.5 L18.5,15.5 L14.5,15.5 Z M9.5,13.5 L14.5,13.5",
        "open-sim" or "folder" => "M2,19.5 L2,4.5 L9,4.5 L11.5,7.5 L22,7.5 L22,19.5 Z",
        "new-simulation" => "M12,4 L12,20 M4,12 L20,12",
        "examples" => AvaloniaWelcomeHandlers.Glyph.Examples,
        "solid" => AvaloniaWelcomeHandlers.Glyph.Solid,
        "regression" => AvaloniaWelcomeHandlers.Glyph.Chart,
        "home" => "M3,11 L12,3 L21,11 M5,9 L5,21 L19,21 L19,9",
        "recent" => "M12,3 A9,9 0 1 1 11.99,3 Z M12,7 L12,12 L15.5,14",
        "learn" => "M3,5 C6,4 9,4 12,6 C15,4 18,4 21,5 L21,19 C18,18 15,18 12,20 C9,18 6,18 3,19 Z M12,6 L12,20",
        _ => "M15,2 L5,2 L5,22 L19,22 L19,6 Z M15,2 L15,6 L19,6"
    };

    /// <summary>
    /// Gives its child the width it is offered, up to <see cref="Cap"/>, on the left: a box that fills the step
    /// but doesn't grow wider than a line of text should be.
    /// </summary>
    private sealed class CappedWidth : Decorator
    {
        public double Cap { get; set; } = double.PositiveInfinity;

        protected override Size MeasureOverride(Size availableSize)
        {
            var w = Math.Min(availableSize.Width, Cap);
            if (Child == null) return default;
            Child.Measure(new Size(w, availableSize.Height));
            return new Size(double.IsInfinity(w) ? Child.DesiredSize.Width : w, Child.DesiredSize.Height);
        }

        protected override Size ArrangeOverride(Size finalSize)
        {
            var w = Math.Min(finalSize.Width, Cap);
            Child?.Arrange(new Rect(0, 0, w, finalSize.Height));
            return finalSize;
        }
    }

    // -------------------------------------------------------------------------
    // Field views
    // -------------------------------------------------------------------------

    /// <summary>The controls of one field: its label above, its body, and its help text below.</summary>
    private abstract class FieldView
    {
        public readonly WizardField Field;
        protected readonly WelcomeWizardWindow Owner;
        public readonly StackPanel Root = new();

        protected FieldView(WizardField f, WelcomeWizardWindow owner)
        {
            Field = f;
            Owner = owner;
        }

        /// <summary>Puts the label, the body and the help text in the root. The views call it once their body exists.</summary>
        protected void Build(Control body, bool showLabel = true)
        {
            if (showLabel && !string.IsNullOrEmpty(Field.Label))
            {
                var label = new TextBlock
                {
                    Text = Field.Label,
                    FontSize = Px(9.5),
                    FontWeight = FontWeight.SemiBold,
                    TextWrapping = TextWrapping.Wrap,
                    Margin = new Thickness(0, 0, 0, S(6))
                };
                Dyn(label, TextBlock.ForegroundProperty, "WelcomeTileTitleForeground");
                Root.Children.Add(label);
            }
            Root.Children.Add(body);
            if (!string.IsNullOrEmpty(Field.Help))
            {
                var help = new TextBlock
                {
                    Text = Field.Help,
                    FontSize = Px(8.5),
                    TextWrapping = TextWrapping.Wrap,
                    Margin = new Thickness(0, S(4), 0, 0)
                };
                Dyn(help, TextBlock.ForegroundProperty, "WelcomeMutedForeground");
                Root.Children.Add(help);
            }
        }

        public static FieldView? Create(WizardField f, WelcomeWizardWindow owner) => f switch
        {
            WizardChoiceField c => new ChoiceView(c, owner),
            WizardNumberField n => new NumberView(n, owner),
            WizardTextField t => new TextView(t, owner),
            WizardFileField fi => new FileView(fi, owner),
            WizardCheckField ch => new CheckView(ch, owner),
            WizardInfoField i => new InfoView(i, owner),
            WizardTableField tb => new TableView(tb, owner),
            _ => null
        };

        /// <summary>Updates the controls after a field of the step changed.</summary>
        public virtual void Refresh() { }

        public virtual void FocusFirst() { }

        protected void Changed() => Owner.FieldChanged(Field);
    }

    private sealed class ChoiceView : FieldView
    {
        private readonly WizardChoiceField F;
        private readonly List<OptionTile> _tiles = new();
        private readonly List<RadioButton> _radios = new();
        private readonly ComboBox? _combo;
        private bool _updating;

        public ChoiceView(WizardChoiceField f, WelcomeWizardWindow owner) : base(f, owner)
        {
            F = f;
            switch (f.Style)
            {
                case WizardChoiceStyle.List:
                    _combo = new ComboBox { Width = S(420), HorizontalAlignment = HorizontalAlignment.Left };
                    foreach (var o in f.Options)
                        _combo.Items.Add(new ComboBoxItem { Content = o.Title, IsEnabled = o.Enabled });
                    _combo.SelectedIndex = f.Options.FindIndex(o => o.Value == f.Value);
                    _combo.SelectionChanged += (_, _) =>
                    {
                        if (_updating) return;
                        if (_combo.SelectedIndex >= 0) F.Value = F.Options[_combo.SelectedIndex].Value;
                        Changed();
                    };
                    Build(_combo);
                    break;
                case WizardChoiceStyle.Inline:
                    // the radio buttons of one field share a group, so that they don't exclude the radio buttons of the other fields
                    var group = "wizard-" + Guid.NewGuid().ToString("N");
                    var row = new StackPanel { Orientation = Orientation.Horizontal, Spacing = S(20) };
                    foreach (var o in f.Options)
                    {
                        var opt = o;
                        var rb = new RadioButton
                        {
                            Content = o.Title,
                            GroupName = group,
                            IsEnabled = o.Enabled,
                            IsChecked = o.Value == f.Value,
                            VerticalAlignment = VerticalAlignment.Center
                        };
                        rb.IsCheckedChanged += (_, _) =>
                        {
                            if (_updating || rb.IsChecked != true) return;
                            F.Value = opt.Value;
                            Changed();
                        };
                        _radios.Add(rb);
                        row.Children.Add(rb);
                    }
                    Build(row);
                    break;
                default:
                    var list = new StackPanel { Spacing = S(8) };
                    foreach (var o in f.Options)
                    {
                        var opt = o;
                        var tile = new OptionTile(o);
                        tile.Clicked += () =>
                        {
                            F.Value = opt.Value;
                            Changed();
                        };
                        _tiles.Add(tile);
                        list.Children.Add(tile);
                    }
                    Build(list);
                    Refresh();
                    break;
            }
        }

        public override void Refresh()
        {
            // the handler may change the state of the options from another field
            _updating = true;
            for (int i = 0; i < Math.Min(_tiles.Count, F.Options.Count); i++)
                _tiles[i].Update(F.Options[i], F.Options[i].Value == F.Value);
            for (int i = 0; i < Math.Min(_radios.Count, F.Options.Count); i++)
            {
                _radios[i].IsEnabled = F.Options[i].Enabled;
                _radios[i].IsChecked = F.Options[i].Value == F.Value;
            }
            if (_combo != null)
            {
                for (int i = 0; i < Math.Min(_combo.ItemCount, F.Options.Count); i++)
                    if (_combo.Items[i] is ComboBoxItem item) item.IsEnabled = F.Options[i].Enabled;
                _combo.SelectedIndex = F.Options.FindIndex(o => o.Value == F.Value);
            }
            _updating = false;
        }

        public override void FocusFirst() => _combo?.Focus();
    }

    /// <summary>An option of a choice drawn as a tile: an icon in a circle, the title, and the description (or why the option is disabled).</summary>
    private sealed class OptionTile : Border
    {
        private readonly Border _circle;
        private readonly global::Avalonia.Controls.Shapes.Path _icon;
        private readonly TextBlock _title;
        private readonly TextBlock _description;
        private bool _enabled = true;
        private bool _selected;
        private bool _hot;

        public event Action? Clicked;

        public OptionTile(WizardOption o)
        {
            _icon = new global::Avalonia.Controls.Shapes.Path
            {
                Data = Geometry.Parse(Glyph(o.Icon)),
                StrokeThickness = S(1.8),
                StrokeLineCap = PenLineCap.Round,
                StrokeJoin = PenLineJoin.Round,
                Width = S(24),
                Height = S(24),
                Stretch = Stretch.Uniform,
                HorizontalAlignment = HorizontalAlignment.Center,
                VerticalAlignment = VerticalAlignment.Center
            };
            _circle = new Border
            {
                Width = S(44),
                Height = S(44),
                CornerRadius = new CornerRadius(S(22)),
                VerticalAlignment = VerticalAlignment.Center,
                Child = _icon
            };
            _title = new TextBlock { Text = o.Title, FontSize = Px(10.5), FontWeight = FontWeight.SemiBold, TextTrimming = TextTrimming.CharacterEllipsis };
            _description = new TextBlock { FontSize = Px(9), TextWrapping = TextWrapping.Wrap, TextTrimming = TextTrimming.CharacterEllipsis, MaxLines = 2 };
            Dyn(_description, TextBlock.ForegroundProperty, "WelcomeMutedForeground");
            var texts = new StackPanel { Spacing = S(3), VerticalAlignment = VerticalAlignment.Center, Margin = new Thickness(S(14), 0, 0, 0) };
            texts.Children.Add(_title);
            texts.Children.Add(_description);
            var grid = new Grid { ColumnDefinitions = new ColumnDefinitions("Auto,*") };
            grid.Children.Add(_circle);
            AddToColumn(grid, texts, 1);

            CornerRadius = new CornerRadius(S(8));
            BorderThickness = new Thickness(1);
            Padding = new Thickness(S(16), 0, S(12), 0);
            Child = grid;
            Height = S(string.IsNullOrEmpty(o.Enabled ? o.Description : o.DisabledReason) ? 56 : 72);

            PointerEntered += (_, _) => { _hot = true; Paint(); };
            PointerExited += (_, _) => { _hot = false; Paint(); };
            PointerReleased += (_, e) =>
            {
                if (e.InitialPressMouseButton == MouseButton.Left && _enabled) Clicked?.Invoke();
            };
            Update(o, false);
        }

        public void Update(WizardOption o, bool selected)
        {
            _enabled = o.Enabled;
            _selected = selected;
            _description.Text = o.Enabled ? o.Description : o.DisabledReason;
            _description.IsVisible = !string.IsNullOrEmpty(_description.Text);
            Cursor = _enabled ? new Cursor(StandardCursorType.Hand) : Cursor.Default;
            Paint();
        }

        private void Paint()
        {
            if (_selected)
            {
                Dyn(this, BackgroundProperty, "WelcomeSelectedBackground");
                Dyn(this, BorderBrushProperty, "WelcomeCardHoverBorder");
                // a ring outside the border makes it look thicker without moving the content
                BoxShadow = new BoxShadows(new BoxShadow { Spread = S(1), Color = Color.Parse("#3B82F6") });
            }
            else
            {
                Dyn(this, BackgroundProperty, "WelcomeCardBackground");
                Dyn(this, BorderBrushProperty, _hot && _enabled ? "WelcomeCardHoverBorder" : "WelcomeCardBorder");
                BoxShadow = default;
            }
            Dyn(_circle, BackgroundProperty, _enabled ? "WelcomeIconCircle" : "WelcomeThumbBackground");
            if (_enabled) Dyn(_icon, global::Avalonia.Controls.Shapes.Shape.StrokeProperty, "WelcomeAccent");
            else Dyn(_icon, global::Avalonia.Controls.Shapes.Shape.StrokeProperty, "WelcomeThumbForeground");
            Dyn(_title, TextBlock.ForegroundProperty, _enabled ? "WelcomeTitleForeground" : "WelcomeMutedForeground");
        }
    }

    private sealed class NumberView : FieldView
    {
        private readonly TextBox _box;
        private readonly ComboBox? _units;
        private string _unit;
        private bool _updating;

        public NumberView(WizardNumberField f, WelcomeWizardWindow owner) : base(f, owner)
        {
            _unit = DefaultUnit(f.Unit, f.DisplayUnit);
            _box = new TextBox
            {
                Name = "WizardNumber",
                Width = S(140),
                TextAlignment = TextAlignment.Right,
                Text = Format(FromSI(_unit, f.Value)),
                VerticalAlignment = VerticalAlignment.Center
            };
            _box.TextChanged += (_, _) =>
            {
                if (_updating) return;
                f.Value = ToSI(_unit, Parse(_box.Text));
                Changed();
            };
            var row = new StackPanel { Orientation = Orientation.Horizontal, Spacing = S(8) };
            row.Children.Add(_box);
            var set = Units(f.Unit);
            if (set.Count > 0)
            {
                if (!set.Contains(_unit)) set.Insert(0, _unit);
                _units = new ComboBox { Name = "WizardUnits", Width = S(110), ItemsSource = set, SelectedItem = _unit, VerticalAlignment = VerticalAlignment.Center };
                _units.SelectionChanged += (_, _) =>
                {
                    if (_units.SelectedItem is not string u) return;
                    _unit = u;
                    _updating = true;
                    _box.Text = Format(FromSI(_unit, f.Value));
                    _updating = false;
                };
                row.Children.Add(_units);
            }
            Build(row);
        }

        public override void FocusFirst() => _box.Focus();
    }

    private sealed class TextView : FieldView
    {
        private readonly TextBox _box;

        public TextView(WizardTextField f, WelcomeWizardWindow owner) : base(f, owner)
        {
            _box = new TextBox
            {
                Text = f.Value,
                Watermark = f.Placeholder,
                AcceptsReturn = f.Multiline,
                TextWrapping = f.Multiline ? TextWrapping.Wrap : TextWrapping.NoWrap
            };
            if (f.Multiline)
            {
                _box.Height = S(120);
                _box.VerticalContentAlignment = VerticalAlignment.Top;
                ScrollViewer.SetVerticalScrollBarVisibility(_box, global::Avalonia.Controls.Primitives.ScrollBarVisibility.Auto);
            }
            _box.TextChanged += (_, _) =>
            {
                f.Value = _box.Text ?? "";
                Changed();
            };
            var body = new StackPanel();
            body.Children.Add(new CappedWidth { Cap = S(640), Child = _box });
            if (f.Examples.Count > 0)
            {
                var examples = new StackPanel { Spacing = S(6), Margin = new Thickness(0, S(10), 0, 0) };
                foreach (var ex in f.Examples)
                {
                    var sample = ex;
                    var link = LinkButton(L10n.T("“{0}”", ex), Px(9.5));
                    link.Click += (_, _) => _box.Text = sample;
                    examples.Children.Add(link);
                }
                body.Children.Add(examples);
            }
            Build(body);
        }

        public override void FocusFirst() => _box.Focus();
    }

    private sealed class FileView : FieldView
    {
        private readonly WizardFileField F;
        private readonly TextBox _box;

        public FileView(WizardFileField f, WelcomeWizardWindow owner) : base(f, owner)
        {
            F = f;
            _box = new TextBox { Name = "WizardFile", Text = f.Value, VerticalAlignment = VerticalAlignment.Center };
            _box.TextChanged += (_, _) =>
            {
                f.Value = _box.Text ?? "";
                Changed();
            };
            var browse = new Button
            {
                Name = "WizardBrowse",
                Content = L10n.T("Browse..."),
                MinWidth = S(96),
                HorizontalContentAlignment = HorizontalAlignment.Center,
                VerticalAlignment = VerticalAlignment.Center,
                Margin = new Thickness(S(8), 0, 0, 0)
            };
            browse.Classes.Add("dialog");
            browse.Click += async (_, _) => await PickAsync();
            var row = new Grid { ColumnDefinitions = new ColumnDefinitions("*,Auto") };
            row.Children.Add(_box);
            AddToColumn(row, browse, 1);
            Build(new CappedWidth { Cap = S(640), Child = row });
        }

        private async Task PickAsync()
        {
            var type = new FilePickerFileType(string.IsNullOrEmpty(F.FilterName) ? L10n.T("All Files") : F.FilterName)
            {
                Patterns = F.Patterns.Count > 0 ? F.Patterns.ToArray() : new[] { "*.*" }
            };
            string? path = null;
            if (F.Save)
            {
                var ext = F.Patterns.FirstOrDefault()?.TrimStart('*', '.');
                var file = await Owner.StorageProvider.SaveFilePickerAsync(new FilePickerSaveOptions
                {
                    Title = F.Label,
                    FileTypeChoices = new[] { type },
                    DefaultExtension = string.IsNullOrEmpty(ext) || ext.Contains('*') ? null : ext,
                    ShowOverwritePrompt = true
                });
                path = file?.Path.LocalPath;
            }
            else
            {
                var files = await Owner.StorageProvider.OpenFilePickerAsync(new FilePickerOpenOptions
                {
                    Title = F.Label,
                    AllowMultiple = false,
                    FileTypeFilter = new[] { type, FilePickerFileTypes.All }
                });
                if (files.Count > 0) path = files[0].Path.LocalPath;
            }
            if (!string.IsNullOrEmpty(path)) _box.Text = path;
        }

        public override void FocusFirst() => _box.Focus();
    }

    private sealed class CheckView : FieldView
    {
        private readonly CheckBox _box;

        public CheckView(WizardCheckField f, WelcomeWizardWindow owner) : base(f, owner)
        {
            _box = new CheckBox { Content = f.Label, IsChecked = f.Value };
            _box.IsCheckedChanged += (_, _) =>
            {
                f.Value = _box.IsChecked == true;
                Changed();
            };
            Build(_box, showLabel: false);
        }

        public override void FocusFirst() => _box.Focus();
    }

    private sealed class InfoView : FieldView
    {
        private readonly WizardInfoField F;
        private readonly TextBlock _text;

        public InfoView(WizardInfoField f, WelcomeWizardWindow owner) : base(f, owner)
        {
            F = f;
            _text = new TextBlock { FontSize = Px(9.5), TextWrapping = TextWrapping.Wrap, LineHeight = Px(9.5) * 1.4 };
            Dyn(_text, TextBlock.ForegroundProperty, f.IsWarning ? "WelcomeWarningForeground" : "WelcomeTextForeground");
            Build(_text);
            Refresh();
        }

        public override void Refresh()
        {
            string value;
            try { value = F.Content?.Invoke() ?? ""; }
            catch (Exception ex) { value = ex.Message; }
            _text.Text = value;
        }
    }

    /// <summary>The cells of one row of a table, as the user sees them (numbers in the unit of their column).</summary>
    private sealed class TableRow
    {
        public TableRow(string[] cells) { Cells = cells; }
        public string[] Cells { get; }
    }

    private sealed class TableView : FieldView
    {
        private readonly WizardTableField F;
        private readonly DataGrid _grid;
        private readonly ObservableCollection<TableRow> _rows = new();
        private readonly List<string> _units = new();
        private readonly List<double> _minWidths = new();
        private readonly List<double> _weights = new();
        private readonly List<TextBlock> _headers = new();
        private double _fittedWidth = -1, _headerHeight;

        public TableView(WizardTableField f, WelcomeWizardWindow owner) : base(f, owner)
        {
            F = f;
            _grid = new DataGrid
            {
                Name = "WizardTable",
                ItemsSource = _rows,
                AutoGenerateColumns = false,
                HeadersVisibility = DataGridHeadersVisibility.Column,
                GridLinesVisibility = DataGridGridLinesVisibility.All,
                CanUserSortColumns = false,
                CanUserReorderColumns = false,
                CanUserResizeColumns = true,
                SelectionMode = DataGridSelectionMode.Single,
                RowHeight = S(32),
                BorderThickness = new Thickness(1)
            };
            Dyn(_grid, DataGrid.BorderBrushProperty, "WelcomeCardBorder");
            Dyn(_grid, DataGrid.BackgroundProperty, "WelcomeCardBackground");
            for (int i = 0; i < f.Columns.Count; i++)
            {
                var c = f.Columns[i];
                var unit = DefaultUnit(c.Unit, c.DisplayUnit);
                _units.Add(unit);
                var index = i;
                var header = string.IsNullOrEmpty(unit) ? c.Title : L10n.T("{0} ({1})", c.Title, unit);
                // a column is never narrower than the longest word of its title, its longest choice or its longest
                // text, so the title wraps between words, and the grid scrolls sideways when the columns don't fit
                double widest = S(72);
                foreach (var word in header.Split(new[] { ' ' }, StringSplitOptions.RemoveEmptyEntries))
                    widest = Math.Max(widest, TextWidth(word) + S(44));
                if (c.Kind == WizardColumnKind.Choice)
                    foreach (var choice in c.Choices) widest = Math.Max(widest, TextWidth(choice) + S(64));
                else if (c.Kind == WizardColumnKind.Text)
                    foreach (var r in f.Rows)
                        if (r != null && i < r.Length && r[i] != null) widest = Math.Max(widest, TextWidth(r[i].ToString() ?? "") + S(40));
                // a word joiner after each slash keeps a unit such as kg/h on one line
                var title = new TextBlock { Text = header.Replace("/", "/⁠"), TextWrapping = TextWrapping.Wrap, FontSize = Px(9.5) };
                _headers.Add(title);
                _minWidths.Add(widest);
                _weights.Add(c.Weight > 0 ? c.Weight : 1);
                _grid.Columns.Add(new DataGridTemplateColumn
                {
                    Header = title,
                    Width = new DataGridLength(c.Weight > 0 ? c.Weight : 1, DataGridLengthUnitType.Star),
                    // an editor in the cell itself takes the first click, where an edit template takes two
                    CellTemplate = new FuncDataTemplate<TableRow>((row, _) => row == null ? new TextBlock() : Cell(row, index), supportsRecycling: false)
                });
            }
            if (f.CanAddRows)
            {
                _grid.Columns.Add(new DataGridTemplateColumn
                {
                    Width = new DataGridLength(S(40)),
                    CanUserResize = false,
                    CellTemplate = new FuncDataTemplate<TableRow>((row, _) => row == null ? new TextBlock() : RemoveButton(row), supportsRecycling: false)
                });
            }
            foreach (var r in f.Rows) _rows.Add(new TableRow(ToCells(r)));

            var body = new StackPanel();
            body.Children.Add(_grid);
            if (f.CanAddRows)
            {
                var add = new Button { Name = "WizardAddRow", Content = L10n.T("Add Row"), Margin = new Thickness(0, S(8), 0, 0), HorizontalAlignment = HorizontalAlignment.Left };
                add.Classes.Add("dialog");
                add.Click += (_, _) =>
                {
                    _rows.Add(new TableRow(ToCells(F.CreateRow())));
                    Sync();
                };
                body.Children.Add(add);
            }
            _grid.SizeChanged += (_, e) => FitColumns(e.NewSize.Width);
            UpdateHeight();
            Build(body);
        }

        /// <summary>
        /// Shares the width of the grid among the columns by their weights. When the columns don't fit at the width
        /// of their longest words, they take that width and the grid scrolls sideways. The header row grows to the
        /// title that needs the most lines.
        /// </summary>
        private void FitColumns(double width)
        {
            if (width <= 0 || Math.Abs(width - _fittedWidth) < 1) return;
            _fittedWidth = width;
            var available = width - 2 - (F.CanAddRows ? S(40) : 0);
            var total = _weights.Sum();
            var fits = _minWidths.Sum() <= available;
            double tallest = 0;
            for (int i = 0; i < _headers.Count; i++)
            {
                var w = fits ? Math.Max(_minWidths[i], available * _weights[i] / total) : _minWidths[i];
                // star widths would ignore the minimum width, so each column gets its share in pixels
                _grid.Columns[i].Width = new DataGridLength(Math.Floor(w));
                tallest = Math.Max(tallest, CellText(_headers[i].Text, Math.Max(1, w - S(40))).Height);
            }
            _headerHeight = Math.Max(S(32), Math.Ceiling(tallest + S(14)));
            _grid.ColumnHeaderHeight = _headerHeight;
            UpdateHeight();
        }

        private void UpdateHeight()
        {
            // room for six rows at least and ten at most, as the classic interface gives it; the grid scrolls beyond
            var n = Math.Max(6, Math.Min(10, _rows.Count + 1));
            _grid.Height = Math.Max(S(34), _headerHeight) + _grid.RowHeight * n + 2 + S(14);
        }

        private Control Cell(TableRow row, int i)
        {
            var c = F.Columns[i];
            if (c.Kind == WizardColumnKind.Choice)
            {
                var combo = new ComboBox
                {
                    ItemsSource = c.Choices,
                    SelectedItem = c.Choices.Contains(row.Cells[i]) ? row.Cells[i] : null,
                    HorizontalAlignment = HorizontalAlignment.Stretch,
                    VerticalAlignment = VerticalAlignment.Center,
                    BorderThickness = new Thickness(0),
                    Background = Brushes.Transparent,
                    MinHeight = 0
                };
                combo.SelectionChanged += (_, _) =>
                {
                    row.Cells[i] = combo.SelectedItem as string ?? "";
                    Sync();
                };
                return combo;
            }
            var box = new TextBox
            {
                Text = row.Cells[i],
                TextAlignment = c.Kind == WizardColumnKind.Number ? TextAlignment.Right : TextAlignment.Left,
                VerticalAlignment = VerticalAlignment.Center,
                VerticalContentAlignment = VerticalAlignment.Center,
                BorderThickness = new Thickness(0),
                Background = Brushes.Transparent,
                MinHeight = 0
            };
            box.TextChanged += (_, _) =>
            {
                row.Cells[i] = box.Text ?? "";
                Sync();
            };
            return box;
        }

        private Control RemoveButton(TableRow row)
        {
            var icon = new global::Avalonia.Controls.Shapes.Path
            {
                Data = Geometry.Parse("M7,7 L17,17 M17,7 L7,17"),
                StrokeThickness = S(1.6),
                StrokeLineCap = PenLineCap.Round,
                Width = S(12),
                Height = S(12),
                Stretch = Stretch.Uniform
            };
            Dyn(icon, global::Avalonia.Controls.Shapes.Shape.StrokeProperty, "WelcomeMutedForeground");
            var b = new Button
            {
                Content = icon,
                HorizontalAlignment = HorizontalAlignment.Center,
                VerticalAlignment = VerticalAlignment.Center,
                Padding = new Thickness(S(4)),
                Cursor = new Cursor(StandardCursorType.Hand)
            };
            b.Classes.Add("link");
            ToolTip.SetTip(b, L10n.T("Remove Row"));
            b.Click += (_, _) =>
            {
                _rows.Remove(row);
                Sync();
            };
            return b;
        }

        private string[] ToCells(object[]? r)
        {
            var cells = new string[F.Columns.Count];
            for (int i = 0; i < F.Columns.Count; i++)
            {
                var v = r != null && i < r.Length ? r[i] : null;
                if (F.Columns[i].Kind == WizardColumnKind.Number)
                    cells[i] = v is double d ? Format(FromSI(_units[i], d)) : "";
                else
                    cells[i] = v?.ToString() ?? "";
            }
            return cells;
        }

        /// <summary>Copies the rows of the grid into the field, in SI.</summary>
        private void Sync()
        {
            F.Rows.Clear();
            foreach (var row in _rows)
            {
                var r = new object[F.Columns.Count];
                for (int i = 0; i < F.Columns.Count; i++)
                {
                    if (F.Columns[i].Kind == WizardColumnKind.Number)
                        r[i] = ToSI(_units[i], Parse(row.Cells[i]));
                    else
                        r[i] = row.Cells[i];
                }
                F.Rows.Add(r);
            }
            UpdateHeight();
            Changed();
        }
    }
}
