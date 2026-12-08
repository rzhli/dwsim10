//    The actions of the New Simulation wizard in the cross-platform interface.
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
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Layout;
using Avalonia.Platform.Storage;
using DWSIM.Automation.DynamicRunner.Wizards;
using DWSIM.Interfaces;
using DWSIM.Localization;
using DWSIM.Thermodynamics.BaseClasses;
using DWSIM.Thermodynamics.PropertyPackages;
using DWSIM.UI.Shared.Avalonia;

namespace DWSIM.UI.Desktop.Avalonia;

/// <summary>
/// Runs the actions of the New Simulation wizard with the windows of the cross-platform interface: the importers
/// of compounds, the bulk pseudocompounds, the compound creator, and the editors of the property packages and of
/// the systems of units. The importers add the compounds to the flowsheet themselves, so the wizard only lists
/// and ticks them again when their window closes.
/// </summary>
internal sealed class NewSimulationActions : IWizardActionHost
{
    private readonly IFlowsheet _flowsheet;

    public NewSimulationActions(IFlowsheet flowsheet) => _flowsheet = flowsheet;

    /// <summary>Shows the New Simulation wizard over a flowsheet and returns the session, with the choice of the user.</summary>
    public static async Task<NewSimulationWizard> RunAsync(Window owner, IFlowsheet flowsheet, bool canShowExamples = true)
    {
        var s = NewSimulationWizard.Create(flowsheet, new NewSimulationActions(flowsheet), canShowExamples);
        if (flowsheet is DWSIM.FlowsheetBase.FlowsheetBase fb)
        {
            s.AddExternal = (template, x, y, tag) =>
            {
                var fresh = (IExternalUnitOperation)template.ReturnInstance(template.GetType().AssemblyQualifiedName);
                var id = fb.AddObjectToSurface(DWSIM.Interfaces.Enums.GraphicObjects.ObjectType.External, x, y, tag, "", fresh, false);
                return fb.SimulationObjects[id];
            };
        }
        await WelcomeWizardWindow.RunAsync(owner, s.Wizard);
        return s;
    }

    private static readonly HashSet<string> Supported = new(StringComparer.OrdinalIgnoreCase)
    {
        NewSimulationWizard.Actions.CompoundProperties,
        NewSimulationWizard.Actions.ImportThermo,
        NewSimulationWizard.Actions.ImportOnline,
        NewSimulationWizard.Actions.ImportJson,
        NewSimulationWizard.Actions.ImportThermoData,
        NewSimulationWizard.Actions.Petroleum,
        NewSimulationWizard.Actions.Unifac,
        NewSimulationWizard.Actions.ConfigurePackage,
        NewSimulationWizard.Actions.EditUnits,
    };

    public bool Supports(string actionId) => Supported.Contains(actionId);

    public async Task RunAsync(string actionId, WizardActionContext context)
    {
        var s = NewSimulationWizard.Of(context.Wizard);
        if (s == null || context.Owner is not Window owner) return;
        switch (actionId)
        {
            case NewSimulationWizard.Actions.CompoundProperties:
                if (s.FocusedCompound != null)
                {
                    await new CompoundPropertyEditorWindow(_flowsheet, s.FocusedCompound.Name).ShowDialog(owner);
                    s.CompoundsChanged();
                }
                break;
            case NewSimulationWizard.Actions.ImportThermo:
                await new CompoundImportChEDLWindow(_flowsheet).ShowDialog(owner);
                s.CompoundsChanged();
                break;
            case NewSimulationWizard.Actions.ImportOnline:
                await new CompoundImportOnlineWindow(_flowsheet).ShowDialog(owner);
                s.CompoundsChanged();
                break;
            case NewSimulationWizard.Actions.ImportThermoData:
                await new CompoundImportThermoDataWindow(_flowsheet).ShowDialog(owner);
                s.CompoundsChanged();
                break;
            case NewSimulationWizard.Actions.Petroleum:
                if (_flowsheet.PropertyPackages.Count == 0) s.AddPackage("Peng-Robinson (PR)");
                await new BulkPseudocompoundsWindow(_flowsheet).ShowDialog(owner);
                s.CompoundsChanged();
                break;
            case NewSimulationWizard.Actions.Unifac:
                await new CompoundCreatorWindow(_flowsheet).ShowDialog(owner);
                s.CompoundsChanged();
                break;
            case NewSimulationWizard.Actions.ImportJson:
                await ImportJsonAsync(owner, s);
                break;
            case NewSimulationWizard.Actions.ConfigurePackage:
                if (context.Argument is int row && s.PackageAt(row) is PropertyPackage pp)
                {
                    await ConfigureAsync(owner, pp);
                    s.PackagesChanged();
                }
                break;
            case NewSimulationWizard.Actions.EditUnits:
                // the editor starts on the system of units of the flowsheet, and the wizard picks the one it ends on
                if (s.SelectedUnits != null) _flowsheet.FlowsheetOptions.SelectedUnitSystem = s.SelectedUnits;
                await new UnitSystemEditorWindow(_flowsheet).ShowDialog(owner);
                s.UnitsChanged(_flowsheet.FlowsheetOptions.SelectedUnitSystem);
                break;
        }
    }

    private async Task ImportJsonAsync(Window owner, NewSimulationWizard s)
    {
        var files = await owner.StorageProvider.OpenFilePickerAsync(new FilePickerOpenOptions
        {
            AllowMultiple = false,
            FileTypeFilter = new[] { new FilePickerFileType(L10n.T("JSON File")) { Patterns = new[] { "*.json" } } },
        });
        var file = files.FirstOrDefault();
        if (file == null) return;
        string text;
        await using (var stream = await file.OpenReadAsync())
        using (var reader = new StreamReader(stream))
            text = await reader.ReadToEndAsync();
        var compound = Newtonsoft.Json.JsonConvert.DeserializeObject<ConstantProperties>(text);
        if (compound == null || string.IsNullOrEmpty(compound.Name)) return;
        s.AddCompound(compound);
    }

    private async Task ConfigureAsync(Window owner, PropertyPackage pp)
    {
        if (!pp.ImplementsCrossPlatformEditor)
        {
            await new PropertyPackageEditorWindow(_flowsheet, pp).ShowDialog(owner);
            return;
        }
        var panel = AvaloniaCommon.GetDefaultContainer();
        pp.PopulateCrossPlatformEditor(panel);
        var close = new Button { Content = L10n.T("Close"), MinWidth = 90, IsCancel = true };
        close.Classes.Add("dialog");
        var bottom = new StackPanel { Orientation = Orientation.Horizontal, HorizontalAlignment = HorizontalAlignment.Right, Margin = new Thickness(0, 8, 0, 0) };
        bottom.Children.Add(close);
        var root = new DockPanel { Margin = new Thickness(8) };
        DockPanel.SetDock(bottom, global::Avalonia.Controls.Dock.Bottom);
        root.Children.Add(bottom);
        root.Children.Add(new ScrollViewer { Content = panel });
        var window = new Window
        {
            Title = L10n.T("Edit '{0}' ({1})", pp.Tag, pp.ComponentName),
            Width = 620,
            Height = 460,
            WindowStartupLocation = WindowStartupLocation.CenterOwner,
            Content = root,
        };
        IconHelper.ApplyWindowIcon(window);
        close.Click += (_, _) => window.Close();
        await window.ShowDialog(owner);
    }
}
