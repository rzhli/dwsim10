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
using Avalonia.Controls.Primitives;
using Avalonia.Controls.Templates;
using Avalonia.Input;
using Avalonia.Layout;
using Avalonia.Media;
using Avalonia.Platform.Storage;
using Avalonia.Threading;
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
    private ScrollViewer? _stepScroll;
    private readonly TextBlock _stepTitle;
    private readonly TextBlock _stepDescription;
    private readonly StackPanel _fieldsHost;
    private readonly ScrollViewer _scroll;
    private readonly TextBlock _error;
    private readonly Button _cancel;
    private readonly Button _back;
    private readonly Button _next;
    private readonly List<FieldView> _views = new();
    private readonly WizardNavigation _nav;
    private readonly ProgressBar _progress;
    private WizardStep? _current;
    private bool _finished;
    private bool _busy;
    // Finish has done its work, and the window shows the result step with a Close button
    private bool _showingResult;

    /// <summary>Shows the wizard over the owner. Returns True when the user clicked Finish.</summary>
    public static async Task<bool> RunAsync(Window owner, WelcomeWizard wizard)
    {
        var w = new WelcomeWizardWindow(wizard);
        if (!w.ShowFirstStep()) return false;
        await w.ShowDialog(owner);
        return w._finished || w._showingResult;
    }

    internal WelcomeWizardWindow(WelcomeWizard wizard)
    {
        _wizard = wizard;
        _nav = new WizardNavigation(wizard);
        Title = wizard.Title;
        Width = S(Math.Max(720, wizard.PreferredWidth));
        Height = S(Math.Max(480, wizard.PreferredHeight));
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
        // the steps scroll under the title when the window is too short for all of them
        var sideStack = new DockPanel();
        DockPanel.SetDock(wizardTitle, global::Avalonia.Controls.Dock.Top);
        sideStack.Children.Add(wizardTitle);
        _stepScroll = new ScrollViewer
        {
            Content = _stepRows,
            HorizontalScrollBarVisibility = global::Avalonia.Controls.Primitives.ScrollBarVisibility.Disabled,
            VerticalScrollBarVisibility = global::Avalonia.Controls.Primitives.ScrollBarVisibility.Auto
        };
        sideStack.Children.Add(_stepScroll);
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
        _cancel.Click += (_, _) => { if (!_busy) Close(); };
        _back = BarButton("WizardBack", L10n.T("Back"), false, 96);
        _back.Click += (_, _) => GoBack();
        _next = BarButton("WizardNext", L10n.T("Next"), true, 110);
        _next.Click += async (_, _) => await GoNextAsync();
        // while a long action or Finish runs, a bar under the message shows its progress
        _progress = new ProgressBar
        {
            Name = "WizardProgress",
            IsVisible = false,
            Height = S(4),
            MinHeight = 0,
            VerticalAlignment = VerticalAlignment.Bottom,
            Margin = new Thickness(0, 0, S(12), S(14))
        };
        var barGrid = new Grid { ColumnDefinitions = new ColumnDefinitions("*,Auto,Auto,Auto"), Margin = new Thickness(S(28), 0) };
        barGrid.Children.Add(_error);
        barGrid.Children.Add(_progress);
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

    private List<WizardStep> VisibleSteps() => _nav.VisibleSteps();

    /// <summary>Shows the first visible step. Returns false when the wizard doesn't have any visible step.</summary>
    internal bool ShowFirstStep()
    {
        var first = _nav.First();
        if (first == null) return false;
        ShowStep(first);
        return true;
    }

    protected override void OnClosing(WindowClosingEventArgs e)
    {
        // an action or Finish is still working with the flowsheet
        if (_busy) e.Cancel = true;
        base.OnClosing(e);
    }

    protected override void OnClosed(EventArgs e)
    {
        base.OnClosed(e);
        if (!_finished && !_showingResult)
        {
            try { _wizard.Cancelled?.Invoke(); }
            catch (Exception) { }
        }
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
        if (!e.Handled && e.Key == Key.Escape && !_busy)
        {
            e.Handled = true;
            if (_showingResult) _finished = true;
            Close();
        }
    }

    private void ShowStep(WizardStep st)
    {
        _current = st;
        if (!_showingResult) _nav.Enter(st);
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
        foreach (var v in _views) v.Root.IsVisible = v.Field.Visible() && v.Shows;
    }

    private void UpdateButtons()
    {
        _back.IsEnabled = !_busy && _nav.CanGoBack();
        _next.IsEnabled = !_busy;
        _cancel.IsEnabled = !_busy;
        _back.IsVisible = !_showingResult;
        _cancel.IsVisible = !_showingResult;
        _next.Content = _showingResult ? L10n.T("Close") : _nav.IsLast() ? L10n.T("Finish") : L10n.T("Next");
    }

    private void GoBack()
    {
        if (_busy || _showingResult) return;
        var st = _nav.Previous();
        if (st != null) ShowStep(st);
    }

    /// <summary>A click on a step of the list on the left, which the user saw before.</summary>
    private void JumpTo(WizardStep st)
    {
        if (_busy || _showingResult || _current == null) return;
        string? msg = null;
        var target = _nav.JumpTarget(st, ref msg);
        if (target != null && target != _current) ShowStep(target);
        if (msg != null) _error.Text = msg;
    }

    private async Task GoNextAsync()
    {
        if (_current == null || _busy) return;
        if (_showingResult)
        {
            _finished = true;
            Close();
            return;
        }
        var msg = _current.Check();
        if (msg != null)
        {
            _error.Text = msg;
            return;
        }
        if (!_nav.IsLast())
        {
            var steps = VisibleSteps();
            ShowStep(steps[steps.IndexOf(_current) + 1]);
            return;
        }
        if (_wizard.FinishingAsync != null)
        {
            msg = await RunBusyAsync(p => _wizard.FinishingAsync(p), true);
        }
        else
        {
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
        }
        if (msg != null)
        {
            _error.Text = msg;
            return;
        }
        if (_wizard.ShowsResult())
        {
            _showingResult = true;
            ShowStep(_wizard.ResultStep!);
            return;
        }
        _finished = true;
        Close();
    }

    /// <summary>
    /// Runs a task with the buttons disabled. When <paramref name="showProgress"/> is true, the bar at the bottom
    /// shows the progress the task reports. Returns the message of the task, or of the exception it threw.
    /// </summary>
    private async Task<string?> RunBusyAsync(Func<IProgress<WizardProgress>, Task<string?>> work, bool showProgress)
    {
        _busy = true;
        _error.Text = "";
        _progress.IsIndeterminate = true;
        _progress.IsVisible = showProgress;
        UpdateButtons();
        var cursor = Cursor;
        Cursor = new Cursor(StandardCursorType.Wait);
        var progress = new Progress<WizardProgress>(p =>
        {
            if (p == null) return;
            _progress.IsIndeterminate = double.IsNaN(p.Fraction);
            if (!double.IsNaN(p.Fraction)) _progress.Value = 100 * Math.Clamp(p.Fraction, 0, 1);
            if (!string.IsNullOrEmpty(p.Text)) _error.Text = p.Text;
            Dyn(_error, TextBlock.ForegroundProperty, "WelcomeMutedForeground");
        });
        try
        {
            return await work(progress);
        }
        catch (Exception ex)
        {
            return ex.Message;
        }
        finally
        {
            Cursor = cursor;
            _busy = false;
            _progress.IsVisible = false;
            _error.Text = "";
            Dyn(_error, TextBlock.ForegroundProperty, "WelcomeErrorForeground");
            UpdateButtons();
            BuildStepList();
        }
    }

    /// <summary>Runs an action of a field, and then updates the step, since the action may have changed any field.</summary>
    private async Task RunActionAsync(WizardField field, WizardAction action, object? argument)
    {
        if (_busy || !action.Enabled()) return;
        var msg = await RunBusyAsync(async p =>
        {
            await _wizard.RunActionAsync(action, new WizardActionContext { Owner = this, Argument = argument, Progress = p });
            return null;
        }, action.IsLong);
        FieldChanged(field);
        if (msg != null) _error.Text = msg;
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
        var ci = _showingResult ? steps.Count : steps.IndexOf(_current!);
        for (int i = 0; i < steps.Count; i++)
        {
            var done = i < ci;
            // a step after the current one that the user saw before shows in white, as the ones before it
            var seen = i <= ci || _nav.IsVisited(steps[i]);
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
                    Foreground = seen ? Brushes.White : Brush("#9AA5B4"),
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
                Foreground = seen ? Brushes.White : Brush("#D6DCE4"),
                TextTrimming = TextTrimming.CharacterEllipsis,
                VerticalAlignment = VerticalAlignment.Center,
                Margin = new Thickness(S(12), 0, 0, 0)
            };
            var grid = new Grid { ColumnDefinitions = new ColumnDefinitions("Auto,*") };
            grid.Children.Add(circle);
            AddToColumn(grid, title, 1);
            var row = new Border
            {
                Height = S(40),
                Padding = new Thickness(S(17), 0, S(8), 0),
                BorderThickness = new Thickness(S(3), 0, 0, 0),
                BorderBrush = current ? Brush("#3B82F6") : Brushes.Transparent,
                Background = current ? Brush("#2B3746") : Brushes.Transparent,
                Child = grid
            };
            // a step the user saw before takes a click, and the row lights up under the pointer
            var st = steps[i];
            if (!_busy && !_showingResult && _nav.CanJumpTo(st))
            {
                row.Cursor = new Cursor(StandardCursorType.Hand);
                row.PointerEntered += (_, _) => row.Background = Brush("#253140");
                row.PointerExited += (_, _) => row.Background = Brushes.Transparent;
                row.PointerReleased += (_, e) =>
                {
                    if (e.InitialPressMouseButton == MouseButton.Left) Dispatcher.UIThread.Post(() => JumpTo(st));
                };
            }
            _stepRows.Children.Add(row);
            if (current) Dispatcher.UIThread.Post(() => row.BringIntoView(), DispatcherPriority.Loaded);
        }
        // after Finish every step is done: the list shows its end
        if (_showingResult) Dispatcher.UIThread.Post(() => _stepScroll?.ScrollToEnd(), DispatcherPriority.Loaded);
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
            WizardPickField p => new PickView(p, owner),
            WizardActionField a => new ActionView(a, owner),
            _ => null
        };

        /// <summary>False hides the field although it is visible, for example buttons whose actions can't run here.</summary>
        public virtual bool Shows => true;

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
        public TableRow(string[] cells) { Cells = cells; Views = new Control?[cells.Length]; ReadOnly = new bool[cells.Length]; }
        public string[] Cells { get; }
        /// <summary>The control that shows each cell, so that a new value can reach it without building the row again.</summary>
        public Control?[] Views { get; }
        /// <summary>Whether each cell was read-only when its control was built.</summary>
        public bool[] ReadOnly { get; }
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
        private int _version;
        private bool _refreshing;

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
                double widest = c.Kind is WizardColumnKind.Check or WizardColumnKind.Severity ? S(40) : S(72);
                foreach (var word in header.Split(new[] { ' ' }, StringSplitOptions.RemoveEmptyEntries))
                    widest = Math.Max(widest, TextWidth(word) + S(44));
                if (c.Kind == WizardColumnKind.Choice)
                    foreach (var choice in c.Choices) widest = Math.Max(widest, TextWidth(choice) + S(64));
                else if (c.Kind == WizardColumnKind.Action && c.Action != null)
                    widest = Math.Max(widest, TextWidth(c.Action.Title) + S(32));
                else if (c.Kind == WizardColumnKind.Text && !c.Wrap)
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
                    // an action column shows only when the action can run in this interface
                    IsVisible = c.Kind != WizardColumnKind.Action || owner._wizard.CanRun(c.Action),
                    // an editor in the cell itself takes the first click, where an edit template takes two
                    CellTemplate = new FuncDataTemplate<TableRow>((row, _) => row == null ? new TextBlock() : Cell(row, index), supportsRecycling: false)
                });
                if (c.Wrap) _grid.RowHeight = double.NaN;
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
            _version = f.RowsVersion;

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
            var shown = Enumerable.Range(0, _headers.Count).Where(i => _grid.Columns[i].IsVisible).ToList();
            var fits = shown.Sum(i => _minWidths[i]) <= available;
            // a column whose share is narrower than its longest word takes that width, and the other columns share
            // what is left by their weights, until every share is wide enough
            var atMinimum = new HashSet<int>();
            if (fits)
            {
                bool changed;
                do
                {
                    changed = false;
                    var left = available - atMinimum.Sum(i => _minWidths[i]);
                    var weights = shown.Where(i => !atMinimum.Contains(i)).Sum(i => _weights[i]);
                    foreach (var i in shown.Where(i => !atMinimum.Contains(i)).ToList())
                        if (weights <= 0 || left * _weights[i] / weights < _minWidths[i])
                        {
                            atMinimum.Add(i);
                            changed = true;
                        }
                } while (changed);
            }
            var rest = available - atMinimum.Sum(i => _minWidths[i]);
            var restWeights = shown.Where(i => !atMinimum.Contains(i)).Sum(i => _weights[i]);
            double tallest = 0;
            foreach (var i in shown)
            {
                var w = !fits || atMinimum.Contains(i) ? _minWidths[i] : rest * _weights[i] / restWeights;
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
            var rowHeight = double.IsNaN(_grid.RowHeight) ? S(52) : _grid.RowHeight;
            _grid.Height = Math.Max(S(34), _headerHeight) + rowHeight * n + 2 + S(14);
        }

        public override void Refresh()
        {
            // the handler changed the rows, for example with Select All
            if (F.RowsVersion == _version) return;
            _version = F.RowsVersion;
            if (_rows.Count == F.Rows.Count)
            {
                // the same rows with new values (a value calculated from the cell the user changed): the cells change
                // in place, so the cell the user is typing in keeps the focus
                UpdateCells();
                return;
            }
            _rows.Clear();
            foreach (var r in F.Rows) _rows.Add(new TableRow(ToCells(r)));
            UpdateHeight();
        }

        /// <summary>Writes the values of the field into the cells that show other values. A row whose cells became read-only or editable is built again.</summary>
        private void UpdateCells()
        {
            _refreshing = true;
            try
            {
                for (int k = 0; k < _rows.Count; k++)
                {
                    var row = _rows[k];
                    var cells = ToCells(F.Rows[k]);
                    var rebuild = false;
                    for (int i = 0; i < cells.Length; i++)
                    {
                        if (row.Views[i] != null && row.ReadOnly[i] != F.IsReadOnly(k, i)) rebuild = true;
                        if (cells[i] == row.Cells[i]) continue;
                        row.Cells[i] = cells[i];
                        switch (row.Views[i])
                        {
                            case TextBox box when !box.IsFocused: box.Text = cells[i]; break;
                            case TextBlock text: text.Text = cells[i]; break;
                            case ComboBox combo: combo.SelectedItem = F.Columns[i].Choices.Contains(cells[i]) ? cells[i] : null; break;
                            case CheckBox check: check.IsChecked = cells[i] == bool.TrueString; break;
                            case null: break;
                            default: rebuild = true; break;
                        }
                    }
                    // a focused editor stays, so the user doesn't lose what they are typing
                    if (rebuild && !row.Views.Any(v => v != null && v.IsKeyboardFocusWithin)) _rows[k] = new TableRow(cells);
                }
            }
            finally { _refreshing = false; }
        }

        private Control Cell(TableRow row, int i)
        {
            var control = BuildCell(row, i);
            row.Views[i] = control;
            row.ReadOnly[i] = F.IsReadOnly(_rows.IndexOf(row), i);
            return control;
        }

        private Control BuildCell(TableRow row, int i)
        {
            var c = F.Columns[i];
            var readOnly = F.IsReadOnly(_rows.IndexOf(row), i);
            switch (c.Kind)
            {
                case WizardColumnKind.Check:
                    var check = new CheckBox
                    {
                        IsChecked = row.Cells[i] == bool.TrueString,
                        IsEnabled = !readOnly,
                        HorizontalAlignment = HorizontalAlignment.Center,
                        VerticalAlignment = VerticalAlignment.Center,
                        MinWidth = 0,
                        Padding = new Thickness(0)
                    };
                    check.IsCheckedChanged += (_, _) =>
                    {
                        if (_refreshing) return;
                        row.Cells[i] = check.IsChecked == true ? bool.TrueString : bool.FalseString;
                        Sync(row, i);
                    };
                    return check;
                case WizardColumnKind.Severity:
                    return SeverityIcon(row.Cells[i]);
                case WizardColumnKind.Action:
                    var link = LinkButton(c.Action?.Title ?? "", Px(9.5));
                    link.VerticalAlignment = VerticalAlignment.Center;
                    link.Margin = new Thickness(S(8), 0);
                    link.IsEnabled = c.Action != null && c.Action.Enabled();
                    link.Click += async (_, _) =>
                    {
                        var index = _rows.IndexOf(row);
                        if (index >= 0 && c.Action != null) await Owner.RunActionAsync(F, c.Action, index);
                    };
                    return link;
            }
            if (readOnly)
            {
                var text = new TextBlock
                {
                    Text = row.Cells[i],
                    FontSize = Px(9.5),
                    TextWrapping = c.Wrap ? TextWrapping.Wrap : TextWrapping.NoWrap,
                    TextTrimming = c.Wrap ? TextTrimming.None : TextTrimming.CharacterEllipsis,
                    TextAlignment = c.Kind == WizardColumnKind.Number ? TextAlignment.Right : TextAlignment.Left,
                    VerticalAlignment = VerticalAlignment.Center,
                    // the text starts where the title of the column starts
                    Margin = new Thickness(0, S(6), S(8), S(6))
                };
                Dyn(text, TextBlock.ForegroundProperty, "WelcomeTextForeground");
                return text;
            }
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
                    if (_refreshing) return;
                    row.Cells[i] = combo.SelectedItem as string ?? "";
                    Sync(row, i);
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
                Padding = new Thickness(0, S(4), S(8), S(4)),
                MinHeight = 0
            };
            box.TextChanged += (_, _) =>
            {
                if (_refreshing) return;
                row.Cells[i] = box.Text ?? "";
                Sync(row, i);
            };
            return box;
        }

        /// <summary>A small circle with a mark, red for an error, amber for a warning and blue for a note.</summary>
        private static Control SeverityIcon(string severity)
        {
            var (color, mark, tip) = (severity ?? "").ToLowerInvariant() switch
            {
                "error" => ("#DC2626", "!", L10n.T("Error")),
                "warning" => ("#D97706", "!", L10n.T("Warning")),
                "info" => ("#2563EB", "i", L10n.T("Information")),
                _ => ("", "", "")
            };
            if (color.Length == 0) return new TextBlock();
            var circle = new Border
            {
                Width = S(18),
                Height = S(18),
                CornerRadius = new CornerRadius(S(9)),
                Background = Brush(color),
                HorizontalAlignment = HorizontalAlignment.Center,
                VerticalAlignment = VerticalAlignment.Center,
                Child = new TextBlock
                {
                    Text = mark,
                    FontSize = Px(8.5),
                    FontWeight = FontWeight.Bold,
                    Foreground = Brushes.White,
                    HorizontalAlignment = HorizontalAlignment.Center,
                    VerticalAlignment = VerticalAlignment.Center
                }
            };
            ToolTip.SetTip(circle, tip);
            return circle;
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
                    cells[i] = v is double d ? F.Columns[i].FormatNumber(FromSI(_units[i], d)) : "";
                else if (F.Columns[i].Kind == WizardColumnKind.Check)
                    cells[i] = v is bool b && b ? bool.TrueString : bool.FalseString;
                else
                    cells[i] = v?.ToString() ?? "";
            }
            return cells;
        }

        /// <summary>Copies the rows of the grid into the field, in SI. After an edit of a cell, the field hears which one.</summary>
        private void Sync(TableRow? edited = null, int column = -1)
        {
            // a number cell that still shows the text of the value it had keeps that value with all its digits
            var before = F.Rows.ToList();
            var same = before.Count == _rows.Count;
            F.Rows.Clear();
            foreach (var row in _rows)
            {
                var old = same ? before[F.Rows.Count] : null;
                var r = new object[F.Columns.Count];
                for (int i = 0; i < F.Columns.Count; i++)
                {
                    if (F.Columns[i].Kind == WizardColumnKind.Number)
                        r[i] = old != null && i < old.Length && old[i] is double o && F.Columns[i].FormatNumber(FromSI(_units[i], o)) == row.Cells[i]
                            ? o : ToSI(_units[i], Parse(row.Cells[i]));
                    else if (F.Columns[i].Kind == WizardColumnKind.Check)
                        r[i] = row.Cells[i] == bool.TrueString;
                    else
                        r[i] = row.Cells[i];
                }
                F.Rows.Add(r);
            }
            UpdateHeight();
            if (edited != null && column >= 0) F.RaiseCellChanged(_rows.IndexOf(edited), column);
            Changed();
        }
    }

    /// <summary>Buttons on one line, or one button with a menu.</summary>
    private sealed class ActionView : FieldView
    {
        private readonly WizardActionField F;
        private readonly List<(WizardAction Action, Control Control)> _controls = new();

        public ActionView(WizardActionField f, WelcomeWizardWindow owner) : base(f, owner)
        {
            F = f;
            var available = f.Available();
            if (f.AsMenu)
            {
                var menu = new MenuFlyout { Placement = PlacementMode.BottomEdgeAlignedLeft };
                foreach (var a in available)
                {
                    var action = a;
                    var item = new MenuItem { Header = a.Title };
                    item.Click += async (_, _) => await Owner.RunActionAsync(F, action, null);
                    menu.Items.Add(item);
                    _controls.Add((a, item));
                }
                var text = new StackPanel { Orientation = Orientation.Horizontal, Spacing = S(8) };
                text.Children.Add(new TextBlock { Text = f.Label, VerticalAlignment = VerticalAlignment.Center });
                var chevron = new global::Avalonia.Controls.Shapes.Path
                {
                    Data = Geometry.Parse("M0,0 L4,4 L8,0"),
                    StrokeThickness = S(1.4),
                    Width = S(8),
                    Height = S(5),
                    Stretch = Stretch.Uniform,
                    VerticalAlignment = VerticalAlignment.Center
                };
                Dyn(chevron, global::Avalonia.Controls.Shapes.Shape.StrokeProperty, "WelcomeTextForeground");
                text.Children.Add(chevron);
                var button = new Button { Name = "WizardMenu", Content = text, Flyout = menu, MinWidth = S(96), Height = S(32), HorizontalAlignment = HorizontalAlignment.Left, VerticalContentAlignment = VerticalAlignment.Center };
                button.Classes.Add("dialog");
                Build(button, showLabel: false);
            }
            else
            {
                var row = new StackPanel { Orientation = Orientation.Horizontal, Spacing = S(8) };
                foreach (var a in available)
                {
                    var action = a;
                    var button = new Button
                    {
                        Name = "WizardAction",
                        Content = a.Title,
                        MinWidth = S(96),
                        Height = S(32),
                        HorizontalContentAlignment = HorizontalAlignment.Center,
                        VerticalContentAlignment = VerticalAlignment.Center
                    };
                    button.Classes.Add("dialog");
                    button.Click += async (_, _) => await Owner.RunActionAsync(F, action, null);
                    row.Children.Add(button);
                    _controls.Add((a, button));
                }
                Build(row);
            }
            Refresh();
        }

        public override bool Shows => _controls.Count > 0;

        public override void Refresh()
        {
            foreach (var (action, control) in _controls) control.IsEnabled = action.Enabled();
        }
    }

    /// <summary>One row of a pick list: an item, or the title of a group.</summary>
    private sealed class PickRow : System.ComponentModel.INotifyPropertyChanged
    {
        private bool _checked;

        public PickRow(WizardPickItem? item, string group)
        {
            Item = item;
            Group = group;
        }

        public WizardPickItem? Item { get; }
        public string Group { get; }
        public Action<PickRow, bool>? Toggled;

        /// <summary>The check box of the row; the user sets it through the binding.</summary>
        public bool IsChecked
        {
            get => _checked;
            set
            {
                if (_checked == value) return;
                _checked = value;
                PropertyChanged?.Invoke(this, new System.ComponentModel.PropertyChangedEventArgs(nameof(IsChecked)));
                Toggled?.Invoke(this, value);
            }
        }

        /// <summary>Sets the check box from the field, without telling the field.</summary>
        public void Show(bool value)
        {
            if (_checked == value) return;
            _checked = value;
            PropertyChanged?.Invoke(this, new System.ComponentModel.PropertyChangedEventArgs(nameof(IsChecked)));
        }

        public event System.ComponentModel.PropertyChangedEventHandler? PropertyChanged;
    }

    /// <summary>
    /// A long list with a search box, an optional filter, a check box in each row when the user picks many items,
    /// and an optional panel that describes the focused item.
    /// </summary>
    private sealed class PickView : FieldView
    {
        private readonly WizardPickField F;
        private readonly TextBox _search;
        private readonly ComboBox? _filter;
        private readonly TextBlock _count;
        private readonly DataGrid _grid;
        private readonly StackPanel? _details;
        private readonly bool _hasBadges;
        private List<PickRow> _rows = new();
        private int _version;
        private bool _updating;

        public PickView(WizardPickField f, WelcomeWizardWindow owner) : base(f, owner)
        {
            F = f;
            _version = f.ItemsVersion;
            _hasBadges = f.Items.Any(i => !string.IsNullOrEmpty(i.Badge));

            _search = new TextBox { Name = "WizardSearch", Watermark = f.SearchPlaceholder, VerticalAlignment = VerticalAlignment.Center };
            _search.TextChanged += (_, _) => Fill();
            _search.KeyDown += (_, e) =>
            {
                if (e.Key == Key.Enter)
                {
                    e.Handled = true;
                    PickBest();
                }
                else if (e.Key == Key.Down && _rows.Count > 0)
                {
                    e.Handled = true;
                    _grid.SelectedIndex = Math.Max(0, _rows.FindIndex(r => r.Item != null));
                    _grid.Focus();
                }
            };
            _count = new TextBlock { FontSize = Px(9), VerticalAlignment = VerticalAlignment.Center, Margin = new Thickness(S(12), 0, 0, 0) };
            Dyn(_count, TextBlock.ForegroundProperty, "WelcomeMutedForeground");
            var top = new Grid { ColumnDefinitions = new ColumnDefinitions("*,Auto,Auto"), Margin = new Thickness(0, 0, 0, S(8)) };
            top.Children.Add(new CappedWidth { Cap = S(420), Child = _search });
            if (!string.IsNullOrEmpty(f.FilterTitle))
            {
                var values = new List<string> { f.FilterTitle };
                values.AddRange(f.FilterValues());
                _filter = new ComboBox { Name = "WizardFilter", ItemsSource = values, SelectedIndex = Math.Max(0, values.IndexOf(f.Filter)), Width = S(220), VerticalAlignment = VerticalAlignment.Center, Margin = new Thickness(S(8), 0, 0, 0) };
                _filter.SelectionChanged += (_, _) =>
                {
                    F.Filter = _filter.SelectedIndex <= 0 ? "" : _filter.SelectedItem as string ?? "";
                    Fill();
                };
                AddToColumn(top, _filter, 1);
            }
            AddToColumn(top, _count, 2);

            _grid = new DataGrid
            {
                Name = "WizardPick",
                AutoGenerateColumns = false,
                HeadersVisibility = DataGridHeadersVisibility.Column,
                GridLinesVisibility = DataGridGridLinesVisibility.Horizontal,
                CanUserSortColumns = false,
                CanUserReorderColumns = false,
                CanUserResizeColumns = true,
                IsReadOnly = true,
                SelectionMode = DataGridSelectionMode.Single,
                RowHeight = S(30),
                ColumnHeaderHeight = S(32),
                BorderThickness = new Thickness(1),
                Height = S(32) + S(30) * Math.Max(4, f.VisibleRows) + 2
            };
            Dyn(_grid, DataGrid.BorderBrushProperty, "WelcomeCardBorder");
            Dyn(_grid, DataGrid.BackgroundProperty, "WelcomeCardBackground");
            double Weight(int i) => i < f.Weights.Count && f.Weights[i] > 0 ? f.Weights[i] : 1;
            if (f.MultiSelect)
            {
                _grid.Columns.Add(new DataGridTemplateColumn
                {
                    Width = new DataGridLength(S(40)),
                    CanUserResize = false,
                    CellTemplate = new FuncDataTemplate<PickRow>((row, _) => row?.Item == null ? new TextBlock() : CheckCell(row), supportsRecycling: false)
                });
            }
            _grid.Columns.Add(new DataGridTemplateColumn
            {
                Header = f.TitleHeader,
                Width = new DataGridLength(Weight(0), DataGridLengthUnitType.Star),
                CellTemplate = new FuncDataTemplate<PickRow>((row, _) => row == null ? new TextBlock() : TextCell(row, -1), supportsRecycling: false)
            });
            for (int c = 0; c < f.Columns.Count; c++)
            {
                var index = c;
                _grid.Columns.Add(new DataGridTemplateColumn
                {
                    Header = f.Columns[c],
                    Width = new DataGridLength(Weight(c + 1), DataGridLengthUnitType.Star),
                    CellTemplate = new FuncDataTemplate<PickRow>((row, _) => row == null ? new TextBlock() : TextCell(row, index), supportsRecycling: false)
                });
            }
            if (_hasBadges)
            {
                _grid.Columns.Add(new DataGridTemplateColumn
                {
                    Width = new DataGridLength(S(56)),
                    CanUserResize = false,
                    CellTemplate = new FuncDataTemplate<PickRow>((row, _) => row?.Item == null ? new TextBlock() : BadgeCell(row.Item), supportsRecycling: false)
                });
            }
            _grid.SelectionChanged += (_, _) =>
            {
                if (_updating) return;
                if (_grid.SelectedItem is PickRow header && header.Item == null)
                {
                    _updating = true;
                    _grid.SelectedIndex = _rows.FindIndex(r => r.Item != null && string.Equals(r.Item.Id, F.Focused ?? F.Value, StringComparison.OrdinalIgnoreCase));
                    _updating = false;
                    return;
                }
                if (_grid.SelectedItem is not PickRow row || row.Item == null) return;
                F.Focused = row.Item.Id;
                if (!F.MultiSelect && row.Item.Enabled) F.Value = row.Item.Id;
                Changed();
            };
            _grid.DoubleTapped += (_, _) =>
            {
                if (F.MultiSelect && _grid.SelectedItem is PickRow row && row.Item != null && row.Item.Enabled) row.IsChecked = !row.IsChecked;
            };
            _grid.KeyDown += (_, e) =>
            {
                if (e.Key == Key.Space && F.MultiSelect && _grid.SelectedItem is PickRow row && row.Item != null && row.Item.Enabled)
                {
                    e.Handled = true;
                    row.IsChecked = !row.IsChecked;
                }
            };

            Control list = _grid;
            if (f.ShowDescription)
            {
                _details = new StackPanel();
                var panel = new Border
                {
                    BorderThickness = new Thickness(1),
                    CornerRadius = new CornerRadius(S(6)),
                    Padding = new Thickness(S(14), S(12)),
                    Margin = new Thickness(S(12), 0, 0, 0),
                    Height = _grid.Height,
                    Child = new ScrollViewer { Content = _details }
                };
                Dyn(panel, Border.BorderBrushProperty, "WelcomeCardBorder");
                Dyn(panel, Border.BackgroundProperty, "WelcomeCardBackground");
                var split = new Grid { ColumnDefinitions = new ColumnDefinitions("3*,2*") };
                split.Children.Add(_grid);
                AddToColumn(split, panel, 1);
                list = split;
            }

            var body = new StackPanel();
            body.Children.Add(top);
            body.Children.Add(list);
            Build(body);
            Fill();
        }

        /// <summary>Fills the list with the items that match the search text and the filter.</summary>
        private void Fill()
        {
            _updating = true;
            var rows = new List<PickRow>();
            string? group = null;
            foreach (var item in F.Visible(_search.Text))
            {
                if (!string.IsNullOrEmpty(item.Group) && item.Group != group)
                {
                    group = item.Group;
                    rows.Add(new PickRow(null, group));
                }
                var row = new PickRow(item, item.Group);
                row.Show(F.Selected.Contains(item.Id));
                row.Toggled = OnToggled;
                rows.Add(row);
            }
            _rows = rows;
            _grid.ItemsSource = rows;
            var focused = rows.FindIndex(r => r.Item != null && string.Equals(r.Item.Id, F.Focused ?? F.Value, StringComparison.OrdinalIgnoreCase));
            _grid.SelectedIndex = focused;
            if (focused >= 0) _grid.ScrollIntoView(rows[focused], null);
            _updating = false;
            UpdateTexts();
        }

        private void OnToggled(PickRow row, bool value)
        {
            if (row.Item == null) return;
            if (value) F.Selected.Add(row.Item.Id);
            else F.Selected.Remove(row.Item.Id);
            F.Focused = row.Item.Id;
            Changed();
        }

        /// <summary>Enter in the search box picks the first item of the list that the user can pick.</summary>
        private void PickBest()
        {
            var row = _rows.FirstOrDefault(r => r.Item != null && r.Item.Enabled);
            if (row?.Item == null) return;
            if (F.MultiSelect)
            {
                if (!row.IsChecked) row.IsChecked = true;
                _search.Text = "";
                _search.Focus();
            }
            else
            {
                F.Value = row.Item.Id;
                F.Focused = row.Item.Id;
                Changed();
                _updating = true;
                _grid.SelectedItem = row;
                _updating = false;
            }
        }

        private void UpdateTexts()
        {
            _count.Text = F.MultiSelect
                ? L10n.N("{0} selected", "{0} selected", F.Selected.Count, F.Selected.Count)
                : L10n.N("{0} item", "{0} items", _rows.Count(r => r.Item != null), _rows.Count(r => r.Item != null));
            if (_details != null) ShowDetails(F.Item(F.Focused ?? F.Value));
        }

        public override void Refresh()
        {
            // the handler may change the items or pick items from another field
            if (F.ItemsVersion != _version)
            {
                _version = F.ItemsVersion;
                Fill();
                return;
            }
            foreach (var r in _rows)
                if (r.Item != null) r.Show(F.Selected.Contains(r.Item.Id));
            UpdateTexts();
        }

        public override void FocusFirst() => _search.Focus();

        private Control CheckCell(PickRow row)
        {
            var check = new CheckBox
            {
                IsEnabled = row.Item!.Enabled,
                HorizontalAlignment = HorizontalAlignment.Center,
                VerticalAlignment = VerticalAlignment.Center,
                MinWidth = 0,
                Padding = new Thickness(0)
            };
            check[!ToggleButton.IsCheckedProperty] = new global::Avalonia.Data.Binding(nameof(PickRow.IsChecked)) { Source = row, Mode = global::Avalonia.Data.BindingMode.TwoWay };
            return check;
        }

        private Control TextCell(PickRow row, int column)
        {
            if (row.Item == null)
            {
                // the title of a group, in the first column only
                var title = new TextBlock
                {
                    Text = column < 0 ? row.Group : "",
                    FontSize = Px(9),
                    FontWeight = FontWeight.SemiBold,
                    VerticalAlignment = VerticalAlignment.Center
                };
                Dyn(title, TextBlock.ForegroundProperty, "WelcomeMutedForeground");
                return title;
            }
            var text = new TextBlock
            {
                Text = column < 0 ? row.Item.Title : column < row.Item.Details.Length ? row.Item.Details[column] : "",
                FontSize = Px(9.5),
                TextTrimming = TextTrimming.CharacterEllipsis,
                VerticalAlignment = VerticalAlignment.Center,
                Margin = new Thickness(0, 0, S(8), 0)
            };
            Dyn(text, TextBlock.ForegroundProperty, row.Item.Enabled ? "WelcomeTextForeground" : "WelcomeMutedForeground");
            return text;
        }

        /// <summary>
        /// Fills the panel beside the list with the focused item. An item with facts or a note shows its title, its
        /// badge and its group, then the description, a line, the facts (a small label above each value) and the
        /// note on a tinted background. An item without them shows only its description.
        /// </summary>
        private void ShowDetails(WizardPickItem? item)
        {
            var panel = _details!;
            panel.Children.Clear();
            if (item == null) return;
            TextBlock Text(string value, double size, string brush, bool semibold = false)
            {
                var t = new TextBlock { Text = value, FontSize = Px(size), TextWrapping = TextWrapping.Wrap, FontWeight = semibold ? FontWeight.SemiBold : FontWeight.Normal };
                Dyn(t, TextBlock.ForegroundProperty, brush);
                return t;
            }
            if (!item.HasDetails)
            {
                var d = Text(item.Description, 9.5, "WelcomeTextForeground");
                d.LineHeight = Px(9.5) * 1.4;
                panel.Children.Add(d);
                return;
            }

            panel.Children.Add(Text(item.Title, 11.5, "WelcomeTitleForeground", true));
            if (!string.IsNullOrEmpty(item.Badge) || !string.IsNullOrEmpty(item.Group))
            {
                // the badge and the group on one line, with their centres aligned
                var line = new StackPanel { Orientation = Orientation.Horizontal, Spacing = S(8), Margin = new Thickness(0, S(6), 0, 0) };
                if (!string.IsNullOrEmpty(item.Badge)) line.Children.Add(BadgeCell(item));
                if (!string.IsNullOrEmpty(item.Group))
                {
                    var g = Text(item.Group, 9, "WelcomeMutedForeground");
                    g.TextWrapping = TextWrapping.NoWrap;
                    g.TextTrimming = TextTrimming.CharacterEllipsis;
                    g.VerticalAlignment = VerticalAlignment.Center;
                    line.Children.Add(g);
                }
                panel.Children.Add(line);
            }
            if (!string.IsNullOrEmpty(item.Description))
            {
                var d = Text(item.Description, 9.5, "WelcomeTextForeground");
                d.LineHeight = Px(9.5) * 1.4;
                d.Margin = new Thickness(0, S(12), 0, 0);
                panel.Children.Add(d);
            }
            if (item.Facts.Count > 0)
            {
                var rule = new Border { Height = 1, Margin = new Thickness(0, S(14), 0, S(12)) };
                Dyn(rule, Border.BackgroundProperty, "WelcomeCardBorder");
                panel.Children.Add(rule);
                // the labels in a column on the left, each one centred on the first line of its value
                var facts = new Grid { ColumnDefinitions = new ColumnDefinitions("Auto,*") };
                double shift = (Px(9.5) - Px(8.5)) * 1.33 / 2;
                for (int i = 0; i < item.Facts.Count; i++)
                {
                    facts.RowDefinitions.Add(new RowDefinition(GridLength.Auto));
                    double top = i > 0 ? S(8) : 0;
                    var label = Text(item.Facts[i].Label, 8.5, "WelcomeMutedForeground", true);
                    label.MaxWidth = S(130);
                    label.Margin = new Thickness(0, top + shift, S(12), 0);
                    Grid.SetRow(label, i);
                    facts.Children.Add(label);
                    var value = Text(item.Facts[i].Value, 9.5, "WelcomeTitleForeground");
                    value.Margin = new Thickness(0, top, 0, 0);
                    Grid.SetRow(value, i);
                    Grid.SetColumn(value, 1);
                    facts.Children.Add(value);
                }
                panel.Children.Add(facts);
            }
            if (!string.IsNullOrEmpty(item.Note))
            {
                var note = new Border
                {
                    CornerRadius = new CornerRadius(S(6)),
                    Padding = new Thickness(S(10), S(8)),
                    Margin = new Thickness(0, S(14), 0, 0),
                    Child = Text(item.Note, 9, "WelcomeTextForeground"),
                };
                Dyn(note, Border.BackgroundProperty, "WelcomeSelectedBackground");
                panel.Children.Add(note);
            }
        }

        private static Control BadgeCell(WizardPickItem item)
        {
            if (string.IsNullOrEmpty(item.Badge)) return new TextBlock();
            var badge = new Border
            {
                CornerRadius = new CornerRadius(S(4)),
                Padding = new Thickness(S(6), S(1)),
                HorizontalAlignment = HorizontalAlignment.Center,
                VerticalAlignment = VerticalAlignment.Center,
                Child = new TextBlock { Text = item.Badge, FontSize = Px(8), FontWeight = FontWeight.SemiBold }
            };
            Dyn(badge, Border.BackgroundProperty, "WelcomeIconCircle");
            Dyn((TextBlock)badge.Child, TextBlock.ForegroundProperty, "WelcomeAccent");
            return badge;
        }
    }
}
