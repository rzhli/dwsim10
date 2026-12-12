'    DWSIM - Steps that several wizards of the welcome screen share
'    Copyright 2026 Daniel Wagner O. de Medeiros
'
'    This file is part of DWSIM.
'
'    DWSIM is free software: you can redistribute it and/or modify
'    it under the terms of the GNU General Public License as published by
'    the Free Software Foundation, either version 3 of the License, or
'    (at your option) any later version.
'
'    DWSIM is distributed in the hope that it will be useful,
'    but WITHOUT ANY WARRANTY; without even the implied warranty of
'    MERCHANTABILITY or FITNESS FOR A PARTICULAR PURPOSE.  See the
'    GNU General Public License for more details.
'
'    You should have received a copy of the GNU General Public License
'    along with DWSIM.  If not, see <http://www.gnu.org/licenses/>.

Imports System.IO
Imports System.Linq
Imports System.Threading.Tasks
Imports DWSIM.Interfaces
Imports DWSIM.Localization

Namespace Welcome

    ''' <summary>
    ''' The choice of the flowsheet that a wizard works on: the simulation that is open, one of the recent files,
    ''' another file, or (when the card allows it) a new empty flowsheet. A wizard adds the choice to one of its
    ''' steps with <see cref="Add"/>, and once the user clicks Finish, <see cref="ResolveAsync"/> opens the flowsheet.
    ''' </summary>
    Public NotInheritable Class WelcomeFlowsheetSource

        Public Const FieldId As String = "flowsheet-source"
        Public Const FileFieldId As String = "flowsheet-file"

        Public Const ActiveValue As String = "active"
        Public Const FileValue As String = "file"
        Public Const NewValue As String = "new"
        Public Const RecentPrefix As String = "recent:"

        ''' <summary>How many recent files the choice lists.</summary>
        Public Const RecentCount As Integer = 4

        Private Sub New()
        End Sub

        ''' <summary>
        ''' Adds the choice to a step. The first option is chosen: the open simulation when there is one, otherwise
        ''' the newest recent file, otherwise another file. When <paramref name="newTitle"/> is given, the choice also
        ''' offers a new empty flowsheet, with that title and <paramref name="newDescription"/>.
        ''' </summary>
        Public Shared Function Add(st As WizardStep, context As IWelcomeContext, Optional newTitle As String = Nothing, Optional newDescription As String = "") As WizardChoiceField
            Dim choice = st.Add(New WizardChoiceField With {.Id = FieldId, .RequiredMessage = L10n.T("Choose the simulation.")})
            Dim active = context.ActiveFlowsheet
            If active IsNot Nothing Then
                choice.AddOption(ActiveValue, L10n.T("Use the Open Simulation"), L10n.T("Work on {0}.", FlowsheetName(active)), "active-sim")
            End If
            Dim recent = If(context.RecentFiles, New List(Of String)).Where(Function(f) File.Exists(f)).Take(RecentCount).ToList()
            For Each f In recent
                Dim info = ""
                Try
                    info = L10n.T("{0}, saved on {1}", Path.GetDirectoryName(f), File.GetLastWriteTime(f).ToString("d"))
                Catch
                End Try
                choice.AddOption(RecentPrefix & f, Path.GetFileName(f), info, "file")
            Next
            choice.AddOption(FileValue, L10n.T("Another Simulation File"), L10n.T("Choose a simulation that you saved before."), "open-sim")
            If newTitle IsNot Nothing Then choice.AddOption(NewValue, newTitle, newDescription, "new-simulation")
            choice.Value = choice.Options(0).Value
            Dim fileField = st.Add(New WizardFileField With {.Id = FileFieldId, .Label = L10n.T("Simulation file"), .FilterName = L10n.T("Simulation File"),
                                                     .RequiredMessage = L10n.T("Choose the simulation file."),
                                                     .IsVisible = Function() choice.Value = FileValue})
            fileField.Patterns.AddRange({"*.dwxmz", "*.dwxml", "*.xml", "*.zip"})
            Return choice
        End Function

        ''' <summary>The path of the file that the user chose, or Nothing for the open simulation and for a new flowsheet.</summary>
        Public Shared Function SelectedPath(wizard As WelcomeWizard) As String
            Dim v = wizard.Choice(FieldId)
            If v Is Nothing Then Return Nothing
            If v.StartsWith(RecentPrefix) Then Return v.Substring(RecentPrefix.Length)
            If v = FileValue Then Return wizard.Text(FileFieldId)
            Return Nothing
        End Function

        ''' <summary>Checks that the chosen file exists. Returns Nothing or a message.</summary>
        Public Shared Function Validate(wizard As WelcomeWizard) As String
            Dim p = SelectedPath(wizard)
            If p IsNot Nothing AndAlso Not File.Exists(p) Then Return L10n.T("The file {0} wasn't found.", p)
            Return Nothing
        End Function

        ''' <summary>Opens, creates or returns the flowsheet that the user chose. Returns Nothing when it fails.</summary>
        Public Shared Async Function ResolveAsync(wizard As WelcomeWizard, context As IWelcomeContext) As Task(Of IFlowsheet)
            Dim v = wizard.Choice(FieldId)
            If v = ActiveValue Then Return context.ActiveFlowsheet
            If v = NewValue Then Return Await context.NewFlowsheetAsync()
            Dim p = SelectedPath(wizard)
            If String.IsNullOrEmpty(p) Then Return Nothing
            Return Await context.OpenFlowsheetAsync(p)
        End Function

        ''' <summary>A short description of the choice, for the summary of the last step.</summary>
        Public Shared Function Describe(wizard As WelcomeWizard, context As IWelcomeContext) As String
            Dim v = wizard.Choice(FieldId)
            If v = ActiveValue AndAlso context.ActiveFlowsheet IsNot Nothing Then Return FlowsheetName(context.ActiveFlowsheet)
            If v = NewValue Then Return L10n.T("A new empty simulation")
            Dim p = SelectedPath(wizard)
            Return If(String.IsNullOrEmpty(p), "", Path.GetFileName(p))
        End Function

        Public Shared Function FlowsheetName(fs As IFlowsheet) As String
            Try
                Dim name = fs.FlowsheetOptions?.SimulationName
                If Not String.IsNullOrWhiteSpace(name) Then Return name
                Dim fp = fs.FlowsheetOptions?.FilePath
                If Not String.IsNullOrWhiteSpace(fp) Then Return Path.GetFileName(fp)
            Catch
            End Try
            Return L10n.T("the open simulation")
        End Function

    End Class

End Namespace
