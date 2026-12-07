//    Copyright 2026 Daniel Wagner O. de Medeiros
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
using Avalonia;
using Avalonia.Controls;
using Avalonia.Input;
using Avalonia.Layout;
using Avalonia.Media;
using Avalonia.Threading;
using DWSIM.Localization;
using Settings = DWSIM.GlobalSettings.Settings;

namespace DWSIM.UI.Desktop.Avalonia;

/// <summary>
/// The "View in 3D" button in the bottom right corner of the flowsheet. It opens the DWSIM 3D window, or
/// brings it to the front when it is open. It shows only when the 3D window extension is loaded and the
/// flowsheet has objects, and the user can hide it from its own menu or from View > Show the 3D View
/// Button. The first time it shows, a note above it presents the 3D window, and it doesn't show again.
/// </summary>
public partial class FlowsheetView
{
    private const string CubeIcon = "M12 2.5 L20.5 7.25 L20.5 16.75 L12 21.5 L3.5 16.75 L3.5 7.25 Z M3.5 7.25 L12 12 L20.5 7.25 M12 12 L12 21.5";

    private StackPanel? _view3DLayer;
    private Border? _view3DButton;
    private TextBlock? _view3DText;
    private Border? _view3DCallout;
    private DispatcherTimer? _view3DTimer;
    private DispatcherTimer? _view3DCalloutTimer;

    /// <summary>Puts the canvas in a grid with the button layer over its bottom right corner.</summary>
    private Control WrapCanvasWith3DButton(Control canvas)
    {
        var area = new Grid();
        area.Children.Add(canvas);

        _view3DText = new TextBlock { Text = L10n.T("View in 3D"), FontSize = 13, FontWeight = FontWeight.SemiBold, VerticalAlignment = VerticalAlignment.Center };
        Dyn3D(_view3DText, TextBlock.ForegroundProperty, "WelcomeTitleForeground");
        var icon = new global::Avalonia.Controls.Shapes.Path
        {
            Data = Geometry.Parse(CubeIcon),
            StrokeThickness = 1.8,
            StrokeLineCap = PenLineCap.Round,
            StrokeJoin = PenLineJoin.Round,
            Stretch = Stretch.Uniform,
            Width = 17,
            Height = 17,
            VerticalAlignment = VerticalAlignment.Center,
        };
        Dyn3D(icon, global::Avalonia.Controls.Shapes.Shape.StrokeProperty, "WelcomeAccent");
        var row = new StackPanel { Orientation = Orientation.Horizontal, Spacing = 8, VerticalAlignment = VerticalAlignment.Center };
        row.Children.Add(icon);
        row.Children.Add(_view3DText);

        _view3DButton = new Border
        {
            Child = row,
            CornerRadius = new CornerRadius(18),
            BorderThickness = new Thickness(1),
            Padding = new Thickness(14, 8, 16, 8),
            Cursor = new Cursor(StandardCursorType.Hand),
            Opacity = 0.88,
            HorizontalAlignment = HorizontalAlignment.Right,
            BoxShadow = BoxShadows.Parse("0 2 8 0 #30000000"),
        };
        Dyn3D(_view3DButton, Border.BackgroundProperty, "WelcomeCardBackground");
        Dyn3D(_view3DButton, Border.BorderBrushProperty, "WelcomeCardBorder");
        ToolTip.SetTip(_view3DButton, L10n.T("Opens this flowsheet in the DWSIM 3D window, which follows the simulation."));
        _view3DButton.PointerEntered += (_, _) =>
        {
            _view3DButton.Opacity = 1;
            Dyn3D(_view3DButton, Border.BorderBrushProperty, "WelcomeCardHoverBorder");
        };
        _view3DButton.PointerExited += (_, _) =>
        {
            _view3DButton.Opacity = 0.88;
            Dyn3D(_view3DButton, Border.BorderBrushProperty, "WelcomeCardBorder");
        };
        _view3DButton.PointerReleased += (_, e) =>
        {
            if (e.InitialPressMouseButton != MouseButton.Left) return;
            e.Handled = true;
            Open3DWindow();
        };
        var hide = new MenuItem { Header = L10n.T("Hide This Button") };
        hide.Click += (_, _) => Set3DButtonShown(false);
        _view3DButton.ContextMenu = new ContextMenu { Items = { hide } };

        _view3DCallout = Build3DCallout();

        _view3DLayer = new StackPanel
        {
            Spacing = 8,
            HorizontalAlignment = HorizontalAlignment.Right,
            VerticalAlignment = VerticalAlignment.Bottom,
            Margin = new Thickness(0, 0, 18, 18),
            IsVisible = false,
        };
        _view3DLayer.Children.Add(_view3DCallout);
        _view3DLayer.Children.Add(_view3DButton);
        area.Children.Add(_view3DLayer);

        // the button follows the flowsheet (objects added or removed) and the 3D window (opened or closed)
        _view3DTimer = new DispatcherTimer { Interval = TimeSpan.FromSeconds(1.5) };
        _view3DTimer.Tick += (_, _) => Update3DButton();
        _view3DTimer.Start();
        DetachedFromVisualTree += (_, _) => { _view3DTimer?.Stop(); _view3DCalloutTimer?.Stop(); };
        AttachedToVisualTree += (_, _) => _view3DTimer?.Start();
        return area;
    }

    /// <summary>The note that presents the 3D window, a balloon above the button that closes on a click.</summary>
    private Border Build3DCallout()
    {
        var text = new TextBlock
        {
            Text = L10n.T("New in DWSIM 11: see this flowsheet as a 3D plant that follows the simulation."),
            TextWrapping = TextWrapping.Wrap,
            FontSize = 13,
            Foreground = Brushes.White,
            MaxWidth = 260,
        };
        var close = new TextBlock { Text = "✕", FontSize = 11, Foreground = Brushes.White, Opacity = 0.85, VerticalAlignment = VerticalAlignment.Top, Margin = new Thickness(10, 1, 0, 0) };
        var row = new DockPanel();
        DockPanel.SetDock(close, global::Avalonia.Controls.Dock.Right);
        row.Children.Add(close);
        row.Children.Add(text);
        var callout = new Border
        {
            Child = row,
            CornerRadius = new CornerRadius(8),
            Padding = new Thickness(14, 10, 12, 10),
            HorizontalAlignment = HorizontalAlignment.Right,
            Cursor = new Cursor(StandardCursorType.Hand),
            BoxShadow = BoxShadows.Parse("0 3 12 0 #40000000"),
            IsVisible = false,
        };
        Dyn3D(callout, Border.BackgroundProperty, "WelcomeAccent");
        callout.PointerReleased += (_, e) => { e.Handled = true; Close3DCallout(); };
        return callout;
    }

    /// <summary>Shows or hides the button, and changes its text when the 3D window is open.</summary>
    private void Update3DButton()
    {
        if (_view3DLayer == null || _view3DText == null) return;
        var fs = _flowsheet;
        var show = Settings.Open3DView != null && Settings.Show3DViewButton && fs != null && fs.SimulationObjects.Count > 0;
        _view3DLayer.IsVisible = show;
        if (!show) return;
        var open = false;
        try { open = Settings.Is3DViewOpen?.Invoke(fs) ?? false; } catch (Exception) { }
        _view3DText.Text = open ? L10n.T("Show 3D Window") : L10n.T("View in 3D");
        if (!Settings.Shown3DViewCallout && _view3DCallout != null && !_view3DCallout.IsVisible)
        {
            Settings.Shown3DViewCallout = true;
            Save3DSettings();
            _view3DCallout.IsVisible = true;
            _view3DCalloutTimer = new DispatcherTimer { Interval = TimeSpan.FromSeconds(15) };
            _view3DCalloutTimer.Tick += (_, _) => Close3DCallout();
            _view3DCalloutTimer.Start();
        }
    }

    private void Close3DCallout()
    {
        _view3DCalloutTimer?.Stop();
        if (_view3DCallout != null) _view3DCallout.IsVisible = false;
    }

    /// <summary>Opens the 3D window of the flowsheet, or brings it to the front.</summary>
    private void Open3DWindow()
    {
        Close3DCallout();
        if (_flowsheet == null) return;
        try { Settings.Open3DView?.Invoke(_flowsheet, this); }
        catch (Exception ex) { AppendLog(L10n.T("The 3D window could not be opened: {0}", ex.Message)); }
        Update3DButton();
    }

    /// <summary>Shows or hides the button in every flowsheet, from its menu or from the View menu.</summary>
    private void Set3DButtonShown(bool shown)
    {
        Settings.Show3DViewButton = shown;
        Save3DSettings();
        if (!shown) Close3DCallout();
        if (MenuShow3DButton != null) MenuShow3DButton.IsChecked = shown;
        Update3DButton();
    }

    /// <summary>The View menu item that shows or hides the button.</summary>
    private void Wire3DButtonMenu()
    {
        if (MenuShow3DButton == null) return;
        MenuShow3DButton.IsChecked = Settings.Show3DViewButton;
        MenuShow3DButton.Click += (_, _) => Set3DButtonShown(!Settings.Show3DViewButton);
        // the item shows only when the 3D window extension is loaded
        MenuShow3DButton.IsVisible = Settings.Open3DView != null;
        MenuShow3DButton.AttachedToVisualTree += (_, _) =>
        {
            MenuShow3DButton.IsVisible = Settings.Open3DView != null;
            MenuShow3DButton.IsChecked = Settings.Show3DViewButton;
        };
    }

    private static void Save3DSettings()
    {
        try { Settings.SaveSettings("dwsim_newui.ini"); } catch (Exception) { }
    }

    private static void Dyn3D(Control control, AvaloniaProperty property, string key)
    {
        control[!property] = control.GetResourceObservable(key).ToBinding();
    }
}
