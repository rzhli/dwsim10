//    The actions of the cards of the welcome screen in the cross-platform interface.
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
using System.Linq;
using System.Threading.Tasks;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Input;
using Avalonia.Layout;
using Avalonia.Media;
using Avalonia.Platform.Storage;
using DWSIM.Automation.DynamicRunner;
using DWSIM.Automation.DynamicRunner.Depressurization;
using DWSIM.Interfaces;
using DWSIM.Localization;
using DWSIM.SharedClasses.Welcome;
using DWSIM.UI.Shared.Avalonia;

namespace DWSIM.UI.Desktop.Avalonia;

/// <summary>What the main window offers to the handlers of the welcome cards.</summary>
internal sealed class AvaloniaWelcomeContext : IWelcomeContext
{
    private readonly global::DWSIM.UI.Desktop.Avalonia.MainWindow _window;

    public AvaloniaWelcomeContext(global::DWSIM.UI.Desktop.Avalonia.MainWindow window)
    {
        _window = window;
    }

    public string Host => DWSIM.SharedClasses.Welcome.WelcomeHost.Avalonia;

    public object MainWindow => _window;

    public IFlowsheet? ActiveFlowsheet => _window.ActiveFlowsheet?.FlowsheetObject;

    public async Task<IFlowsheet?> NewFlowsheetAsync()
    {
        var view = await _window.NewDocumentAsync();
        return view?.FlowsheetObject;
    }

    public async Task<IFlowsheet?> OpenFlowsheetAsync(string path)
    {
        var view = await _window.OpenFlowsheetFileAsync(path);
        return view?.FlowsheetObject;
    }

    public Task<string?> PickSimulationFileAsync() => _window.PickSimulationFileAsync();

    public IList<string> RecentFiles => RecentFilesManager.Load();

    public Task<bool> RunWizardAsync(WelcomeWizard wizard) => WelcomeWizardWindow.RunAsync(_window, wizard);

    public Task ShowMessageAsync(string text, bool isError) =>
        _window.ConfirmAsync(isError ? L10n.T("Error") : L10n.T("Information"), text, okOnly: true);

    public void ShowExamples(string study) => _window.ShowExamples(string.IsNullOrEmpty(study) ? null : study);

    public Task ShowDynamicsWizardAsync(IFlowsheet flowsheet)
    {
        var view = _window.ActiveFlowsheet;
        return view != null && ReferenceEquals(view.FlowsheetObject, flowsheet) ? view.ShowDynamicsWizardDialogAsync() : Task.CompletedTask;
    }
}

/// <summary>
/// A card action of this interface. It isn't public, so that the scan of the loaded assemblies for card
/// handlers doesn't create it without its window: the main window registers it.
/// </summary>
internal sealed class AvaloniaCardHandler : IWelcomeCardHandler
{
    private readonly Func<IWelcomeContext, Task> _run;
    private readonly Func<bool>? _available;

    public AvaloniaCardHandler(string cardId, Func<IWelcomeContext, Task> run, Func<bool>? available = null)
    {
        CardId = cardId;
        _run = run;
        _available = available;
    }

    public string CardId { get; }

    public bool Supports(string host) =>
        host == DWSIM.SharedClasses.Welcome.WelcomeHost.Avalonia && (_available?.Invoke() ?? true);

    public Task RunAsync(IWelcomeContext context) => _run(context);
}

/// <summary>The actions of the cards that the core gives to this interface.</summary>
internal static class AvaloniaWelcomeHandlers
{
    private static bool _registered;

    internal const string DrawingImportId = "e7d93c50-2a1f-4b6e-9c84-5f0b3a7d1e62";
    internal const string SimulationImportId = "7C2B9E14-5A3D-4F8B-9E61-3D0A6B1C4E71";
    internal const string AssistantId = "4e5a8d1e-49a7-4017-9625-2ed5e79784b3";

    public static void Register(MainWindow w)
    {
        if (_registered) return;
        _registered = true;

        WelcomeCatalog.Register(new AvaloniaCardHandler(WelcomeCatalog.NewSimulation, _ => w.OpenNewWithWizardAsync()));

        WelcomeCatalog.Register(new AvaloniaCardHandler(WelcomeCatalog.DynamicSimulation, async c =>
        {
            var wizard = DynamicSimulationWizard.Create(c);
            if (!await c.RunWizardAsync(wizard)) return;
            if (DynamicSimulationWizard.StartsFromExample(wizard))
            {
                c.ShowExamples(StudyType.Dynamic);
                return;
            }
            var fs = await WelcomeFlowsheetSource.ResolveAsync(wizard, c);
            ViewOf(w, fs)?.ShowDynamicsWizard();
        }));

        WelcomeCatalog.Register(new AvaloniaCardHandler(WelcomeCatalog.Depressurization, async c =>
        {
            var wizard = DepressurizationWizard.Create(c);
            if (!await c.RunWizardAsync(wizard)) return;
            var fs = DepressurizationWizard.UsesSimulation(wizard)
                ? await WelcomeFlowsheetSource.ResolveAsync(wizard, c)
                : await c.NewFlowsheetAsync();
            var view = ViewOf(w, fs);
            if (fs == null || view == null) return;
            DepressurizationInput input;
            try
            {
                input = DepressurizationWizard.Prepare(fs, wizard);
            }
            catch (Exception ex)
            {
                await c.ShowMessageAsync(ex.Message, true);
                return;
            }
            try { fs.UpdateInterface(); } catch { }
            view.ShowDepressurization(input);
        }));

        WelcomeCatalog.Register(new AvaloniaCardHandler(WelcomeCatalog.DrawingImport, async _ =>
        {
            bool drawing = w.FindExtender(DrawingImportId) != null;
            bool import = w.FindExtender(SimulationImportId) != null;
            var choice = await WelcomeChooser.ShowAsync(w, L10n.T("From a Drawing or Another Simulator"),
                L10n.T("Where does the flowsheet come from?"),
                new WelcomeChooser.Option(Glyph.Drawing, L10n.T("From a PFD or a P&ID"),
                    L10n.T("Read a process flow diagram or a P&ID (a picture, a PDF or a DXF file) and build the flowsheet from it."),
                    drawing ? null : L10n.T("The CAD Tools extension wasn't found.")),
                new WelcomeChooser.Option(Glyph.Import, L10n.T("From another simulator"),
                    L10n.T("Build a DWSIM flowsheet from a simulation file of another process simulator."),
                    import ? null : L10n.T("This import is part of DWSIM Patreon Edition.")));
            if (choice == 0) w.OpenNewFromDrawing();
            else if (choice == 1) w.ImportFromOtherSimulators();
        }, () => w.FindExtender(DrawingImportId) != null || w.FindExtender(SimulationImportId) != null));

        WelcomeCatalog.Register(new AvaloniaCardHandler(WelcomeCatalog.AIAssistant, async c =>
        {
            var assistant = w.FindExtender(AssistantId);
            if (assistant == null) return;
            var wizard = AssistantWizard.Create();
            if (!await c.RunWizardAsync(wizard)) return;
            var view = await w.NewDocumentAsync();
            if (view?.FlowsheetObject == null) return;
            (assistant as IExtender4)?.SetParameter(AssistantWizard.PromptParameter, AssistantWizard.Description(wizard));
            assistant.SetFlowsheet(view.FlowsheetObject);
            assistant.Run();
        }, () => w.FindExtender(AssistantId) != null));

        WelcomeCatalog.Register(new AvaloniaCardHandler(WelcomeCatalog.CompoundsData, async _ =>
        {
            var choice = await WelcomeChooser.ShowAsync(w, L10n.T("Compounds and Data"),
                L10n.T("What do you want to create or manage?"),
                new WelcomeChooser.Option(Glyph.Flask, L10n.T("Create New Compound with Wizard"),
                    L10n.T("Enter the structure and the data of a compound, and estimate the properties that are missing.")),
                new WelcomeChooser.Option(Glyph.Solid, L10n.T("Quick Create New Solid"),
                    L10n.T("Create a solid or a biomass compound from its composition.")),
                new WelcomeChooser.Option(Glyph.Drop, L10n.T("Quick Create New Black Oil"),
                    L10n.T("Create a black oil fluid from the gas and oil properties of a well test.")),
                new WelcomeChooser.Option(Glyph.Chart, L10n.T("Create New Data Regression Study"),
                    L10n.T("Fit interaction parameters to experimental phase equilibrium data.")),
                new WelcomeChooser.Option(Glyph.Open, L10n.T("Load Study from File"),
                    L10n.T("Open a data regression study that you saved before.")),
                new WelcomeChooser.Option(Glyph.Database, L10n.T("Manage User Databases..."),
                    L10n.T("Add, edit or remove the compounds of your own databases.")));
            switch (choice)
            {
                case 0: new CompoundCreatorWindow().Show(w); break;
                case 1: new BiomassCompoundCreatorWindow().Show(w); break;
                case 2: new BlackOilCompoundCreatorWindow().Show(w); break;
                case 3: w.OpenRegression(loadFromFile: false); break;
                case 4: w.OpenRegression(loadFromFile: true); break;
                case 5: await new DatabaseManagerWindow().ShowDialog(w); break;
            }
        }));
    }

    /// <summary>The open document of a flowsheet that the context opened or created (it is the active one then).</summary>
    private static FlowsheetView? ViewOf(MainWindow w, IFlowsheet? fs) =>
        fs != null && w.ActiveFlowsheet != null && ReferenceEquals(w.ActiveFlowsheet.FlowsheetObject, fs) ? w.ActiveFlowsheet : null;

    /// <summary>The vector glyphs of the options of the choosers, on a 24 x 24 grid.</summary>
    internal static class Glyph
    {
        public const string Open = "M3,6 L3,19 L20,19 L22,10 L7,10 L5,17 M3,6 L9,6 L11,8 L18,8 L18,10";
        public const string Examples = "M4,4 L10,4 L10,10 L4,10 Z M14,4 L20,4 L20,10 L14,10 Z M4,14 L10,14 L10,20 L4,20 Z M14,14 L20,14 L20,20 L14,20 Z";
        public const string Drawing = "M4,20 L4.5,16 L15.5,5 A2.1,2.1 0 0 1 19,8.5 L8,19.5 Z M14,6.5 L17.5,10";
        public const string Import = "M12,3 L12,15 M7,10 L12,15 L17,10 M4,17 L4,21 L20,21 L20,17";
        public const string Flask = "M9,2 L15,2 M10,2 L10,9 L4,20 L20,20 L14,9 L14,2 M7,15 L17,15";
        public const string Solid = "M12,3 L20,7.5 L20,16.5 L12,21 L4,16.5 L4,7.5 Z M4,7.5 L12,12 L20,7.5 M12,12 L12,21";
        public const string Drop = "M12,2 C12,2 5,10 5,15 A7,7 0 0 0 19,15 C19,10 12,2 12,2 Z";
        public const string Chart = "M4,4 L4,20 L20,20 M7,16 L11,11 L14,13 L19,7 M7,8 L7.01,8 M10,14 L10.01,14 M16,10 L16.01,10";
        public const string Database = "M4,6 A8,3 0 1 0 20,6 A8,3 0 1 0 4,6 Z M4,6 L4,18 A8,3 0 0 0 20,18 L20,6 M4,12 A8,3 0 0 0 20,12";
    }
}

/// <summary>A short dialog with a few options as tiles, for the cards that only choose where to start.</summary>
internal static class WelcomeChooser
{
    internal sealed record Option(string Glyph, string Title, string Description, string? Unavailable = null);

    /// <summary>Shows the options and returns the index of the one the user picks, or -1 when the user cancels.</summary>
    public static async Task<int> ShowAsync(Window owner, string title, string subtitle, params Option[] options)
    {
        int result = -1;
        var dlg = new Window
        {
            Title = title,
            Width = UiScale.Size(560),
            SizeToContent = SizeToContent.Height,
            CanResize = false,
            WindowStartupLocation = WindowStartupLocation.CenterOwner,
            ShowInTaskbar = false
        };
        IconHelper.ApplyWindowIcon(dlg);

        var panel = new StackPanel { Margin = new Thickness(24, 20, 24, 18), Spacing = 10 };
        var head = new TextBlock { Text = title, FontSize = UiScale.Font(18), FontWeight = FontWeight.SemiBold, TextWrapping = TextWrapping.Wrap };
        panel.Children.Add(head);
        var sub = new TextBlock { Text = subtitle, FontSize = UiScale.Font(13), Opacity = 0.7, TextWrapping = TextWrapping.Wrap, Margin = new Thickness(0, -6, 0, 6) };
        panel.Children.Add(sub);

        for (int i = 0; i < options.Length; i++)
        {
            var index = i;
            var o = options[i];
            var enabled = o.Unavailable == null;

            var icon = new global::Avalonia.Controls.Shapes.Path
            {
                Data = Geometry.Parse(o.Glyph),
                Stroke = new SolidColorBrush(Color.Parse("#2563EB")),
                StrokeThickness = 1.8,
                StrokeLineCap = PenLineCap.Round,
                StrokeJoin = PenLineJoin.Round,
                Width = UiScale.Size(22),
                Height = UiScale.Size(22),
                Stretch = Stretch.Uniform,
                HorizontalAlignment = HorizontalAlignment.Center,
                VerticalAlignment = VerticalAlignment.Center
            };
            var circle = new Border
            {
                Width = UiScale.Size(40),
                Height = UiScale.Size(40),
                CornerRadius = new CornerRadius(20),
                VerticalAlignment = VerticalAlignment.Center,
                Child = icon
            };
            circle[!Border.BackgroundProperty] = circle.GetResourceObservable("WelcomeIconCircle").ToBinding();

            var texts = new StackPanel { Spacing = 2, VerticalAlignment = VerticalAlignment.Center, Margin = new Thickness(14, 0, 0, 0) };
            texts.Children.Add(new TextBlock { Text = o.Title, FontSize = UiScale.Font(14), FontWeight = FontWeight.SemiBold, TextWrapping = TextWrapping.Wrap });
            texts.Children.Add(new TextBlock { Text = o.Description, FontSize = UiScale.Font(12), Opacity = 0.75, TextWrapping = TextWrapping.Wrap });
            if (!enabled)
                texts.Children.Add(new TextBlock { Text = o.Unavailable, FontSize = UiScale.Font(12), Foreground = new SolidColorBrush(Color.Parse("#B45309")), TextWrapping = TextWrapping.Wrap });

            var grid = new Grid { ColumnDefinitions = new ColumnDefinitions("Auto,*") };
            grid.Children.Add(circle);
            Grid.SetColumn(texts, 1);
            grid.Children.Add(texts);

            var tile = new Border
            {
                Padding = new Thickness(14, 10),
                CornerRadius = new CornerRadius(8),
                BorderThickness = new Thickness(1),
                Child = grid,
                Opacity = enabled ? 1 : 0.6,
                Cursor = enabled ? new Cursor(StandardCursorType.Hand) : Cursor.Default
            };
            tile[!Border.BorderBrushProperty] = tile.GetResourceObservable("WelcomeCardBorder").ToBinding();
            tile[!Border.BackgroundProperty] = tile.GetResourceObservable("WelcomeCardBackground").ToBinding();
            if (enabled)
            {
                tile.PointerEntered += (_, _) => tile.BorderBrush = new SolidColorBrush(Color.Parse("#3B82F6"));
                tile.PointerExited += (_, _) => tile[!Border.BorderBrushProperty] = tile.GetResourceObservable("WelcomeCardBorder").ToBinding();
                tile.PointerReleased += (_, e) =>
                {
                    if (e.InitialPressMouseButton != MouseButton.Left) return;
                    result = index;
                    dlg.Close();
                };
            }
            panel.Children.Add(tile);
        }

        var cancel = new Button { Content = L10n.T("Cancel"), MinWidth = 90, IsCancel = true, HorizontalAlignment = HorizontalAlignment.Right, Margin = new Thickness(0, 6, 0, 0) };
        cancel.Classes.Add("dialog");
        cancel.Click += (_, _) => dlg.Close();
        panel.Children.Add(cancel);

        dlg.Content = panel;
        await dlg.ShowDialog(owner);
        return result;
    }
}
