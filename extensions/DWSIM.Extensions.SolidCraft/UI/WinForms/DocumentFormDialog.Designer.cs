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

namespace DWSIM.Extensions.SolidCraft
{
    partial class DocumentFormDialog
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null)) components.Dispose();
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            this.tlpRoot = new System.Windows.Forms.TableLayoutPanel();
            this.lblIntro = new System.Windows.Forms.Label();
            this.gbReports = new System.Windows.Forms.GroupBox();
            this.tlpReports = new System.Windows.Forms.TableLayoutPanel();
            this.lblReportForm = new System.Windows.Forms.Label();
            this.flpReportForm = new System.Windows.Forms.FlowLayoutPanel();
            this.rbFormNone = new System.Windows.Forms.RadioButton();
            this.rbFormN381 = new System.Windows.Forms.RadioButton();
            this.rbFormIso = new System.Windows.Forms.RadioButton();
            this.gbProject = new System.Windows.Forms.GroupBox();
            this.tlpProject = new System.Windows.Forms.TableLayoutPanel();
            this.lblOwner = new System.Windows.Forms.Label();
            this.tbOwner = new System.Windows.Forms.TextBox();
            this.lblProjectNumber = new System.Windows.Forms.Label();
            this.tbProjectNumber = new System.Windows.Forms.TextBox();
            this.lblClient = new System.Windows.Forms.Label();
            this.tbClient = new System.Windows.Forms.TextBox();
            this.lblProgram = new System.Windows.Forms.Label();
            this.tbProgram = new System.Windows.Forms.TextBox();
            this.lblArea = new System.Windows.Forms.Label();
            this.tbArea = new System.Windows.Forms.TextBox();
            this.lblDepartment = new System.Windows.Forms.Label();
            this.tbDepartment = new System.Windows.Forms.TextBox();
            this.lblChangeRequest = new System.Windows.Forms.Label();
            this.tbChangeRequest = new System.Windows.Forms.TextBox();
            this.lblConfidentiality = new System.Windows.Forms.Label();
            this.tbConfidentiality = new System.Windows.Forms.TextBox();
            this.lblFree = new System.Windows.Forms.Label();
            this.tbFree = new System.Windows.Forms.TextBox();
            this.lblLogo = new System.Windows.Forms.Label();
            this.tlpLogo = new System.Windows.Forms.TableLayoutPanel();
            this.gbPeople = new System.Windows.Forms.GroupBox();
            this.tlpPeople = new System.Windows.Forms.TableLayoutPanel();
            this.lblPreparedBy = new System.Windows.Forms.Label();
            this.tbPreparedBy = new System.Windows.Forms.TextBox();
            this.lblRevision = new System.Windows.Forms.Label();
            this.tbRevision = new System.Windows.Forms.TextBox();
            this.lblCheckedBy = new System.Windows.Forms.Label();
            this.tbCheckedBy = new System.Windows.Forms.TextBox();
            this.lblStatus = new System.Windows.Forms.Label();
            this.tbStatus = new System.Windows.Forms.TextBox();
            this.lblApprovedBy = new System.Windows.Forms.Label();
            this.tbApprovedBy = new System.Windows.Forms.TextBox();
            this.lblRevisionText = new System.Windows.Forms.Label();
            this.tbRevisionText = new System.Windows.Forms.TextBox();
            this.gbContractor = new System.Windows.Forms.GroupBox();
            this.tlpContractor = new System.Windows.Forms.TableLayoutPanel();
            this.lblContractor = new System.Windows.Forms.Label();
            this.tbContractor = new System.Windows.Forms.TextBox();
            this.lblContract = new System.Windows.Forms.Label();
            this.tbContract = new System.Windows.Forms.TextBox();
            this.lblResponsible = new System.Windows.Forms.Label();
            this.tbResponsible = new System.Windows.Forms.TextBox();
            this.lblRegistration = new System.Windows.Forms.Label();
            this.tbRegistration = new System.Windows.Forms.TextBox();
            this.lblContractorNumber = new System.Windows.Forms.Label();
            this.tbContractorNumber = new System.Windows.Forms.TextBox();
            this.tbLogo = new System.Windows.Forms.TextBox();
            this.btnLogo = new System.Windows.Forms.Button();
            this.gbRevisions = new System.Windows.Forms.GroupBox();
            this.tlpRevisions = new System.Windows.Forms.TableLayoutPanel();
            this.lblRevisionsHint = new System.Windows.Forms.Label();
            this.dgvRevisions = new System.Windows.Forms.DataGridView();
            this.colRev = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colDescription = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colDate = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colBy = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colChecked = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colApproved = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.gbFooter = new System.Windows.Forms.GroupBox();
            this.tlpFooter = new System.Windows.Forms.TableLayoutPanel();
            this.lblFooterHint = new System.Windows.Forms.Label();
            this.tbFooter = new System.Windows.Forms.TextBox();
            this.flpButtons = new System.Windows.Forms.FlowLayoutPanel();
            this.btnOK = new System.Windows.Forms.Button();
            this.btnCancel = new System.Windows.Forms.Button();
            this.tlpRoot.SuspendLayout();
            this.gbReports.SuspendLayout();
            this.tlpReports.SuspendLayout();
            this.flpReportForm.SuspendLayout();
            this.gbProject.SuspendLayout();
            this.tlpProject.SuspendLayout();
            this.tlpLogo.SuspendLayout();
            this.gbPeople.SuspendLayout();
            this.tlpPeople.SuspendLayout();
            this.gbContractor.SuspendLayout();
            this.tlpContractor.SuspendLayout();
            this.gbRevisions.SuspendLayout();
            this.tlpRevisions.SuspendLayout();
            this.gbFooter.SuspendLayout();
            this.tlpFooter.SuspendLayout();
            this.flpButtons.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvRevisions)).BeginInit();
            this.SuspendLayout();
            //
            // tlpRoot
            //
            this.tlpRoot.AutoScroll = true;
            this.tlpRoot.AutoSize = true;
            this.tlpRoot.ColumnCount = 1;
            this.tlpRoot.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tlpRoot.Controls.Add(this.lblIntro, 0, 0);
            this.tlpRoot.Controls.Add(this.gbReports, 0, 1);
            this.tlpRoot.Controls.Add(this.gbProject, 0, 2);
            this.tlpRoot.Controls.Add(this.gbPeople, 0, 3);
            this.tlpRoot.Controls.Add(this.gbContractor, 0, 4);
            this.tlpRoot.Controls.Add(this.gbRevisions, 0, 5);
            this.tlpRoot.Controls.Add(this.gbFooter, 0, 6);
            this.tlpRoot.Controls.Add(this.flpButtons, 0, 7);
            this.tlpRoot.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tlpRoot.Location = new System.Drawing.Point(0, 0);
            this.tlpRoot.Name = "tlpRoot";
            this.tlpRoot.Padding = new System.Windows.Forms.Padding(8);
            this.tlpRoot.RowCount = 8;
            this.tlpRoot.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.AutoSize));
            this.tlpRoot.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.AutoSize));
            this.tlpRoot.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.AutoSize));
            this.tlpRoot.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.AutoSize));
            this.tlpRoot.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.AutoSize));
            this.tlpRoot.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.AutoSize));
            this.tlpRoot.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.AutoSize));
            this.tlpRoot.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.AutoSize));
            this.tlpRoot.Size = new System.Drawing.Size(660, 760);
            this.tlpRoot.TabIndex = 0;
            //
            // lblIntro
            //
            this.lblIntro.AutoSize = true;
            this.lblIntro.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblIntro.Location = new System.Drawing.Point(11, 8);
            this.lblIntro.Margin = new System.Windows.Forms.Padding(3, 0, 3, 8);
            this.lblIntro.MaximumSize = new System.Drawing.Size(640, 0);
            this.lblIntro.Name = "lblIntro";
            this.lblIntro.Size = new System.Drawing.Size(640, 39);
            this.lblIntro.TabIndex = 0;
            this.lblIntro.Text = "The drawings of the CAD tools and the reports of the Process Safety tools fill their forms from these fields. The reports can use the forms of Petrobras N-381 (Annex A) or the document header of ISO 7200; the drawings take the form of the standard chosen in the CAD tool.";
            this.lblIntro.UseMnemonic = false;
            //
            // gbReports
            //
            this.gbReports.AutoSize = true;
            this.gbReports.Controls.Add(this.tlpReports);
            this.gbReports.Dock = System.Windows.Forms.DockStyle.Fill;
            this.gbReports.Location = new System.Drawing.Point(11, 60);
            this.gbReports.Name = "gbReports";
            this.gbReports.Size = new System.Drawing.Size(640, 110);
            this.gbReports.TabIndex = 1;
            this.gbReports.TabStop = false;
            this.gbReports.Text = "Reports";
            //
            // tlpReports
            //
            this.tlpReports.AutoSize = true;
            this.tlpReports.ColumnCount = 2;
            this.tlpReports.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.AutoSize));
            this.tlpReports.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tlpReports.Controls.Add(this.lblReportForm, 0, 0);
            this.tlpReports.Controls.Add(this.flpReportForm, 1, 0);
            this.tlpReports.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tlpReports.Location = new System.Drawing.Point(3, 16);
            this.tlpReports.Name = "tlpReports";
            this.tlpReports.RowCount = 1;
            this.tlpReports.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.AutoSize));
            this.tlpReports.Size = new System.Drawing.Size(634, 90);
            this.tlpReports.TabIndex = 0;
            //
            // lblReportForm
            //
            this.lblReportForm.Anchor = System.Windows.Forms.AnchorStyles.Left;
            this.lblReportForm.AutoSize = true;
            this.lblReportForm.Location = new System.Drawing.Point(3, 6);
            this.lblReportForm.Name = "lblReportForm";
            this.lblReportForm.Size = new System.Drawing.Size(100, 13);
            this.lblReportForm.TabIndex = 0;
            this.lblReportForm.Text = "Form of the reports";
            //
            // flpReportForm
            //
            this.flpReportForm.Anchor = System.Windows.Forms.AnchorStyles.Left;
            this.flpReportForm.AutoSize = true;
            this.flpReportForm.Controls.Add(this.rbFormNone);
            this.flpReportForm.Controls.Add(this.rbFormN381);
            this.flpReportForm.Controls.Add(this.rbFormIso);
            this.flpReportForm.Margin = new System.Windows.Forms.Padding(0);
            this.flpReportForm.WrapContents = false;
            this.flpReportForm.Location = new System.Drawing.Point(120, 3);
            this.flpReportForm.Name = "flpReportForm";
            this.flpReportForm.Size = new System.Drawing.Size(190, 29);
            this.flpReportForm.TabIndex = 1;
            //
            // rbFormNone
            //
            this.rbFormNone.AutoSize = true;
            this.rbFormNone.Location = new System.Drawing.Point(3, 3);
            this.rbFormNone.Name = "rbFormNone";
            this.rbFormNone.Size = new System.Drawing.Size(170, 17);
            this.rbFormNone.TabIndex = 0;
            this.rbFormNone.TabStop = true;
            this.rbFormNone.Text = "None (the layout of DWSIM)";
            this.rbFormNone.UseVisualStyleBackColor = true;
            //
            // rbFormN381
            //
            this.rbFormN381.AutoSize = true;
            this.rbFormN381.Location = new System.Drawing.Point(183, 3);
            this.rbFormN381.Name = "rbFormN381";
            this.rbFormN381.Size = new System.Drawing.Size(170, 17);
            this.rbFormN381.TabIndex = 1;
            this.rbFormN381.TabStop = true;
            this.rbFormN381.Text = "Petrobras N-381";
            this.rbFormN381.UseVisualStyleBackColor = true;
            //
            // rbFormIso
            //
            this.rbFormIso.AutoSize = true;
            this.rbFormIso.Location = new System.Drawing.Point(363, 3);
            this.rbFormIso.Name = "rbFormIso";
            this.rbFormIso.Size = new System.Drawing.Size(170, 17);
            this.rbFormIso.TabIndex = 2;
            this.rbFormIso.TabStop = true;
            this.rbFormIso.Text = "ISO 7200";
            this.rbFormIso.UseVisualStyleBackColor = true;
            //
            // gbProject
            //
            this.gbProject.AutoSize = true;
            this.gbProject.Controls.Add(this.tlpProject);
            this.gbProject.Dock = System.Windows.Forms.DockStyle.Fill;
            this.gbProject.Location = new System.Drawing.Point(11, 180);
            this.gbProject.Name = "gbProject";
            this.gbProject.Size = new System.Drawing.Size(640, 110);
            this.gbProject.TabIndex = 2;
            this.gbProject.TabStop = false;
            this.gbProject.Text = "Project";
            //
            // tlpProject
            //
            this.tlpProject.AutoSize = true;
            this.tlpProject.ColumnCount = 4;
            this.tlpProject.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.AutoSize));
            this.tlpProject.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.tlpProject.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.AutoSize));
            this.tlpProject.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.tlpProject.Controls.Add(this.lblOwner, 0, 0);
            this.tlpProject.Controls.Add(this.tbOwner, 1, 0);
            this.tlpProject.Controls.Add(this.lblProjectNumber, 2, 0);
            this.tlpProject.Controls.Add(this.tbProjectNumber, 3, 0);
            this.tlpProject.Controls.Add(this.lblClient, 0, 1);
            this.tlpProject.Controls.Add(this.tbClient, 1, 1);
            this.tlpProject.Controls.Add(this.lblProgram, 2, 1);
            this.tlpProject.Controls.Add(this.tbProgram, 3, 1);
            this.tlpProject.Controls.Add(this.lblArea, 0, 2);
            this.tlpProject.Controls.Add(this.tbArea, 1, 2);
            this.tlpProject.Controls.Add(this.lblDepartment, 2, 2);
            this.tlpProject.Controls.Add(this.tbDepartment, 3, 2);
            this.tlpProject.Controls.Add(this.lblChangeRequest, 0, 3);
            this.tlpProject.Controls.Add(this.tbChangeRequest, 1, 3);
            this.tlpProject.Controls.Add(this.lblConfidentiality, 2, 3);
            this.tlpProject.Controls.Add(this.tbConfidentiality, 3, 3);
            this.tlpProject.Controls.Add(this.lblFree, 0, 4);
            this.tlpProject.Controls.Add(this.tbFree, 1, 4);
            this.tlpProject.Controls.Add(this.lblLogo, 0, 5);
            this.tlpProject.Controls.Add(this.tlpLogo, 1, 5);
            this.tlpProject.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tlpProject.Location = new System.Drawing.Point(3, 16);
            this.tlpProject.Name = "tlpProject";
            this.tlpProject.RowCount = 6;
            this.tlpProject.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.AutoSize));
            this.tlpProject.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.AutoSize));
            this.tlpProject.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.AutoSize));
            this.tlpProject.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.AutoSize));
            this.tlpProject.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.AutoSize));
            this.tlpProject.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.AutoSize));
            this.tlpProject.Size = new System.Drawing.Size(634, 90);
            this.tlpProject.TabIndex = 0;
            this.tlpProject.SetColumnSpan(this.tbFree, 3);
            this.tlpProject.SetColumnSpan(this.tlpLogo, 3);
            //
            // lblOwner
            //
            this.lblOwner.Anchor = System.Windows.Forms.AnchorStyles.Left;
            this.lblOwner.AutoSize = true;
            this.lblOwner.Location = new System.Drawing.Point(3, 6);
            this.lblOwner.Name = "lblOwner";
            this.lblOwner.Size = new System.Drawing.Size(100, 13);
            this.lblOwner.TabIndex = 0;
            this.lblOwner.Text = "Company";
            //
            // tbOwner
            //
            this.tbOwner.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right)));
            this.tbOwner.Location = new System.Drawing.Point(120, 3);
            this.tbOwner.Name = "tbOwner";
            this.tbOwner.Size = new System.Drawing.Size(190, 21);
            this.tbOwner.TabIndex = 1;
            //
            // lblProjectNumber
            //
            this.lblProjectNumber.Anchor = System.Windows.Forms.AnchorStyles.Left;
            this.lblProjectNumber.AutoSize = true;
            this.lblProjectNumber.Location = new System.Drawing.Point(323, 6);
            this.lblProjectNumber.Name = "lblProjectNumber";
            this.lblProjectNumber.Size = new System.Drawing.Size(100, 13);
            this.lblProjectNumber.TabIndex = 2;
            this.lblProjectNumber.Text = "Project number";
            //
            // tbProjectNumber
            //
            this.tbProjectNumber.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right)));
            this.tbProjectNumber.Location = new System.Drawing.Point(440, 3);
            this.tbProjectNumber.Name = "tbProjectNumber";
            this.tbProjectNumber.Size = new System.Drawing.Size(190, 21);
            this.tbProjectNumber.TabIndex = 3;
            //
            // lblClient
            //
            this.lblClient.Anchor = System.Windows.Forms.AnchorStyles.Left;
            this.lblClient.AutoSize = true;
            this.lblClient.Location = new System.Drawing.Point(3, 32);
            this.lblClient.Name = "lblClient";
            this.lblClient.Size = new System.Drawing.Size(100, 13);
            this.lblClient.TabIndex = 4;
            this.lblClient.Text = "Client";
            //
            // tbClient
            //
            this.tbClient.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right)));
            this.tbClient.Location = new System.Drawing.Point(120, 29);
            this.tbClient.Name = "tbClient";
            this.tbClient.Size = new System.Drawing.Size(190, 21);
            this.tbClient.TabIndex = 5;
            //
            // lblProgram
            //
            this.lblProgram.Anchor = System.Windows.Forms.AnchorStyles.Left;
            this.lblProgram.AutoSize = true;
            this.lblProgram.Location = new System.Drawing.Point(323, 32);
            this.lblProgram.Name = "lblProgram";
            this.lblProgram.Size = new System.Drawing.Size(100, 13);
            this.lblProgram.TabIndex = 6;
            this.lblProgram.Text = "Program";
            //
            // tbProgram
            //
            this.tbProgram.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right)));
            this.tbProgram.Location = new System.Drawing.Point(440, 29);
            this.tbProgram.Name = "tbProgram";
            this.tbProgram.Size = new System.Drawing.Size(190, 21);
            this.tbProgram.TabIndex = 7;
            //
            // lblArea
            //
            this.lblArea.Anchor = System.Windows.Forms.AnchorStyles.Left;
            this.lblArea.AutoSize = true;
            this.lblArea.Location = new System.Drawing.Point(3, 58);
            this.lblArea.Name = "lblArea";
            this.lblArea.Size = new System.Drawing.Size(100, 13);
            this.lblArea.TabIndex = 8;
            this.lblArea.Text = "Area";
            //
            // tbArea
            //
            this.tbArea.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right)));
            this.tbArea.Location = new System.Drawing.Point(120, 55);
            this.tbArea.Name = "tbArea";
            this.tbArea.Size = new System.Drawing.Size(190, 21);
            this.tbArea.TabIndex = 9;
            //
            // lblDepartment
            //
            this.lblDepartment.Anchor = System.Windows.Forms.AnchorStyles.Left;
            this.lblDepartment.AutoSize = true;
            this.lblDepartment.Location = new System.Drawing.Point(323, 58);
            this.lblDepartment.Name = "lblDepartment";
            this.lblDepartment.Size = new System.Drawing.Size(100, 13);
            this.lblDepartment.TabIndex = 10;
            this.lblDepartment.Text = "Department";
            //
            // tbDepartment
            //
            this.tbDepartment.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right)));
            this.tbDepartment.Location = new System.Drawing.Point(440, 55);
            this.tbDepartment.Name = "tbDepartment";
            this.tbDepartment.Size = new System.Drawing.Size(190, 21);
            this.tbDepartment.TabIndex = 11;
            //
            // lblChangeRequest
            //
            this.lblChangeRequest.Anchor = System.Windows.Forms.AnchorStyles.Left;
            this.lblChangeRequest.AutoSize = true;
            this.lblChangeRequest.Location = new System.Drawing.Point(3, 84);
            this.lblChangeRequest.Name = "lblChangeRequest";
            this.lblChangeRequest.Size = new System.Drawing.Size(100, 13);
            this.lblChangeRequest.TabIndex = 12;
            this.lblChangeRequest.Text = "Change request";
            //
            // tbChangeRequest
            //
            this.tbChangeRequest.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right)));
            this.tbChangeRequest.Location = new System.Drawing.Point(120, 81);
            this.tbChangeRequest.Name = "tbChangeRequest";
            this.tbChangeRequest.Size = new System.Drawing.Size(190, 21);
            this.tbChangeRequest.TabIndex = 13;
            //
            // lblConfidentiality
            //
            this.lblConfidentiality.Anchor = System.Windows.Forms.AnchorStyles.Left;
            this.lblConfidentiality.AutoSize = true;
            this.lblConfidentiality.Location = new System.Drawing.Point(323, 84);
            this.lblConfidentiality.Name = "lblConfidentiality";
            this.lblConfidentiality.Size = new System.Drawing.Size(100, 13);
            this.lblConfidentiality.TabIndex = 14;
            this.lblConfidentiality.Text = "Confidentiality";
            //
            // tbConfidentiality
            //
            this.tbConfidentiality.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right)));
            this.tbConfidentiality.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.SuggestAppend;
            this.tbConfidentiality.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.CustomSource;
            this.tbConfidentiality.Location = new System.Drawing.Point(440, 81);
            this.tbConfidentiality.Name = "tbConfidentiality";
            this.tbConfidentiality.Size = new System.Drawing.Size(190, 21);
            this.tbConfidentiality.TabIndex = 15;
            //
            // lblFree
            //
            this.lblFree.Anchor = System.Windows.Forms.AnchorStyles.Left;
            this.lblFree.AutoSize = true;
            this.lblFree.Location = new System.Drawing.Point(3, 110);
            this.lblFree.Name = "lblFree";
            this.lblFree.Size = new System.Drawing.Size(100, 13);
            this.lblFree.TabIndex = 16;
            this.lblFree.Text = "Free field";
            //
            // tbFree
            //
            this.tbFree.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right)));
            this.tbFree.Location = new System.Drawing.Point(120, 107);
            this.tbFree.Name = "tbFree";
            this.tbFree.Size = new System.Drawing.Size(510, 21);
            this.tbFree.TabIndex = 17;
            //
            // lblLogo
            //
            this.lblLogo.Anchor = System.Windows.Forms.AnchorStyles.Left;
            this.lblLogo.AutoSize = true;
            this.lblLogo.Location = new System.Drawing.Point(3, 136);
            this.lblLogo.Name = "lblLogo";
            this.lblLogo.Size = new System.Drawing.Size(100, 13);
            this.lblLogo.TabIndex = 18;
            this.lblLogo.Text = "Logo";
            //
            // tlpLogo
            //
            this.tlpLogo.AutoSize = true;
            this.tlpLogo.ColumnCount = 2;
            this.tlpLogo.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tlpLogo.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.AutoSize));
            this.tlpLogo.Controls.Add(this.tbLogo, 0, 0);
            this.tlpLogo.Controls.Add(this.btnLogo, 1, 0);
            this.tlpLogo.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tlpLogo.Margin = new System.Windows.Forms.Padding(0);
            this.tlpLogo.RowCount = 1;
            this.tlpLogo.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.AutoSize));
            this.tlpLogo.Location = new System.Drawing.Point(120, 133);
            this.tlpLogo.Name = "tlpLogo";
            this.tlpLogo.Size = new System.Drawing.Size(510, 29);
            this.tlpLogo.TabIndex = 19;
            //
            // tbLogo
            //
            this.tbLogo.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right)));
            this.tbLogo.Location = new System.Drawing.Point(3, 4);
            this.tbLogo.Name = "tbLogo";
            this.tbLogo.Size = new System.Drawing.Size(420, 20);
            this.tbLogo.TabIndex = 0;
            //
            // btnLogo
            //
            this.btnLogo.AutoSize = true;
            this.btnLogo.Location = new System.Drawing.Point(430, 3);
            this.btnLogo.Name = "btnLogo";
            this.btnLogo.Size = new System.Drawing.Size(75, 23);
            this.btnLogo.TabIndex = 1;
            this.btnLogo.Text = "Browse...";
            this.btnLogo.UseVisualStyleBackColor = true;
            this.btnLogo.Click += new System.EventHandler(this.btnLogo_Click);
            //
            // gbPeople
            //
            this.gbPeople.AutoSize = true;
            this.gbPeople.Controls.Add(this.tlpPeople);
            this.gbPeople.Dock = System.Windows.Forms.DockStyle.Fill;
            this.gbPeople.Location = new System.Drawing.Point(11, 300);
            this.gbPeople.Name = "gbPeople";
            this.gbPeople.Size = new System.Drawing.Size(640, 110);
            this.gbPeople.TabIndex = 3;
            this.gbPeople.TabStop = false;
            this.gbPeople.Text = "Revision and people";
            //
            // tlpPeople
            //
            this.tlpPeople.AutoSize = true;
            this.tlpPeople.ColumnCount = 4;
            this.tlpPeople.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.AutoSize));
            this.tlpPeople.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.tlpPeople.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.AutoSize));
            this.tlpPeople.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.tlpPeople.Controls.Add(this.lblPreparedBy, 0, 0);
            this.tlpPeople.Controls.Add(this.tbPreparedBy, 1, 0);
            this.tlpPeople.Controls.Add(this.lblRevision, 2, 0);
            this.tlpPeople.Controls.Add(this.tbRevision, 3, 0);
            this.tlpPeople.Controls.Add(this.lblCheckedBy, 0, 1);
            this.tlpPeople.Controls.Add(this.tbCheckedBy, 1, 1);
            this.tlpPeople.Controls.Add(this.lblStatus, 2, 1);
            this.tlpPeople.Controls.Add(this.tbStatus, 3, 1);
            this.tlpPeople.Controls.Add(this.lblApprovedBy, 0, 2);
            this.tlpPeople.Controls.Add(this.tbApprovedBy, 1, 2);
            this.tlpPeople.Controls.Add(this.lblRevisionText, 0, 3);
            this.tlpPeople.Controls.Add(this.tbRevisionText, 1, 3);
            this.tlpPeople.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tlpPeople.Location = new System.Drawing.Point(3, 16);
            this.tlpPeople.Name = "tlpPeople";
            this.tlpPeople.RowCount = 4;
            this.tlpPeople.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.AutoSize));
            this.tlpPeople.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.AutoSize));
            this.tlpPeople.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.AutoSize));
            this.tlpPeople.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.AutoSize));
            this.tlpPeople.Size = new System.Drawing.Size(634, 90);
            this.tlpPeople.TabIndex = 0;
            this.tlpPeople.SetColumnSpan(this.tbRevisionText, 3);
            //
            // lblPreparedBy
            //
            this.lblPreparedBy.Anchor = System.Windows.Forms.AnchorStyles.Left;
            this.lblPreparedBy.AutoSize = true;
            this.lblPreparedBy.Location = new System.Drawing.Point(3, 6);
            this.lblPreparedBy.Name = "lblPreparedBy";
            this.lblPreparedBy.Size = new System.Drawing.Size(100, 13);
            this.lblPreparedBy.TabIndex = 0;
            this.lblPreparedBy.Text = "Prepared by";
            //
            // tbPreparedBy
            //
            this.tbPreparedBy.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right)));
            this.tbPreparedBy.Location = new System.Drawing.Point(120, 3);
            this.tbPreparedBy.Name = "tbPreparedBy";
            this.tbPreparedBy.Size = new System.Drawing.Size(190, 21);
            this.tbPreparedBy.TabIndex = 1;
            //
            // lblRevision
            //
            this.lblRevision.Anchor = System.Windows.Forms.AnchorStyles.Left;
            this.lblRevision.AutoSize = true;
            this.lblRevision.Location = new System.Drawing.Point(323, 6);
            this.lblRevision.Name = "lblRevision";
            this.lblRevision.Size = new System.Drawing.Size(100, 13);
            this.lblRevision.TabIndex = 2;
            this.lblRevision.Text = "Revision";
            //
            // tbRevision
            //
            this.tbRevision.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right)));
            this.tbRevision.Location = new System.Drawing.Point(440, 3);
            this.tbRevision.Name = "tbRevision";
            this.tbRevision.Size = new System.Drawing.Size(190, 21);
            this.tbRevision.TabIndex = 3;
            //
            // lblCheckedBy
            //
            this.lblCheckedBy.Anchor = System.Windows.Forms.AnchorStyles.Left;
            this.lblCheckedBy.AutoSize = true;
            this.lblCheckedBy.Location = new System.Drawing.Point(3, 32);
            this.lblCheckedBy.Name = "lblCheckedBy";
            this.lblCheckedBy.Size = new System.Drawing.Size(100, 13);
            this.lblCheckedBy.TabIndex = 4;
            this.lblCheckedBy.Text = "Checked by";
            //
            // tbCheckedBy
            //
            this.tbCheckedBy.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right)));
            this.tbCheckedBy.Location = new System.Drawing.Point(120, 29);
            this.tbCheckedBy.Name = "tbCheckedBy";
            this.tbCheckedBy.Size = new System.Drawing.Size(190, 21);
            this.tbCheckedBy.TabIndex = 5;
            //
            // lblStatus
            //
            this.lblStatus.Anchor = System.Windows.Forms.AnchorStyles.Left;
            this.lblStatus.AutoSize = true;
            this.lblStatus.Location = new System.Drawing.Point(323, 32);
            this.lblStatus.Name = "lblStatus";
            this.lblStatus.Size = new System.Drawing.Size(100, 13);
            this.lblStatus.TabIndex = 6;
            this.lblStatus.Text = "Status";
            //
            // tbStatus
            //
            this.tbStatus.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right)));
            this.tbStatus.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.SuggestAppend;
            this.tbStatus.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.CustomSource;
            this.tbStatus.Location = new System.Drawing.Point(440, 29);
            this.tbStatus.Name = "tbStatus";
            this.tbStatus.Size = new System.Drawing.Size(190, 21);
            this.tbStatus.TabIndex = 7;
            //
            // lblApprovedBy
            //
            this.lblApprovedBy.Anchor = System.Windows.Forms.AnchorStyles.Left;
            this.lblApprovedBy.AutoSize = true;
            this.lblApprovedBy.Location = new System.Drawing.Point(3, 58);
            this.lblApprovedBy.Name = "lblApprovedBy";
            this.lblApprovedBy.Size = new System.Drawing.Size(100, 13);
            this.lblApprovedBy.TabIndex = 8;
            this.lblApprovedBy.Text = "Approved by";
            //
            // tbApprovedBy
            //
            this.tbApprovedBy.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right)));
            this.tbApprovedBy.Location = new System.Drawing.Point(120, 55);
            this.tbApprovedBy.Name = "tbApprovedBy";
            this.tbApprovedBy.Size = new System.Drawing.Size(190, 21);
            this.tbApprovedBy.TabIndex = 9;
            //
            // lblRevisionText
            //
            this.lblRevisionText.Anchor = System.Windows.Forms.AnchorStyles.Left;
            this.lblRevisionText.AutoSize = true;
            this.lblRevisionText.Location = new System.Drawing.Point(3, 84);
            this.lblRevisionText.Name = "lblRevisionText";
            this.lblRevisionText.Size = new System.Drawing.Size(100, 13);
            this.lblRevisionText.TabIndex = 10;
            this.lblRevisionText.Text = "Description of the revision";
            //
            // tbRevisionText
            //
            this.tbRevisionText.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right)));
            this.tbRevisionText.Location = new System.Drawing.Point(120, 81);
            this.tbRevisionText.Name = "tbRevisionText";
            this.tbRevisionText.Size = new System.Drawing.Size(510, 21);
            this.tbRevisionText.TabIndex = 11;
            //
            // gbContractor
            //
            this.gbContractor.AutoSize = true;
            this.gbContractor.Controls.Add(this.tlpContractor);
            this.gbContractor.Dock = System.Windows.Forms.DockStyle.Fill;
            this.gbContractor.Location = new System.Drawing.Point(11, 420);
            this.gbContractor.Name = "gbContractor";
            this.gbContractor.Size = new System.Drawing.Size(640, 110);
            this.gbContractor.TabIndex = 4;
            this.gbContractor.TabStop = false;
            this.gbContractor.Text = "Contractor (field 18 of N-381)";
            //
            // tlpContractor
            //
            this.tlpContractor.AutoSize = true;
            this.tlpContractor.ColumnCount = 4;
            this.tlpContractor.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.AutoSize));
            this.tlpContractor.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.tlpContractor.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.AutoSize));
            this.tlpContractor.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.tlpContractor.Controls.Add(this.lblContractor, 0, 0);
            this.tlpContractor.Controls.Add(this.tbContractor, 1, 0);
            this.tlpContractor.Controls.Add(this.lblContract, 2, 0);
            this.tlpContractor.Controls.Add(this.tbContract, 3, 0);
            this.tlpContractor.Controls.Add(this.lblResponsible, 0, 1);
            this.tlpContractor.Controls.Add(this.tbResponsible, 1, 1);
            this.tlpContractor.Controls.Add(this.lblRegistration, 2, 1);
            this.tlpContractor.Controls.Add(this.tbRegistration, 3, 1);
            this.tlpContractor.Controls.Add(this.lblContractorNumber, 0, 2);
            this.tlpContractor.Controls.Add(this.tbContractorNumber, 1, 2);
            this.tlpContractor.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tlpContractor.Location = new System.Drawing.Point(3, 16);
            this.tlpContractor.Name = "tlpContractor";
            this.tlpContractor.RowCount = 3;
            this.tlpContractor.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.AutoSize));
            this.tlpContractor.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.AutoSize));
            this.tlpContractor.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.AutoSize));
            this.tlpContractor.Size = new System.Drawing.Size(634, 90);
            this.tlpContractor.TabIndex = 0;
            //
            // lblContractor
            //
            this.lblContractor.Anchor = System.Windows.Forms.AnchorStyles.Left;
            this.lblContractor.AutoSize = true;
            this.lblContractor.Location = new System.Drawing.Point(3, 6);
            this.lblContractor.Name = "lblContractor";
            this.lblContractor.Size = new System.Drawing.Size(100, 13);
            this.lblContractor.TabIndex = 0;
            this.lblContractor.Text = "Company";
            //
            // tbContractor
            //
            this.tbContractor.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right)));
            this.tbContractor.Location = new System.Drawing.Point(120, 3);
            this.tbContractor.Name = "tbContractor";
            this.tbContractor.Size = new System.Drawing.Size(190, 21);
            this.tbContractor.TabIndex = 1;
            //
            // lblContract
            //
            this.lblContract.Anchor = System.Windows.Forms.AnchorStyles.Left;
            this.lblContract.AutoSize = true;
            this.lblContract.Location = new System.Drawing.Point(323, 6);
            this.lblContract.Name = "lblContract";
            this.lblContract.Size = new System.Drawing.Size(100, 13);
            this.lblContract.TabIndex = 2;
            this.lblContract.Text = "Contract";
            //
            // tbContract
            //
            this.tbContract.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right)));
            this.tbContract.Location = new System.Drawing.Point(440, 3);
            this.tbContract.Name = "tbContract";
            this.tbContract.Size = new System.Drawing.Size(190, 21);
            this.tbContract.TabIndex = 3;
            //
            // lblResponsible
            //
            this.lblResponsible.Anchor = System.Windows.Forms.AnchorStyles.Left;
            this.lblResponsible.AutoSize = true;
            this.lblResponsible.Location = new System.Drawing.Point(3, 32);
            this.lblResponsible.Name = "lblResponsible";
            this.lblResponsible.Size = new System.Drawing.Size(100, 13);
            this.lblResponsible.TabIndex = 4;
            this.lblResponsible.Text = "Technical responsible";
            //
            // tbResponsible
            //
            this.tbResponsible.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right)));
            this.tbResponsible.Location = new System.Drawing.Point(120, 29);
            this.tbResponsible.Name = "tbResponsible";
            this.tbResponsible.Size = new System.Drawing.Size(190, 21);
            this.tbResponsible.TabIndex = 5;
            //
            // lblRegistration
            //
            this.lblRegistration.Anchor = System.Windows.Forms.AnchorStyles.Left;
            this.lblRegistration.AutoSize = true;
            this.lblRegistration.Location = new System.Drawing.Point(323, 32);
            this.lblRegistration.Name = "lblRegistration";
            this.lblRegistration.Size = new System.Drawing.Size(100, 13);
            this.lblRegistration.TabIndex = 6;
            this.lblRegistration.Text = "Registration";
            //
            // tbRegistration
            //
            this.tbRegistration.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right)));
            this.tbRegistration.Location = new System.Drawing.Point(440, 29);
            this.tbRegistration.Name = "tbRegistration";
            this.tbRegistration.Size = new System.Drawing.Size(190, 21);
            this.tbRegistration.TabIndex = 7;
            //
            // lblContractorNumber
            //
            this.lblContractorNumber.Anchor = System.Windows.Forms.AnchorStyles.Left;
            this.lblContractorNumber.AutoSize = true;
            this.lblContractorNumber.Location = new System.Drawing.Point(3, 58);
            this.lblContractorNumber.Name = "lblContractorNumber";
            this.lblContractorNumber.Size = new System.Drawing.Size(100, 13);
            this.lblContractorNumber.TabIndex = 8;
            this.lblContractorNumber.Text = "Contractor's number";
            //
            // tbContractorNumber
            //
            this.tbContractorNumber.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right)));
            this.tbContractorNumber.Location = new System.Drawing.Point(120, 55);
            this.tbContractorNumber.Name = "tbContractorNumber";
            this.tbContractorNumber.Size = new System.Drawing.Size(190, 21);
            this.tbContractorNumber.TabIndex = 9;
            //
            // gbRevisions
            //
            this.gbRevisions.AutoSize = true;
            this.gbRevisions.Controls.Add(this.tlpRevisions);
            this.gbRevisions.Dock = System.Windows.Forms.DockStyle.Fill;
            this.gbRevisions.Location = new System.Drawing.Point(11, 660);
            this.gbRevisions.Name = "gbRevisions";
            this.gbRevisions.Size = new System.Drawing.Size(640, 180);
            this.gbRevisions.TabIndex = 6;
            this.gbRevisions.TabStop = false;
            this.gbRevisions.Text = "Earlier revisions";
            //
            // tlpRevisions
            //
            this.tlpRevisions.AutoSize = true;
            this.tlpRevisions.ColumnCount = 1;
            this.tlpRevisions.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tlpRevisions.Controls.Add(this.lblRevisionsHint, 0, 0);
            this.tlpRevisions.Controls.Add(this.dgvRevisions, 0, 1);
            this.tlpRevisions.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tlpRevisions.Location = new System.Drawing.Point(3, 16);
            this.tlpRevisions.Name = "tlpRevisions";
            this.tlpRevisions.RowCount = 2;
            this.tlpRevisions.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.AutoSize));
            this.tlpRevisions.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.AutoSize));
            this.tlpRevisions.Size = new System.Drawing.Size(634, 160);
            this.tlpRevisions.TabIndex = 0;
            //
            // lblRevisionsHint
            //
            this.lblRevisionsHint.AutoSize = true;
            this.lblRevisionsHint.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblRevisionsHint.ForeColor = System.Drawing.SystemColors.GrayText;
            this.lblRevisionsHint.Location = new System.Drawing.Point(3, 0);
            this.lblRevisionsHint.MaximumSize = new System.Drawing.Size(620, 0);
            this.lblRevisionsHint.Name = "lblRevisionsHint";
            this.lblRevisionsHint.Size = new System.Drawing.Size(620, 26);
            this.lblRevisionsHint.TabIndex = 0;
            this.lblRevisionsHint.Text = "The revisions before the current one, oldest first. The forms show them in the revision index (N-381 Figure A.1) and in the revision table of the drawings.";
            this.lblRevisionsHint.UseMnemonic = false;
            //
            // dgvRevisions
            //
            this.dgvRevisions.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.AllCells;
            this.dgvRevisions.BackgroundColor = System.Drawing.SystemColors.Window;
            this.dgvRevisions.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.dgvRevisions.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvRevisions.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.colRev,
            this.colDescription,
            this.colDate,
            this.colBy,
            this.colChecked,
            this.colApproved});
            this.dgvRevisions.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dgvRevisions.Location = new System.Drawing.Point(3, 29);
            this.dgvRevisions.Name = "dgvRevisions";
            this.dgvRevisions.RowHeadersVisible = false;
            this.dgvRevisions.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.CellSelect;
            this.dgvRevisions.Size = new System.Drawing.Size(628, 120);
            this.dgvRevisions.TabIndex = 1;
            //
            // colRev
            //
            this.colRev.HeaderText = "Rev.";
            this.colRev.Name = "colRev";
            //
            // colDescription
            //
            this.colDescription.HeaderText = "Description";
            this.colDescription.Name = "colDescription";
            this.colDescription.MinimumWidth = 240;
            //
            // colDate
            //
            this.colDate.HeaderText = "Date";
            this.colDate.Name = "colDate";
            //
            // colBy
            //
            this.colBy.HeaderText = "By";
            this.colBy.Name = "colBy";
            //
            // colChecked
            //
            this.colChecked.HeaderText = "Checked";
            this.colChecked.Name = "colChecked";
            //
            // colApproved
            //
            this.colApproved.HeaderText = "Approved";
            this.colApproved.Name = "colApproved";
            //
            // gbFooter
            //
            this.gbFooter.AutoSize = true;
            this.gbFooter.Controls.Add(this.tlpFooter);
            this.gbFooter.Dock = System.Windows.Forms.DockStyle.Fill;
            this.gbFooter.Location = new System.Drawing.Point(11, 780);
            this.gbFooter.Name = "gbFooter";
            this.gbFooter.Size = new System.Drawing.Size(640, 180);
            this.gbFooter.TabIndex = 7;
            this.gbFooter.TabStop = false;
            this.gbFooter.Text = "Footer of N-381";
            //
            // tlpFooter
            //
            this.tlpFooter.AutoSize = true;
            this.tlpFooter.ColumnCount = 1;
            this.tlpFooter.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tlpFooter.Controls.Add(this.lblFooterHint, 0, 0);
            this.tlpFooter.Controls.Add(this.tbFooter, 0, 1);
            this.tlpFooter.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tlpFooter.Location = new System.Drawing.Point(3, 16);
            this.tlpFooter.Name = "tlpFooter";
            this.tlpFooter.RowCount = 2;
            this.tlpFooter.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.AutoSize));
            this.tlpFooter.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.AutoSize));
            this.tlpFooter.Size = new System.Drawing.Size(634, 160);
            this.tlpFooter.TabIndex = 0;
            //
            // lblFooterHint
            //
            this.lblFooterHint.AutoSize = true;
            this.lblFooterHint.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblFooterHint.ForeColor = System.Drawing.SystemColors.GrayText;
            this.lblFooterHint.Location = new System.Drawing.Point(3, 0);
            this.lblFooterHint.MaximumSize = new System.Drawing.Size(620, 0);
            this.lblFooterHint.Name = "lblFooterHint";
            this.lblFooterHint.Size = new System.Drawing.Size(620, 26);
            this.lblFooterHint.TabIndex = 0;
            this.lblFooterHint.Text = "The footer of the first sheet and of the legend of N-381 (4.3.3). When it is empty, the forms take the text of the standard.";
            this.lblFooterHint.UseMnemonic = false;
            //
            // tbFooter
            //
            this.tbFooter.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tbFooter.Location = new System.Drawing.Point(3, 29);
            this.tbFooter.Multiline = true;
            this.tbFooter.Name = "tbFooter";
            this.tbFooter.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
            this.tbFooter.Size = new System.Drawing.Size(628, 48);
            this.tbFooter.TabIndex = 1;
            //
            // flpButtons
            //
            this.flpButtons.AutoSize = true;
            this.flpButtons.Controls.Add(this.btnOK);
            this.flpButtons.Controls.Add(this.btnCancel);
            this.flpButtons.Dock = System.Windows.Forms.DockStyle.Fill;
            this.flpButtons.FlowDirection = System.Windows.Forms.FlowDirection.RightToLeft;
            this.flpButtons.Location = new System.Drawing.Point(11, 720);
            this.flpButtons.Margin = new System.Windows.Forms.Padding(3, 8, 3, 3);
            this.flpButtons.Name = "flpButtons";
            this.flpButtons.Size = new System.Drawing.Size(640, 29);
            this.flpButtons.TabIndex = 8;
            //
            // btnOK
            //
            this.btnOK.AutoSize = true;
            this.btnOK.Location = new System.Drawing.Point(562, 3);
            this.btnOK.Name = "btnOK";
            this.btnOK.Size = new System.Drawing.Size(75, 23);
            this.btnOK.TabIndex = 0;
            this.btnOK.Text = "OK";
            this.btnOK.UseVisualStyleBackColor = true;
            this.btnOK.Click += new System.EventHandler(this.btnOK_Click);
            //
            // btnCancel
            //
            this.btnCancel.AutoSize = true;
            this.btnCancel.DialogResult = System.Windows.Forms.DialogResult.Cancel;
            this.btnCancel.Location = new System.Drawing.Point(481, 3);
            this.btnCancel.Name = "btnCancel";
            this.btnCancel.Size = new System.Drawing.Size(75, 23);
            this.btnCancel.TabIndex = 1;
            this.btnCancel.Text = "Cancel";
            this.btnCancel.UseVisualStyleBackColor = true;
            //
            // DocumentFormDialog
            //
            this.AcceptButton = this.btnOK;
            this.AutoScaleDimensions = new System.Drawing.SizeF(96F, 96F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Dpi;
            this.CancelButton = this.btnCancel;
            this.ClientSize = new System.Drawing.Size(684, 760);
            this.Controls.Add(this.tlpRoot);
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "DocumentFormDialog";
            this.ShowInTaskbar = false;
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "Document form";
            this.Load += new System.EventHandler(this.DocumentFormDialog_Load);
            this.flpButtons.ResumeLayout(false);
            this.flpButtons.PerformLayout();
            this.tlpFooter.ResumeLayout(false);
            this.tlpFooter.PerformLayout();
            this.gbFooter.ResumeLayout(false);
            this.gbFooter.PerformLayout();
            this.tlpRevisions.ResumeLayout(false);
            this.tlpRevisions.PerformLayout();
            this.gbRevisions.ResumeLayout(false);
            this.gbRevisions.PerformLayout();
            this.tlpContractor.ResumeLayout(false);
            this.tlpContractor.PerformLayout();
            this.gbContractor.ResumeLayout(false);
            this.gbContractor.PerformLayout();
            this.tlpPeople.ResumeLayout(false);
            this.tlpPeople.PerformLayout();
            this.gbPeople.ResumeLayout(false);
            this.gbPeople.PerformLayout();
            this.tlpLogo.ResumeLayout(false);
            this.tlpLogo.PerformLayout();
            this.tlpProject.ResumeLayout(false);
            this.tlpProject.PerformLayout();
            this.gbProject.ResumeLayout(false);
            this.gbProject.PerformLayout();
            this.flpReportForm.ResumeLayout(false);
            this.flpReportForm.PerformLayout();
            this.tlpReports.ResumeLayout(false);
            this.tlpReports.PerformLayout();
            this.gbReports.ResumeLayout(false);
            this.gbReports.PerformLayout();
            this.tlpRoot.ResumeLayout(false);
            this.tlpRoot.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvRevisions)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.TableLayoutPanel tlpRoot;
        private System.Windows.Forms.Label lblIntro;
        private System.Windows.Forms.GroupBox gbReports;
        private System.Windows.Forms.TableLayoutPanel tlpReports;
        private System.Windows.Forms.Label lblReportForm;
        private System.Windows.Forms.FlowLayoutPanel flpReportForm;
        private System.Windows.Forms.RadioButton rbFormNone;
        private System.Windows.Forms.RadioButton rbFormN381;
        private System.Windows.Forms.RadioButton rbFormIso;
        private System.Windows.Forms.GroupBox gbProject;
        private System.Windows.Forms.TableLayoutPanel tlpProject;
        private System.Windows.Forms.Label lblOwner;
        private System.Windows.Forms.TextBox tbOwner;
        private System.Windows.Forms.Label lblProjectNumber;
        private System.Windows.Forms.TextBox tbProjectNumber;
        private System.Windows.Forms.Label lblClient;
        private System.Windows.Forms.TextBox tbClient;
        private System.Windows.Forms.Label lblProgram;
        private System.Windows.Forms.TextBox tbProgram;
        private System.Windows.Forms.Label lblArea;
        private System.Windows.Forms.TextBox tbArea;
        private System.Windows.Forms.Label lblDepartment;
        private System.Windows.Forms.TextBox tbDepartment;
        private System.Windows.Forms.Label lblChangeRequest;
        private System.Windows.Forms.TextBox tbChangeRequest;
        private System.Windows.Forms.Label lblConfidentiality;
        private System.Windows.Forms.TextBox tbConfidentiality;
        private System.Windows.Forms.Label lblFree;
        private System.Windows.Forms.TextBox tbFree;
        private System.Windows.Forms.Label lblLogo;
        private System.Windows.Forms.TableLayoutPanel tlpLogo;
        private System.Windows.Forms.GroupBox gbPeople;
        private System.Windows.Forms.TableLayoutPanel tlpPeople;
        private System.Windows.Forms.Label lblPreparedBy;
        private System.Windows.Forms.TextBox tbPreparedBy;
        private System.Windows.Forms.Label lblRevision;
        private System.Windows.Forms.TextBox tbRevision;
        private System.Windows.Forms.Label lblCheckedBy;
        private System.Windows.Forms.TextBox tbCheckedBy;
        private System.Windows.Forms.Label lblStatus;
        private System.Windows.Forms.TextBox tbStatus;
        private System.Windows.Forms.Label lblApprovedBy;
        private System.Windows.Forms.TextBox tbApprovedBy;
        private System.Windows.Forms.Label lblRevisionText;
        private System.Windows.Forms.TextBox tbRevisionText;
        private System.Windows.Forms.GroupBox gbContractor;
        private System.Windows.Forms.TableLayoutPanel tlpContractor;
        private System.Windows.Forms.Label lblContractor;
        private System.Windows.Forms.TextBox tbContractor;
        private System.Windows.Forms.Label lblContract;
        private System.Windows.Forms.TextBox tbContract;
        private System.Windows.Forms.Label lblResponsible;
        private System.Windows.Forms.TextBox tbResponsible;
        private System.Windows.Forms.Label lblRegistration;
        private System.Windows.Forms.TextBox tbRegistration;
        private System.Windows.Forms.Label lblContractorNumber;
        private System.Windows.Forms.TextBox tbContractorNumber;
        private System.Windows.Forms.TextBox tbLogo;
        private System.Windows.Forms.Button btnLogo;
        private System.Windows.Forms.GroupBox gbRevisions;
        private System.Windows.Forms.TableLayoutPanel tlpRevisions;
        private System.Windows.Forms.Label lblRevisionsHint;
        private System.Windows.Forms.DataGridView dgvRevisions;
        private System.Windows.Forms.DataGridViewTextBoxColumn colRev;
        private System.Windows.Forms.DataGridViewTextBoxColumn colDescription;
        private System.Windows.Forms.DataGridViewTextBoxColumn colDate;
        private System.Windows.Forms.DataGridViewTextBoxColumn colBy;
        private System.Windows.Forms.DataGridViewTextBoxColumn colChecked;
        private System.Windows.Forms.DataGridViewTextBoxColumn colApproved;
        private System.Windows.Forms.GroupBox gbFooter;
        private System.Windows.Forms.TableLayoutPanel tlpFooter;
        private System.Windows.Forms.Label lblFooterHint;
        private System.Windows.Forms.TextBox tbFooter;
        private System.Windows.Forms.FlowLayoutPanel flpButtons;
        private System.Windows.Forms.Button btnOK;
        private System.Windows.Forms.Button btnCancel;
    }
}
