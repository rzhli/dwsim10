using System;
using System.Collections.Generic;
using System.Linq;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Controls.Templates;
using Avalonia.Layout;
using Avalonia.Media;
using DWSIM.Interfaces;
using DWSIM.Localization;
using DWSIM.SharedClasses.PlantSystems;

namespace DWSIM.UI.Desktop.Avalonia;

/// <summary>
/// The systems of the plant: the main process and the auxiliary systems, how the flowsheet shows them, and the
/// system and area of each object. DWSIM can propose a system for the objects it recognises; the user reviews the
/// proposals before they apply. Every change is saved with the flowsheet at once.
/// </summary>
public sealed class PlantSystemsWindow : Window
{
    private sealed class SysRow
    {
        public string Id { get; set; } = "";
        public string Code { get; set; } = "";
        public string Name { get; set; } = "";
        public string Kind { get; set; } = "";
        public string Colour { get; set; } = "";
        public int Count { get; set; }
        public IBrush Swatch => new SolidColorBrush(ParseColour(Colour));
    }

    private sealed class ObjRow
    {
        public string Name { get; set; } = "";
        public string Tag { get; set; } = "";
        public string Type { get; set; } = "";
        public string SystemId { get; set; } = "";
        public string Area { get; set; } = "";
    }

    private sealed class PropRow
    {
        public bool Apply { get; set; } = true;
        public PlantSystemProposal Proposal { get; set; } = new();
        public string Tag { get; set; } = "";
        public string SystemName { get; set; } = "";
        public string Reason { get; set; } = "";
    }

    private readonly IFlowsheet _fs;
    private readonly Action? _changed;
    private readonly DataGrid _systems = new();
    private readonly DataGrid _objects = new();
    private readonly DataGrid _proposals = new();
    private readonly ComboBox _filter = new() { MinWidth = 220 };
    private readonly RadioButton _viewOff = new() { Content = "Hide the systems", GroupName = "PlantSystemsView" };
    private readonly RadioButton _viewColour = new() { Content = "Colour by system", GroupName = "PlantSystemsView" };
    private readonly RadioButton _viewFocus = new() { Content = "Show one system", GroupName = "PlantSystemsView" };
    private readonly ComboBox _focus = new() { MinWidth = 220 };
    private readonly Border _proposalPanel = new() { IsVisible = false };
    private readonly TextBlock _proposalNote = new() { TextWrapping = TextWrapping.Wrap, Opacity = 0.8 };
    private readonly TextBlock _documentsNote = new() { TextWrapping = TextWrapping.Wrap, Opacity = 0.8, IsVisible = false };
    private List<SysRow> _sysRows = new();
    private bool _loading;

    public PlantSystemsWindow(IFlowsheet fs, Action? changed)
    {
        _fs = fs;
        _changed = changed;
        Title = L10n.T("Plant systems");
        Width = 980;
        Height = 720;
        WindowStartupLocation = WindowStartupLocation.CenterOwner;
        IconHelper.ApplyWindowIcon(this);

        // systems
        _systems.AutoGenerateColumns = false;
        _systems.CanUserSortColumns = false;
        _systems.HeadersVisibility = DataGridHeadersVisibility.Column;
        _systems.GridLinesVisibility = DataGridGridLinesVisibility.Horizontal;
        _systems.Height = 200;
        _systems.Columns.Add(new DataGridTemplateColumn
        {
            Header = "Colour",
            Width = new DataGridLength(84),
            CellTemplate = new FuncDataTemplate<SysRow>((row, _) =>
            {
                var b = new Button { Width = 40, Height = 20, Padding = new Thickness(0), Background = row?.Swatch, BorderBrush = Brushes.Gray, BorderThickness = new Thickness(1) };
                ToolTip.SetTip(b, L10n.T("Choose the colour of the system."));
                b.Click += (_, _) => { if (row != null) PickColour(row, b); };
                return b;
            })
        });
        _systems.Columns.Add(new DataGridTextColumn { Header = "Code", Binding = new global::Avalonia.Data.Binding(nameof(SysRow.Code)), Width = new DataGridLength(80) });
        _systems.Columns.Add(new DataGridTextColumn { Header = "Name", Binding = new global::Avalonia.Data.Binding(nameof(SysRow.Name)), Width = new DataGridLength(1, DataGridLengthUnitType.Star) });
        _systems.Columns.Add(new DataGridTextColumn { Header = "Kind", Binding = new global::Avalonia.Data.Binding(nameof(SysRow.Kind)), Width = new DataGridLength(200), IsReadOnly = true });
        _systems.Columns.Add(new DataGridTextColumn { Header = "Objects", Binding = new global::Avalonia.Data.Binding(nameof(SysRow.Count)), Width = new DataGridLength(80), IsReadOnly = true });
        _systems.CellEditEnded += (_, e) => { if (e.Row.DataContext is SysRow r) EditSystem(r); };

        var add = new Button { Content = "Add System" };
        add.Classes.Add("panel");
        var addMenu = new ContextMenu();
        foreach (PlantSystemKind kind in Enum.GetValues(typeof(PlantSystemKind)))
        {
            if (kind == PlantSystemKind.Process) continue;
            var k = kind;
            var mi = new MenuItem { Header = PlantSystemSet.DefaultName(k) };
            mi.Click += (_, _) => Change(s => s.Add(k));
            addMenu.Items.Add(mi);
        }
        add.Click += (_, _) => addMenu.Open(add);
        var remove = new Button { Content = "Remove System" };
        remove.Classes.Add("panel");
        ToolTip.SetTip(remove, L10n.T("Removes the selected system. Its objects go back to the main process."));
        remove.Click += (_, _) =>
        {
            if (_systems.SelectedItem is SysRow r && r.Id != PlantSystemSet.ProcessId) Change(s => s.Remove(_fs, r.Id));
        };
        var saveSystem = new Button { Content = "Save as Simulation..." };
        saveSystem.Classes.Add("panel");
        ToolTip.SetTip(saveSystem, L10n.T("Saves the selected system as a simulation of its own: its objects and the streams that cross its boundary, with their conditions."));
        saveSystem.Click += async (_, _) => await SaveSystemAsync();
        var documents = new Button { Content = "Make the Documents", IsEnabled = PlantSystemDocuments.Available };
        documents.Classes.Add("panel");
        ToolTip.SetTip(documents, L10n.T("Makes the PFD, the P&ID, the data sheets and the equipment drawings of the selected system with CADCraft, and saves the system as a simulation, in a folder of its own beside the other drawings."));
        documents.Click += async (_, _) => await MakeDocumentsAsync(documents);
        var wizard = new Button { Content = "Add Auxiliary Systems...", IsVisible = PlantSystemWizard.Available };
        wizard.Classes.Add("panel");
        ToolTip.SetTip(wizard, L10n.T("Opens the wizard that adds relief, drainage, effluent treatment and utility systems to the plant."));
        wizard.Click += async (_, _) =>
        {
            try
            {
                if (await PlantSystemWizard.ShowAsync(this, _fs)) { _changed?.Invoke(); Reload(); }
            }
            catch (Exception ex) { Note(L10n.T("The Auxiliary Systems wizard failed: {0}", ex.Message)); }
        };
        var systemsButtons = new StackPanel { Orientation = Orientation.Horizontal, Spacing = 8, Children = { add, remove, saveSystem, documents, wizard } };

        // view
        _viewOff.IsCheckedChanged += (_, _) => { if (_viewOff.IsChecked == true) SetView(PlantSystemView.Off); };
        _viewColour.IsCheckedChanged += (_, _) => { if (_viewColour.IsChecked == true) SetView(PlantSystemView.Colour); };
        _viewFocus.IsCheckedChanged += (_, _) => { if (_viewFocus.IsChecked == true) SetView(PlantSystemView.Focus); };
        _focus.SelectionChanged += (_, _) => { if (!_loading && _viewFocus.IsChecked == true) SetView(PlantSystemView.Focus); };
        var viewRow = new StackPanel { Orientation = Orientation.Horizontal, Spacing = 16 };
        foreach (var c in new Control[] { _viewOff, _viewColour, _viewFocus, _focus })
        {
            c.VerticalAlignment = VerticalAlignment.Center;
            viewRow.Children.Add(c);
        }

        // objects
        _objects.AutoGenerateColumns = false;
        _objects.CanUserSortColumns = true;
        _objects.HeadersVisibility = DataGridHeadersVisibility.Column;
        _objects.GridLinesVisibility = DataGridGridLinesVisibility.Horizontal;
        _objects.Columns.Add(new DataGridTextColumn { Header = "Object", Binding = new global::Avalonia.Data.Binding(nameof(ObjRow.Tag)), Width = new DataGridLength(180), IsReadOnly = true });
        _objects.Columns.Add(new DataGridTextColumn { Header = "Type", Binding = new global::Avalonia.Data.Binding(nameof(ObjRow.Type)), Width = new DataGridLength(220), IsReadOnly = true });
        _objects.Columns.Add(new DataGridTemplateColumn
        {
            Header = "System",
            Width = new DataGridLength(1, DataGridLengthUnitType.Star),
            CellTemplate = new FuncDataTemplate<ObjRow>((row, _) =>
            {
                var cb = new ComboBox { HorizontalAlignment = HorizontalAlignment.Stretch, ItemsSource = _sysRows.Select(r => r.Code + "  " + r.Name).ToList() };
                if (row != null) cb.SelectedIndex = Math.Max(0, _sysRows.FindIndex(r => r.Id.Equals(row.SystemId, StringComparison.OrdinalIgnoreCase)));
                cb.SelectionChanged += (_, _) =>
                {
                    if (_loading || row == null || cb.SelectedIndex < 0 || cb.SelectedIndex >= _sysRows.Count) return;
                    var id = _sysRows[cb.SelectedIndex].Id;
                    if (id.Equals(row.SystemId, StringComparison.OrdinalIgnoreCase)) return;
                    row.SystemId = id;
                    Change(s => s.Assign(_fs, new[] { row.Name }, id), reloadObjects: false);
                };
                return cb;
            })
        });
        _objects.Columns.Add(new DataGridTextColumn { Header = "Area or unit", Binding = new global::Avalonia.Data.Binding(nameof(ObjRow.Area)), Width = new DataGridLength(160) });
        _objects.CellEditEnded += (_, e) =>
        {
            if (e.Row.DataContext is ObjRow r) Change(s => s.SetArea(_fs, new[] { r.Name }, r.Area), reloadObjects: false);
        };
        _filter.SelectionChanged += (_, _) => { if (!_loading) LoadObjects(); };

        var propose = new Button { Content = "Propose Systems" };
        propose.Classes.Add("panel");
        ToolTip.SetTip(propose, L10n.T("Lists the objects that DWSIM recognises as parts of an auxiliary system. Nothing changes until you apply them."));
        propose.Click += (_, _) => ShowProposals();
        var filterRow = new DockPanel();
        var filterLabel = new TextBlock { Text = "Show", VerticalAlignment = VerticalAlignment.Center, Margin = new Thickness(0, 0, 8, 0) };
        DockPanel.SetDock(filterLabel, global::Avalonia.Controls.Dock.Left);
        DockPanel.SetDock(_filter, global::Avalonia.Controls.Dock.Left);
        DockPanel.SetDock(propose, global::Avalonia.Controls.Dock.Right);
        filterRow.Children.Add(filterLabel);
        filterRow.Children.Add(_filter);
        filterRow.Children.Add(propose);
        filterRow.Children.Add(new Control());

        // proposals
        _proposals.AutoGenerateColumns = false;
        _proposals.HeadersVisibility = DataGridHeadersVisibility.Column;
        _proposals.GridLinesVisibility = DataGridGridLinesVisibility.Horizontal;
        _proposals.Height = 170;
        _proposals.Columns.Add(new DataGridTemplateColumn
        {
            Header = "Apply",
            Width = new DataGridLength(84),
            CellTemplate = new FuncDataTemplate<PropRow>((row, _) =>
            {
                var c = new CheckBox { IsChecked = row?.Apply ?? false, HorizontalAlignment = HorizontalAlignment.Center };
                c.IsCheckedChanged += (_, _) => { if (row != null) row.Apply = c.IsChecked == true; };
                return c;
            })
        });
        _proposals.Columns.Add(new DataGridTextColumn { Header = "Object", Binding = new global::Avalonia.Data.Binding(nameof(PropRow.Tag)), Width = new DataGridLength(180), IsReadOnly = true });
        _proposals.Columns.Add(new DataGridTextColumn { Header = "Proposed system", Binding = new global::Avalonia.Data.Binding(nameof(PropRow.SystemName)), Width = new DataGridLength(220), IsReadOnly = true });
        _proposals.Columns.Add(new DataGridTextColumn { Header = "Reason", Binding = new global::Avalonia.Data.Binding(nameof(PropRow.Reason)), Width = new DataGridLength(1, DataGridLengthUnitType.Star), IsReadOnly = true });
        var applyProposals = new Button { Content = "Apply the Checked Proposals" };
        applyProposals.Classes.Add("panel");
        applyProposals.Click += (_, _) =>
        {
            var chosen = (_proposals.ItemsSource as IEnumerable<PropRow>)?.Where(r => r.Apply).Select(r => r.Proposal).ToList() ?? new List<PlantSystemProposal>();
            _proposalPanel.IsVisible = false;
            if (chosen.Count > 0) Change(s => s.Apply(_fs, chosen));
        };
        var closeProposals = new Button { Content = "Cancel" };
        closeProposals.Classes.Add("panel");
        closeProposals.Click += (_, _) => _proposalPanel.IsVisible = false;
        var proposalStack = new StackPanel { Spacing = 6 };
        proposalStack.Children.Add(_proposalNote);
        proposalStack.Children.Add(_proposals);
        proposalStack.Children.Add(new StackPanel { Orientation = Orientation.Horizontal, Spacing = 8, Children = { applyProposals, closeProposals } });
        _proposalPanel.Child = proposalStack;
        _proposalPanel.Padding = new Thickness(8);
        _proposalPanel.BorderBrush = Brushes.Gray;
        _proposalPanel.BorderThickness = new Thickness(1);
        _proposalPanel.CornerRadius = new CornerRadius(4);

        var close = new Button { Content = "Close", MinWidth = 90, IsCancel = true, IsDefault = true };
        close.Classes.Add("dialog");
        close.Click += (_, _) => Close();

        var top = new StackPanel { Margin = new Thickness(12, 10, 12, 6), Spacing = 8 };
        top.Children.Add(Heading("Systems"));
        top.Children.Add(new TextBlock
        {
            Text = L10n.T("The main process holds every object that isn't in an auxiliary system. Documents and views can show each system on its own."),
            TextWrapping = TextWrapping.Wrap, FontSize = DWSIM.UI.Shared.Avalonia.UiScale.Font(11), Opacity = 0.75
        });
        top.Children.Add(_systems);
        top.Children.Add(systemsButtons);
        top.Children.Add(_documentsNote);
        top.Children.Add(Heading("View on the flowsheet and in 3D"));
        top.Children.Add(viewRow);
        top.Children.Add(Heading("Objects"));
        top.Children.Add(filterRow);
        top.Children.Add(_proposalPanel);

        var bottom = new DockPanel { Margin = new Thickness(12, 6, 16, 12) };
        var rightButtons = new StackPanel { Orientation = Orientation.Horizontal, Spacing = 8, Children = { close } };
        DockPanel.SetDock(rightButtons, global::Avalonia.Controls.Dock.Right);
        bottom.Children.Add(rightButtons);
        bottom.Children.Add(new Control());

        var root = new DockPanel();
        DockPanel.SetDock(top, global::Avalonia.Controls.Dock.Top);
        DockPanel.SetDock(bottom, global::Avalonia.Controls.Dock.Bottom);
        root.Children.Add(top);
        root.Children.Add(bottom);
        root.Children.Add(new Border { Child = _objects, Margin = new Thickness(12, 0, 12, 0) });
        Content = root;

        Reload();
    }

    private static TextBlock Heading(string text) =>
        new() { Text = text, FontWeight = FontWeight.SemiBold, Margin = new Thickness(0, 4, 0, 0) };

    private static Color ParseColour(string text)
    {
        return Color.TryParse(string.IsNullOrWhiteSpace(text) ? "#808080" : text, out var c) ? c : Colors.Gray;
    }

    private void Change(Action<PlantSystemSet> action, bool reloadObjects = true)
    {
        try { _fs.RegisterSnapshot(DWSIM.Interfaces.Enums.SnapshotType.ObjectLayout); } catch { }
        PlantSystemSet.Change(_fs, action);
        _changed?.Invoke();
        if (reloadObjects) Reload();
        else LoadSystems();
    }

    private void Reload()
    {
        LoadSystems();
        LoadView();
        LoadObjects();
    }

    private void LoadSystems()
    {
        _loading = true;
        var set = PlantSystemSet.Load(_fs);
        var counts = set.CountMembers(_fs);
        var selected = (_systems.SelectedItem as SysRow)?.Id;
        _sysRows = set.Systems.Select(s => new SysRow
        {
            Id = s.Id, Code = s.DisplayCode, Name = s.DisplayName, Kind = PlantSystemSet.DefaultName(s.Kind),
            Colour = s.DisplayColour, Count = counts.TryGetValue(s.Id, out var n) ? n : 0
        }).ToList();
        _systems.ItemsSource = _sysRows;
        if (selected != null) _systems.SelectedItem = _sysRows.FirstOrDefault(r => r.Id == selected);

        var filterItems = new List<string> { L10n.T("All systems") };
        filterItems.AddRange(_sysRows.Select(r => r.Code + "  " + r.Name));
        var fi = _filter.SelectedIndex;
        _filter.ItemsSource = filterItems;
        _filter.SelectedIndex = fi >= 0 && fi < filterItems.Count ? fi : 0;

        var focusItems = _sysRows.Select(r => r.Code + "  " + r.Name).ToList();
        _focus.ItemsSource = focusItems;
        var focusIndex = _sysRows.FindIndex(r => r.Id.Equals(set.Focus, StringComparison.OrdinalIgnoreCase));
        _focus.SelectedIndex = focusIndex >= 0 ? focusIndex : 0;
        _loading = false;
    }

    private void LoadView()
    {
        _loading = true;
        var set = PlantSystemSet.Load(_fs);
        _viewOff.IsChecked = set.View == PlantSystemView.Off;
        _viewColour.IsChecked = set.View == PlantSystemView.Colour;
        _viewFocus.IsChecked = set.View == PlantSystemView.Focus;
        _loading = false;
    }

    private void LoadObjects()
    {
        _loading = true;
        var set = PlantSystemSet.Load(_fs);
        string? only = _filter.SelectedIndex > 0 && _filter.SelectedIndex - 1 < _sysRows.Count ? _sysRows[_filter.SelectedIndex - 1].Id : null;
        _objects.ItemsSource = _fs.SimulationObjects.Values
            .Where(o => o.GraphicObject != null)
            .Select(o => new ObjRow
            {
                Name = o.Name, Tag = o.GraphicObject.Tag, Type = SafeType(o),
                SystemId = set.SystemIdOf(o.GraphicObject), Area = o.GraphicObject.PlantArea ?? ""
            })
            .Where(r => only == null || r.SystemId.Equals(only, StringComparison.OrdinalIgnoreCase))
            .OrderBy(r => r.Tag, StringComparer.CurrentCultureIgnoreCase)
            .ToList();
        _loading = false;
    }

    private static string SafeType(ISimulationObject o)
    {
        try { return o.GetDisplayName(); } catch { return o.GetType().Name; }
    }

    private void EditSystem(SysRow r)
    {
        if (_loading) return;
        Change(s =>
        {
            var sys = s.Find(r.Id);
            if (sys == null) return;
            // a name or code equal to the default stays empty, so that it follows the language and the kind
            sys.Name = r.Name.Trim() == PlantSystemSet.DefaultName(sys.Kind) ? "" : r.Name.Trim();
            sys.Code = r.Code.Trim() == PlantSystemSet.DefaultCode(sys.Kind) ? "" : r.Code.Trim();
        });
    }

    private void SetView(PlantSystemView view)
    {
        if (_loading) return;
        var focus = _focus.SelectedIndex >= 0 && _focus.SelectedIndex < _sysRows.Count ? _sysRows[_focus.SelectedIndex].Id : PlantSystemSet.ProcessId;
        Change(s => { s.View = view; s.Focus = view == PlantSystemView.Focus ? focus : ""; }, reloadObjects: false);
    }

    private void PickColour(SysRow row, Control anchor)
    {
        var picker = new ColorPicker { Width = 200, IsAlphaVisible = false, Color = ParseColour(row.Colour) };
        var ok = new Button { Content = "OK" };
        ok.Classes.Add("panel");
        var reset = new Button { Content = "Default" };
        reset.Classes.Add("panel");
        var panel = new StackPanel { Spacing = 8, Margin = new Thickness(8) };
        panel.Children.Add(picker);
        panel.Children.Add(new StackPanel { Orientation = Orientation.Horizontal, Spacing = 8, Children = { ok, reset } });
        var flyout = new Flyout { Content = panel };
        ok.Click += (_, _) =>
        {
            var c = picker.Color;
            flyout.Hide();
            Change(s => { var sys = s.Find(row.Id); if (sys != null) sys.Colour = $"#{c.R:X2}{c.G:X2}{c.B:X2}"; });
        };
        reset.Click += (_, _) =>
        {
            flyout.Hide();
            Change(s => { var sys = s.Find(row.Id); if (sys != null) sys.Colour = ""; });
        };
        flyout.ShowAt(anchor);
    }

    private SysRow? SelectedSystem()
    {
        if (_systems.SelectedItem is SysRow r) return r;
        Note(L10n.T("Select a system in the list first."));
        return null;
    }

    private void Note(string text)
    {
        _documentsNote.Text = text;
        _documentsNote.IsVisible = !string.IsNullOrEmpty(text);
    }

    private async System.Threading.Tasks.Task SaveSystemAsync()
    {
        var r = SelectedSystem();
        if (r == null) return;
        var file = await StorageProvider.SaveFilePickerAsync(new global::Avalonia.Platform.Storage.FilePickerSaveOptions
        {
            Title = L10n.T("Save the system as a simulation"),
            SuggestedFileName = r.Code + " - " + r.Name + ".dwxmz",
            DefaultExtension = "dwxmz",
            FileTypeChoices = new[] { new global::Avalonia.Platform.Storage.FilePickerFileType("DWSIM") { Patterns = new[] { "*.dwxmz", "*.dwxml" } } }
        });
        var path = file?.Path?.LocalPath;
        if (string.IsNullOrEmpty(path)) return;
        try
        {
            var n = PlantSystemExport.ToFile(_fs, r.Id, path);
            Note(L10n.N("{0} object saved to {1}.", "{0} objects saved to {1}.", n, n, path));
        }
        catch (Exception ex) { Note(L10n.T("The system couldn't be saved: {0}", ex.Message)); }
    }

    private async System.Threading.Tasks.Task MakeDocumentsAsync(Button button)
    {
        var r = SelectedSystem();
        if (r == null) return;
        button.IsEnabled = false;
        Note(L10n.T("Making the documents of {0}...", r.Name));
        try
        {
            var id = r.Id;
            var result = await System.Threading.Tasks.Task.Run(() => PlantSystemDocuments.Make(_fs, id));
            if (result == null) { Note(L10n.T("The CAD tools aren't loaded.")); return; }
            var text = L10n.N("{0} file in {1}.", "{0} files in {1}.", result.Files.Count, result.Files.Count, result.Folder);
            if (result.Errors.Count > 0) text += " " + string.Join(" ", result.Errors);
            Note(text);
            if (result.Files.Count > 0 && System.IO.Directory.Exists(result.Folder)) OpenFolder(result.Folder);
        }
        catch (Exception ex) { Note(L10n.T("The documents couldn't be made: {0}", ex.Message)); }
        finally { button.IsEnabled = true; }
    }

    private static void OpenFolder(string folder)
    {
        try
        {
            if (OperatingSystem.IsWindows())
                System.Diagnostics.Process.Start(new System.Diagnostics.ProcessStartInfo("explorer.exe", "\"" + folder + "\"") { UseShellExecute = false });
            else if (OperatingSystem.IsMacOS())
                System.Diagnostics.Process.Start(new System.Diagnostics.ProcessStartInfo("open", "\"" + folder + "\"") { UseShellExecute = false });
            else
                System.Diagnostics.Process.Start(new System.Diagnostics.ProcessStartInfo("xdg-open", folder) { UseShellExecute = false });
        }
        catch { }
    }

    private void ShowProposals()
    {
        var set = PlantSystemSet.Load(_fs);
        var rows = set.Propose(_fs).Select(p => new PropRow
        {
            Proposal = p,
            Tag = _fs.SimulationObjects.TryGetValue(p.ObjectName, out var o) ? o.GraphicObject.Tag : p.ObjectName,
            SystemName = (set.FindKind(p.Kind)?.DisplayName) ?? PlantSystemSet.DefaultName(p.Kind),
            Reason = p.Reason
        }).ToList();
        _proposals.ItemsSource = rows;
        _proposals.IsVisible = rows.Count > 0;
        _proposalNote.Text = rows.Count == 0
            ? L10n.T("DWSIM didn't find any object to propose: the objects it recognises are already in a system.")
            : L10n.N("DWSIM proposes a system for {0} object. Uncheck the ones you don't want and apply the rest.",
                     "DWSIM proposes a system for {0} objects. Uncheck the ones you don't want and apply the rest.", rows.Count, rows.Count);
        _proposalPanel.IsVisible = true;
    }
}
