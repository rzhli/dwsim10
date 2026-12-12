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
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Controls.Primitives;
using Avalonia.Layout;
using Avalonia.Media;
using Avalonia.Platform.Storage;
using DWSIM.Localization;
using DWSIM.UI.Shared.Avalonia;

namespace DWSIM.Extensions.SolidCraft
{
    /// <summary>
    /// The fields of the document forms (Petrobras N-381, ISO 7200) in the cross-platform interface: the project, the
    /// people and the revision, the contractor of field 18, the earlier revisions and the footer, and the form of the
    /// reports. It edits the options it is given; <see cref="EditAsync"/> edits the saved settings.
    /// </summary>
    public sealed class DocumentFormWindow : PlusWindow
    {
        readonly ExportOptions Options;
        ComboBox reportForm, confidentiality, status;
        TextBox owner, projectNumber, client, program, area, department, changeRequest, free, logo;
        TextBox preparedBy, checkedBy, approvedBy, revision, revisionText;
        TextBox contractor, contract, responsible, registration, contractorNumber, footer;
        StackPanel revisionRows;
        readonly List<TextBox[]> revisions = new List<TextBox[]>();
        TextBlock problem;

        public DocumentFormWindow(ExportOptions options)
        {
            Options = options ?? new ExportOptions();
            Title = "Document form";
            using (var icon = typeof(DocumentFormWindow).Assembly.GetManifestResourceStream("DWSIM.Extensions.SolidCraft.Sheets.ico"))
                if (icon != null) Icon = new WindowIcon(icon);
            Width = 760;
            SizeToContent = SizeToContent.Height;
            CanResize = false;
            Content = Build();
            ShowOptions(Options);
        }

        /// <summary>Edits the saved settings of the CAD tools and keeps them when the user confirms; returns true then.</summary>
        public static async Task<bool> EditAsync(object owner)
        {
            var o = ExportOptions.Load();
            var ok = await new DocumentFormWindow(o).ShowDialog<bool>(owner);
            if (ok) CadExport.Options = o;
            return ok;
        }

        static TextBlock Hint(string text) => new TextBlock { Text = text, TextWrapping = TextWrapping.Wrap, Foreground = Brushes.Gray, Margin = new Thickness(0, 0, 0, 6) };

        Control Build()
        {
            var root = new StackPanel { Margin = new Thickness(14, 12, 14, 12) };
            root.Children.Add(new TextBlock
            {
                Text = "The drawings of the CAD tools and the reports of the Process Safety tools fill their forms from these fields. The reports can use the forms of Petrobras N-381 (Annex A) or the document header of ISO 7200; the drawings take the form of the standard chosen in the CAD tool.",
                TextWrapping = TextWrapping.Wrap, Margin = new Thickness(0, 0, 0, 6)
            });

            reportForm = new ComboBox { ItemsSource = CadTools.ReportFormTexts, HorizontalAlignment = HorizontalAlignment.Stretch };
            root.Children.Add(CadToolWindow.Group("Reports", CadToolWindow.Pairs(("Form of the reports", reportForm, true))));

            owner = new TextBox(); projectNumber = new TextBox(); client = new TextBox(); program = new TextBox(); area = new TextBox();
            department = new TextBox(); changeRequest = new TextBox(); free = new TextBox(); logo = new TextBox();
            confidentiality = new ComboBox { ItemsSource = CadTools.Confidentialities, IsEditable = true, HorizontalAlignment = HorizontalAlignment.Stretch };
            root.Children.Add(CadToolWindow.Group("Project", CadToolWindow.Pairs(
                ("Company", owner, false), ("Project number", projectNumber, false),
                ("Client", client, false), ("Program", program, false),
                ("Area", area, false), ("Department", department, false),
                ("Change request", changeRequest, false), ("Confidentiality", confidentiality, false),
                ("Free field", free, true),
                ("Logo", CadToolWindow.PathRow(logo, BrowseLogo), true))));

            preparedBy = new TextBox(); checkedBy = new TextBox(); approvedBy = new TextBox(); revision = new TextBox(); revisionText = new TextBox();
            status = new ComboBox { ItemsSource = CadTools.Statuses, IsEditable = true, HorizontalAlignment = HorizontalAlignment.Stretch };
            root.Children.Add(CadToolWindow.Group("Revision and people", CadToolWindow.Pairs(
                ("Prepared by", preparedBy, false), ("Revision", revision, false),
                ("Checked by", checkedBy, false), ("Status", status, false),
                ("Approved by", approvedBy, false),
                ("Description of the revision", revisionText, true))));

            contractor = new TextBox(); contract = new TextBox(); responsible = new TextBox(); registration = new TextBox(); contractorNumber = new TextBox();
            root.Children.Add(CadToolWindow.Group("Contractor (field 18 of N-381)", CadToolWindow.Pairs(
                ("Company", contractor, false), ("Contract", contract, false),
                ("Technical responsible", responsible, false), ("Registration", registration, false),
                ("Contractor's number", contractorNumber, false))));

            // the earlier revisions: a row of boxes for each, with a button that removes it
            revisionRows = new StackPanel { Spacing = 4 };
            var head = RevisionGrid();
            string[] heads = { "Rev.", "Description", "Date", "By", "Checked", "Approved" };
            for (var i = 0; i < heads.Length; i++)
            {
                var t = new TextBlock { Text = heads[i], FontWeight = FontWeight.SemiBold };
                Grid.SetColumn(t, i);
                head.Children.Add(t);
            }
            var add = new Button { Content = "Add a revision", Margin = new Thickness(0, 4, 0, 0) };
            add.Click += (_, _) => AddRevision(new[] { "", "", "", "", "", "" });
            root.Children.Add(CadToolWindow.Group("Earlier revisions", new StackPanel
            {
                Children =
                {
                    Hint("The revisions before the current one, oldest first. The forms show them in the revision index (N-381 Figure A.1) and in the revision table of the drawings."),
                    head, revisionRows, add
                }
            }));

            footer = new TextBox { AcceptsReturn = true, TextWrapping = TextWrapping.Wrap, Height = 60 };
            root.Children.Add(CadToolWindow.Group("Footer of N-381", new StackPanel
            {
                Children = { Hint("The footer of the first sheet and of the legend of N-381 (4.3.3). When it is empty, the forms take the text of the standard."), footer }
            }));

            problem = new TextBlock { Foreground = Brushes.Firebrick, TextWrapping = TextWrapping.Wrap, IsVisible = false, Margin = new Thickness(0, 6, 0, 0) };
            root.Children.Add(problem);

            var ok = new Button { Content = "OK", IsDefault = true, MinWidth = 90 };
            ok.Classes.Add("dialog");
            ok.Click += (_, _) => Accept();
            var cancel = new Button { Content = "Cancel", IsCancel = true, MinWidth = 90 };
            cancel.Classes.Add("dialog");
            cancel.Click += (_, _) => Close(false);
            root.Children.Add(new StackPanel
            {
                Orientation = Orientation.Horizontal,
                HorizontalAlignment = HorizontalAlignment.Right,
                Spacing = 8,
                Margin = new Thickness(0, 10, 0, 0),
                Children = { cancel, ok }
            });
            // the dialog scrolls on a small screen
            return new ScrollViewer { Content = root, MaxHeight = 860, HorizontalScrollBarVisibility = ScrollBarVisibility.Disabled };
        }

        /// <summary>The columns of the revision rows: the revision, the description, the date and the three people, and the remove button.</summary>
        static Grid RevisionGrid() => new Grid { ColumnDefinitions = new ColumnDefinitions("50,*,90,70,70,70,Auto"), ColumnSpacing = 4 };

        void AddRevision(string[] values)
        {
            var g = RevisionGrid();
            var boxes = new TextBox[6];
            for (var i = 0; i < 6; i++)
            {
                boxes[i] = new TextBox { Text = i < values.Length ? values[i] : "" };
                Grid.SetColumn(boxes[i], i);
                g.Children.Add(boxes[i]);
            }
            var remove = new Button { Content = "✕", VerticalAlignment = VerticalAlignment.Center };
            ToolTip.SetTip(remove, "Remove this revision");
            remove.Click += (_, _) =>
            {
                revisions.Remove(boxes);
                revisionRows.Children.Remove(g);
            };
            Grid.SetColumn(remove, 6);
            g.Children.Add(remove);
            revisions.Add(boxes);
            revisionRows.Children.Add(g);
        }

        void ShowOptions(ExportOptions o)
        {
            reportForm.SelectedIndex = Math.Max(0, Array.FindIndex(CadTools.ReportForms, s => string.Equals(s, o.ReportForm, StringComparison.OrdinalIgnoreCase)));
            owner.Text = o.DrawingOwner ?? "";
            projectNumber.Text = o.ProjectNumber ?? "";
            client.Text = o.Client ?? "";
            program.Text = o.Program ?? "";
            area.Text = o.Area ?? "";
            department.Text = o.Department ?? "";
            changeRequest.Text = o.ChangeRequest ?? "";
            confidentiality.Text = o.Confidentiality ?? "";
            free.Text = o.FreeField ?? "";
            logo.Text = o.Logo ?? "";
            preparedBy.Text = o.PreparedBy ?? "";
            checkedBy.Text = o.CheckedBy ?? "";
            approvedBy.Text = o.ApprovedBy ?? "";
            revision.Text = o.Revision ?? "";
            status.Text = o.Status ?? "";
            revisionText.Text = o.RevisionText ?? "";
            contractor.Text = o.Contractor ?? "";
            contract.Text = o.Contract ?? "";
            responsible.Text = o.Responsible ?? "";
            registration.Text = o.Registration ?? "";
            contractorNumber.Text = o.ContractorNumber ?? "";
            footer.Text = o.Footer ?? "";
            foreach (var row in CadTools.EarlierRevisionRows(o)) AddRevision(row);
        }

        IStorageProvider Storage => TopLevel.GetTopLevel(this)?.StorageProvider;

        async Task BrowseLogo()
        {
            if (Storage == null) return;
            IStorageFolder start = null;
            try
            {
                var folder = Path.GetDirectoryName(logo.Text ?? "");
                if (Directory.Exists(folder)) start = await Storage.TryGetFolderFromPathAsync(folder);
            }
            catch (Exception) { }
            var picked = await Storage.OpenFilePickerAsync(new FilePickerOpenOptions
            {
                Title = "The logo for the title block",
                SuggestedStartLocation = start,
                FileTypeFilter = new[] { new FilePickerFileType(L10n.T("Drawings and pictures (DXF, DWG, PNG, JPEG, BMP)")) { Patterns = new[] { "*.dxf", "*.dwg", "*.png", "*.jpg", "*.jpeg", "*.bmp" } } }
            });
            var path = picked.FirstOrDefault()?.TryGetLocalPath();
            if (path != null) logo.Text = path;
        }

        static string T(TextBox b) => b.Text?.Trim() ?? "";

        void Accept()
        {
            var path = T(logo);
            if (path.Length > 0 && !File.Exists(path))
            {
                problem.Text = L10n.T("The logo was not found: {0}", path);
                problem.IsVisible = true;
                return;
            }
            var o = Options;
            o.ReportForm = CadTools.ReportForms[Math.Max(0, reportForm.SelectedIndex)];
            o.DrawingOwner = T(owner);
            o.ProjectNumber = T(projectNumber);
            o.Client = T(client);
            o.Program = T(program);
            o.Area = T(area);
            o.Department = T(department);
            o.ChangeRequest = T(changeRequest);
            o.Confidentiality = (confidentiality.SelectedIndex >= 0 ? CadTools.Confidentialities[confidentiality.SelectedIndex] : confidentiality.Text)?.Trim() ?? "";
            o.FreeField = T(free);
            o.Logo = path;
            o.PreparedBy = T(preparedBy);
            o.CheckedBy = T(checkedBy);
            o.ApprovedBy = T(approvedBy);
            o.Revision = T(revision);
            o.Status = (status.SelectedIndex >= 0 ? CadTools.Statuses[status.SelectedIndex] : status.Text)?.Trim() ?? "";
            o.RevisionText = T(revisionText);
            o.Contractor = T(contractor);
            o.Contract = T(contract);
            o.Responsible = T(responsible);
            o.Registration = T(registration);
            o.ContractorNumber = T(contractorNumber);
            o.Footer = T(footer);
            CadTools.SetEarlierRevisions(o, revisions.Select(r => r.Select(T).ToArray()));
            Close(true);
        }
    }
}
