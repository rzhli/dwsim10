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
using System.Drawing;
using System.IO;
using System.Linq;
using System.Windows.Forms;
using DWSIM.ExtensionMethods;
using DWSIM.Localization;

namespace DWSIM.Extensions.SolidCraft
{
    /// <summary>
    /// The fields of the document forms (Petrobras N-381, ISO 7200) that the drawings and the reports share: the project,
    /// the people and the revision, the contractor of field 18, the earlier revisions and the footer, and the form of the
    /// reports. It edits the options it is given; <see cref="Edit"/> edits the saved settings.
    /// </summary>
    public partial class DocumentFormDialog : Form
    {
        readonly ExportOptions Options;

        public DocumentFormDialog(ExportOptions options)
        {
            Options = options ?? new ExportOptions();
            InitializeComponent();
        }

        /// <summary>The buttons of the forms of the reports, in the order of <see cref="CadTools.ReportForms"/>.</summary>
        RadioButton[] ReportFormButtons => new[] { rbFormNone, rbFormN381, rbFormIso };

        /// <summary>Edits the saved settings of the CAD tools and keeps them when the user confirms; returns true then.</summary>
        public static bool Edit(IWin32Window owner)
        {
            var o = ExportOptions.Load();
            using (var dialog = new DocumentFormDialog(o))
            {
                if (dialog.ShowDialog(owner) != DialogResult.OK) return false;
            }
            CadExport.Options = o;
            return true;
        }

        private void DocumentFormDialog_Load(object sender, EventArgs e)
        {
            using (var icon = typeof(DocumentFormDialog).Assembly.GetManifestResourceStream("DWSIM.Extensions.SolidCraft.Sheets.ico"))
                if (icon != null) Icon = new Icon(icon);
            var o = Options;
            var form = Math.Max(0, Array.FindIndex(CadTools.ReportForms, s => string.Equals(s, o.ReportForm, StringComparison.OrdinalIgnoreCase)));
            ReportFormButtons[form].Checked = true;
            // the usual values come as suggestions, and another can be typed
            tbStatus.AutoCompleteCustomSource.AddRange(CadTools.Statuses);
            tbConfidentiality.AutoCompleteCustomSource.AddRange(CadTools.Confidentialities);

            tbOwner.Text = o.DrawingOwner ?? "";
            tbProjectNumber.Text = o.ProjectNumber ?? "";
            tbClient.Text = o.Client ?? "";
            tbProgram.Text = o.Program ?? "";
            tbArea.Text = o.Area ?? "";
            tbDepartment.Text = o.Department ?? "";
            tbChangeRequest.Text = o.ChangeRequest ?? "";
            tbConfidentiality.Text = o.Confidentiality ?? "";
            tbFree.Text = o.FreeField ?? "";
            tbLogo.Text = o.Logo ?? "";
            tbPreparedBy.Text = o.PreparedBy ?? "";
            tbCheckedBy.Text = o.CheckedBy ?? "";
            tbApprovedBy.Text = o.ApprovedBy ?? "";
            tbRevision.Text = o.Revision ?? "";
            tbStatus.Text = o.Status ?? "";
            tbRevisionText.Text = o.RevisionText ?? "";
            tbContractor.Text = o.Contractor ?? "";
            tbContract.Text = o.Contract ?? "";
            tbResponsible.Text = o.Responsible ?? "";
            tbRegistration.Text = o.Registration ?? "";
            tbContractorNumber.Text = o.ContractorNumber ?? "";
            tbFooter.Text = o.Footer ?? "";
            foreach (var row in CadTools.EarlierRevisionRows(o)) dgvRevisions.Rows.Add(row.Cast<object>().ToArray());
            this.ChangeDefaultFont();
        }

        private void btnLogo_Click(object sender, EventArgs e)
        {
            using (var dialog = new OpenFileDialog { Filter = "Drawings and pictures (*.dxf, *.dwg, *.png, *.jpg, *.bmp)|*.dxf;*.dwg;*.png;*.jpg;*.jpeg;*.bmp", Title = L10n.T("The logo for the title block") })
            {
                try
                {
                    var folder = Path.GetDirectoryName(tbLogo.Text);
                    if (Directory.Exists(folder)) dialog.InitialDirectory = folder;
                }
                catch (Exception) { }
                if (dialog.ShowDialog(this) == DialogResult.OK) tbLogo.Text = dialog.FileName;
            }
        }

        private void btnOK_Click(object sender, EventArgs e)
        {
            var logo = tbLogo.Text.Trim();
            if (logo.Length > 0 && !File.Exists(logo))
            {
                MessageBox.Show(this, L10n.T("The logo was not found: {0}", logo), Text, MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            var o = Options;
            o.ReportForm = CadTools.ReportForms[Math.Max(0, Array.FindIndex(ReportFormButtons, b => b.Checked))];
            o.DrawingOwner = tbOwner.Text.Trim();
            o.ProjectNumber = tbProjectNumber.Text.Trim();
            o.Client = tbClient.Text.Trim();
            o.Program = tbProgram.Text.Trim();
            o.Area = tbArea.Text.Trim();
            o.Department = tbDepartment.Text.Trim();
            o.ChangeRequest = tbChangeRequest.Text.Trim();
            o.Confidentiality = tbConfidentiality.Text.Trim();
            o.FreeField = tbFree.Text.Trim();
            o.Logo = logo;
            o.PreparedBy = tbPreparedBy.Text.Trim();
            o.CheckedBy = tbCheckedBy.Text.Trim();
            o.ApprovedBy = tbApprovedBy.Text.Trim();
            o.Revision = tbRevision.Text.Trim();
            o.Status = tbStatus.Text.Trim();
            o.RevisionText = tbRevisionText.Text.Trim();
            o.Contractor = tbContractor.Text.Trim();
            o.Contract = tbContract.Text.Trim();
            o.Responsible = tbResponsible.Text.Trim();
            o.Registration = tbRegistration.Text.Trim();
            o.ContractorNumber = tbContractorNumber.Text.Trim();
            o.Footer = tbFooter.Text.Trim();
            CadTools.SetEarlierRevisions(o, dgvRevisions.Rows.Cast<DataGridViewRow>().Where(r => !r.IsNewRow)
                .Select(r => r.Cells.Cast<DataGridViewCell>().Select(c => Convert.ToString(c.Value) ?? "").ToArray()));
            DialogResult = DialogResult.OK;
            Close();
        }
    }
}
