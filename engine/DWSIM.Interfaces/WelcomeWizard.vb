'    DWSIM - The wizards of the welcome screen cards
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

Imports DWSIM.Interfaces.Enums

''' <summary>
''' A short wizard of a welcome screen card, described without any interface: a list of steps, each with a few
''' fields. A card handler builds the wizard and passes it to <see cref="IWelcomeContext.RunWizardAsync"/>, and
''' the interface draws it with its own controls (the classic one with WinForms, the cross-platform one with
''' Avalonia). When the user clicks Finish, the handler reads the values of the fields and builds the flowsheet.
''' The texts are already translated by the handler.
''' </summary>
Public Class WelcomeWizard

    ''' <summary>The title of the window, usually the title of the card.</summary>
    Public Property Title As String = ""

    ''' <summary>
    ''' The icon of the window, as the bytes of a PNG or ICO file, usually the icon of the tool that the wizard
    ''' opens. When it is Nothing, the window shows the DWSIM icon.
    ''' </summary>
    Public Property Icon As Byte()

    ''' <summary>
    ''' Sets <see cref="Icon"/> from a resource embedded in an assembly, usually the assembly of the extension that
    ''' builds the wizard. If the resource isn't found, the icon stays as it is. Returns the wizard.
    ''' </summary>
    Public Function WithIcon(assembly As Reflection.Assembly, resourceName As String) As WelcomeWizard
        Try
            Using s = assembly.GetManifestResourceStream(resourceName)
                If s IsNot Nothing Then
                    Using ms As New IO.MemoryStream()
                        s.CopyTo(ms)
                        Icon = ms.ToArray()
                    End Using
                End If
            End Using
        Catch
        End Try
        Return Me
    End Function

    ''' <summary>The steps, in order. A step whose <see cref="WizardStep.IsVisible"/> returns False is skipped.</summary>
    Public ReadOnly Property Steps As New List(Of WizardStep)

    ''' <summary>
    ''' Called when the user clicks Finish, after the last step was validated, and before the window closes.
    ''' Returns Nothing when the wizard can close, or a message that the window shows while it stays open.
    ''' </summary>
    Public Property Finishing As Func(Of String)

    ''' <summary>
    ''' Used in place of <see cref="Finishing"/> when the work of Finish takes a while: the window shows the
    ''' progress that the function reports, and the buttons stay disabled until the task ends. The task returns
    ''' Nothing when the wizard can close, or a message that the window shows while it stays open.
    ''' </summary>
    Public Property FinishingAsync As Func(Of IProgress(Of WizardProgress), Threading.Tasks.Task(Of String))

    ''' <summary>Called when the window closes without Finish (Cancel, Esc or the close button of the window).</summary>
    Public Property Cancelled As Action

    ''' <summary>
    ''' A step that the window shows after Finish has done its work, when the step is visible: the result of
    ''' Finish (for example a test run). The step isn't listed with the other steps, the window shows only a
    ''' Close button on it, and closing the window from it doesn't call <see cref="Cancelled"/>.
    ''' </summary>
    Public Property ResultStep As WizardStep

    ''' <summary>Creates the <see cref="ResultStep"/> of the wizard and returns it.</summary>
    Public Function AddResultStep(title As String, Optional description As String = "") As WizardStep
        ResultStep = New WizardStep With {.Wizard = Me, .Title = title, .Description = description}
        Return ResultStep
    End Function

    ''' <summary>True when Finish has done its work and the window should show <see cref="ResultStep"/>.</summary>
    Public Function ShowsResult() As Boolean
        Return ResultStep IsNot Nothing AndAlso ResultStep.Visible()
    End Function

    ''' <summary>
    ''' Runs the actions that need a window of the interface, for example the editor of a property package. When
    ''' it is Nothing, only the actions with a <see cref="WizardAction.Run"/> function show.
    ''' </summary>
    Public Property ActionHost As IWizardActionHost

    ''' <summary>The width of the window at 100 % scale, in pixels.</summary>
    Public Property PreferredWidth As Integer = 900

    ''' <summary>The height of the window at 100 % scale, in pixels.</summary>
    Public Property PreferredHeight As Integer = 620

    ''' <summary>True when the action can run here: it has its own function, or the host of the interface knows it.</summary>
    Public Function CanRun(action As WizardAction) As Boolean
        If action Is Nothing Then Return False
        If action.Run IsNot Nothing Then Return True
        Return ActionHost IsNot Nothing AndAlso Not String.IsNullOrEmpty(action.Id) AndAlso ActionHost.Supports(action.Id)
    End Function

    ''' <summary>Runs an action with its own function or through the host of the interface.</summary>
    Public Function RunActionAsync(action As WizardAction, context As WizardActionContext) As Threading.Tasks.Task
        context.Wizard = Me
        If action.Run IsNot Nothing Then Return action.Run.Invoke(context)
        If ActionHost IsNot Nothing AndAlso ActionHost.Supports(action.Id) Then Return ActionHost.RunAsync(action.Id, context)
        Return Threading.Tasks.Task.CompletedTask
    End Function

    Public Function AddStep(title As String, Optional description As String = "") As WizardStep
        Dim s As New WizardStep With {.Title = title, .Description = description, .Wizard = Me}
        Steps.Add(s)
        Return s
    End Function

    ''' <summary>The field with the given id in any step, or Nothing.</summary>
    Public Function Field(id As String) As WizardField
        For Each s In If(ResultStep Is Nothing, Steps, Steps.Concat({ResultStep}))
            For Each f In s.Fields
                If String.Equals(f.Id, id, StringComparison.OrdinalIgnoreCase) Then Return f
            Next
        Next
        Return Nothing
    End Function

    Public Function Choice(id As String) As String
        Return TryCast(Field(id), WizardChoiceField)?.Value
    End Function

    Public Function Number(id As String) As Double
        Dim f = TryCast(Field(id), WizardNumberField)
        Return If(f Is Nothing, Double.NaN, f.Value)
    End Function

    Public Function Text(id As String) As String
        Dim f = Field(id)
        If TypeOf f Is WizardTextField Then Return DirectCast(f, WizardTextField).Value
        If TypeOf f Is WizardFileField Then Return DirectCast(f, WizardFileField).Value
        Return Nothing
    End Function

    Public Function Checked(id As String) As Boolean
        Dim f = TryCast(Field(id), WizardCheckField)
        Return f IsNot Nothing AndAlso f.Value
    End Function

    Public Function Table(id As String) As WizardTableField
        Return TryCast(Field(id), WizardTableField)
    End Function

    Public Function Pick(id As String) As WizardPickField
        Return TryCast(Field(id), WizardPickField)
    End Function

End Class

''' <summary>The progress of a long action or of Finish, as the window shows it.</summary>
Public Class WizardProgress

    ''' <summary>The part done, from 0 to 1, or NaN when the action doesn't know it.</summary>
    Public Property Fraction As Double = Double.NaN

    ''' <summary>What the action is doing now.</summary>
    Public Property Text As String = ""

    Public Sub New()
    End Sub

    Public Sub New(fraction As Double, text As String)
        Me.Fraction = fraction
        Me.Text = text
    End Sub

End Class

''' <summary>
''' Runs the actions of the wizards that need a window of the interface. Each interface gives the wizard its own
''' host, which knows the actions that this interface has.
''' </summary>
Public Interface IWizardActionHost

    ''' <summary>True when the interface has the action with this id.</summary>
    Function Supports(actionId As String) As Boolean

    ''' <summary>Runs the action. The window of the wizard is <see cref="WizardActionContext.Owner"/>.</summary>
    Function RunAsync(actionId As String, context As WizardActionContext) As Threading.Tasks.Task

End Interface

''' <summary>What an action gets when it runs.</summary>
Public Class WizardActionContext

    Public Property Wizard As WelcomeWizard

    ''' <summary>The window of the wizard (a WinForms Form or an Avalonia Window), the owner of the dialogs the action opens.</summary>
    Public Property Owner As Object

    ''' <summary>What the field gives the action, for example the index of the row of a table.</summary>
    Public Property Argument As Object

    ''' <summary>Where a long action reports its progress.</summary>
    Public Property Progress As IProgress(Of WizardProgress)

End Class

''' <summary>
''' Something the user can do inside a step, with a button, a menu item or a link in a table: either a function of
''' the wizard (<see cref="Run"/>) or an action of the interface, by its id (<see cref="Id"/>).
''' </summary>
Public Class WizardAction

    ''' <summary>The id of the action of the interface, used when <see cref="Run"/> is Nothing.</summary>
    Public Property Id As String = ""

    Public Property Title As String = ""

    ''' <summary>The function that does the work without an interface, or Nothing.</summary>
    Public Property Run As Func(Of WizardActionContext, Threading.Tasks.Task)

    ''' <summary>True shows the progress in the bar at the bottom while the action runs.</summary>
    Public Property IsLong As Boolean

    ''' <summary>False disables the button or the menu item, for example while the selection is empty.</summary>
    Public Property IsEnabled As Func(Of Boolean)

    Public Function Enabled() As Boolean
        Return IsEnabled Is Nothing OrElse IsEnabled.Invoke()
    End Function

End Class

''' <summary>The steps a window shows and how the user moves between them, the same in every interface.</summary>
Public Class WizardNavigation

    Private ReadOnly _wizard As WelcomeWizard
    Private ReadOnly _visited As New HashSet(Of WizardStep)

    Public Sub New(wizard As WelcomeWizard)
        _wizard = wizard
    End Sub

    Public ReadOnly Property Current As WizardStep

    Public Function VisibleSteps() As List(Of WizardStep)
        Return _wizard.Steps.Where(Function(st) st.Visible()).ToList()
    End Function

    ''' <summary>The first visible step, or Nothing when the wizard doesn't have any.</summary>
    Public Function First() As WizardStep
        Return VisibleSteps().FirstOrDefault()
    End Function

    ''' <summary>The window calls it when it shows a step.</summary>
    Public Sub Enter(st As WizardStep)
        _Current = st
        _visited.Add(st)
    End Sub

    Public Function IsVisited(st As WizardStep) As Boolean
        Return _visited.Contains(st)
    End Function

    Public Function IsLast() As Boolean
        Dim steps = VisibleSteps()
        Return steps.Count > 0 AndAlso steps(steps.Count - 1) Is _Current
    End Function

    Public Function CanGoBack() As Boolean
        Return VisibleSteps().IndexOf(_Current) > 0
    End Function

    ''' <summary>The step before the current one, or Nothing.</summary>
    Public Function Previous() As WizardStep
        Dim steps = VisibleSteps()
        Dim i = steps.IndexOf(_Current)
        Return If(i > 0, steps(i - 1), Nothing)
    End Function

    ''' <summary>A step of the list on the left takes a click when the user saw it before and it isn't the current one.</summary>
    Public Function CanJumpTo(st As WizardStep) As Boolean
        Return st IsNot Nothing AndAlso st IsNot _Current AndAlso st.Visible() AndAlso _visited.Contains(st)
    End Function

    ''' <summary>
    ''' Where a click on a step of the list goes. A step before the current one opens without checks. A step after
    ''' it opens when the current step and the steps between them pass their checks; otherwise the click goes to
    ''' the first step that doesn't pass, and <paramref name="message"/> says why.
    ''' </summary>
    Public Function JumpTarget(st As WizardStep, ByRef message As String) As WizardStep
        message = Nothing
        If Not CanJumpTo(st) Then Return Nothing
        Dim steps = VisibleSteps()
        Dim ci = steps.IndexOf(_Current)
        Dim ti = steps.IndexOf(st)
        If ti < ci Then Return st
        For i = ci To ti - 1
            Dim msg = steps(i).Check()
            If msg IsNot Nothing Then
                message = msg
                Return If(i = ci, Nothing, steps(i))
            End If
        Next
        Return st
    End Function

End Class

''' <summary>One step of a <see cref="WelcomeWizard"/>.</summary>
Public Class WizardStep

    Public Property Wizard As WelcomeWizard

    Public Property Title As String = ""

    ''' <summary>One or two sentences under the title of the step.</summary>
    Public Property Description As String = ""

    Public ReadOnly Property Fields As New List(Of WizardField)

    ''' <summary>False skips the step, for example when an earlier choice makes it unnecessary.</summary>
    Public Property IsVisible As Func(Of Boolean)

    ''' <summary>Called before the step shows, so that it can fill its options or its summary from the earlier answers.</summary>
    Public Property Entering As Action

    ''' <summary>Called when the user leaves the step forward. Returns Nothing when the answers are good, or a message that the window shows.</summary>
    Public Property Validate As Func(Of String)

    Public Function Visible() As Boolean
        Return IsVisible Is Nothing OrElse IsVisible.Invoke()
    End Function

    Public Function Add(Of T As WizardField)(field As T) As T
        field.Step = Me
        Fields.Add(field)
        Return field
    End Function

    ''' <summary>Checks the required fields and then <see cref="Validate"/>. Returns Nothing or the first message.</summary>
    Public Function Check() As String
        For Each f In Fields
            If Not f.Visible() Then Continue For
            Dim msg = f.Check()
            If msg IsNot Nothing Then Return msg
        Next
        Return Validate?.Invoke()
    End Function

End Class

''' <summary>The base of the fields of a wizard step.</summary>
Public MustInherit Class WizardField

    Public Property [Step] As WizardStep

    ''' <summary>The id the handler reads the value with.</summary>
    Public Property Id As String = ""

    Public Property Label As String = ""

    ''' <summary>A short help text under the field.</summary>
    Public Property Help As String = ""

    ''' <summary>False hides the field. The interface checks it again after every change in the step.</summary>
    Public Property IsVisible As Func(Of Boolean)

    ''' <summary>Called after the user changes the value.</summary>
    Public Property Changed As Action

    ''' <summary>The message shown when a visible required field is empty.</summary>
    Public Property RequiredMessage As String

    Public Function Visible() As Boolean
        Return IsVisible Is Nothing OrElse IsVisible.Invoke()
    End Function

    ''' <summary>Returns Nothing when the value is good, or a message.</summary>
    Public Overridable Function Check() As String
        Return Nothing
    End Function

    ''' <summary>The interface calls it after it changed the value.</summary>
    Public Sub RaiseChanged()
        Changed?.Invoke()
    End Sub

End Class

''' <summary>One option of a <see cref="WizardChoiceField"/>.</summary>
Public Class WizardOption

    Public Property Value As String = ""
    Public Property Title As String = ""
    Public Property Description As String = ""

    ''' <summary>The name of an icon of the welcome screen, for the tiles.</summary>
    Public Property Icon As String = ""

    Public Property Enabled As Boolean = True

    ''' <summary>Why the option is disabled, shown in place of its description.</summary>
    Public Property DisabledReason As String = ""

End Class

Public Enum WizardChoiceStyle
    ''' <summary>Large tiles with a title and a description, one under the other.</summary>
    Tiles = 0
    ''' <summary>A drop-down list, for long lists of short names.</summary>
    List = 1
    ''' <summary>Radio buttons on one line, for two to four short names.</summary>
    Inline = 2
End Enum

Public Class WizardChoiceField

    Inherits WizardField

    Public ReadOnly Property Options As New List(Of WizardOption)

    ''' <summary>The value of the chosen option, or Nothing.</summary>
    Public Property Value As String

    Public Property Style As WizardChoiceStyle = WizardChoiceStyle.Tiles

    Public Function AddOption(value As String, title As String, Optional description As String = "", Optional icon As String = "") As WizardOption
        Dim o As New WizardOption With {.Value = value, .Title = title, .Description = description, .Icon = icon}
        Options.Add(o)
        Return o
    End Function

    Public Overrides Function Check() As String
        If RequiredMessage IsNot Nothing AndAlso String.IsNullOrEmpty(Value) Then Return RequiredMessage
        Return Nothing
    End Function

End Class

Public Class WizardNumberField

    Inherits WizardField

    ''' <summary>The value in SI units (the units of DWSIM's SI system), or NaN when it is empty.</summary>
    Public Property Value As Double = Double.NaN

    ''' <summary>The kind of unit: the interface shows the value in the units the user picks.</summary>
    Public Property Unit As UnitOfMeasure = UnitOfMeasure.none

    ''' <summary>The unit shown first (one of the units of <see cref="Unit"/>). Empty shows the SI unit.</summary>
    Public Property DisplayUnit As String = ""

    ''' <summary>The smallest value allowed, in SI, or NaN.</summary>
    Public Property Minimum As Double = Double.NaN

    ''' <summary>The largest value allowed, in SI, or NaN.</summary>
    Public Property Maximum As Double = Double.NaN

    ''' <summary>The message shown when the value is outside the limits.</summary>
    Public Property RangeMessage As String

    Public Overrides Function Check() As String
        If Double.IsNaN(Value) Then Return RequiredMessage
        If (Not Double.IsNaN(Minimum) AndAlso Value < Minimum) OrElse (Not Double.IsNaN(Maximum) AndAlso Value > Maximum) Then Return RangeMessage
        Return Nothing
    End Function

End Class

Public Class WizardTextField

    Inherits WizardField

    Public Property Value As String = ""

    Public Property Multiline As Boolean

    ''' <summary>The text shown in the empty box.</summary>
    Public Property Placeholder As String = ""

    ''' <summary>Example texts shown under the box; a click copies one into it.</summary>
    Public ReadOnly Property Examples As New List(Of String)

    Public Overrides Function Check() As String
        If RequiredMessage IsNot Nothing AndAlso String.IsNullOrWhiteSpace(Value) Then Return RequiredMessage
        Return Nothing
    End Function

End Class

Public Class WizardFileField

    Inherits WizardField

    ''' <summary>The full path of the file, or empty.</summary>
    Public Property Value As String = ""

    ''' <summary>The name of the kind of file, for example "Simulation File".</summary>
    Public Property FilterName As String = ""

    ''' <summary>The extensions, as "*.dwxmz".</summary>
    Public ReadOnly Property Patterns As New List(Of String)

    ''' <summary>True asks for a file to save, False for a file to open.</summary>
    Public Property Save As Boolean

    Public Overrides Function Check() As String
        If RequiredMessage IsNot Nothing AndAlso String.IsNullOrWhiteSpace(Value) Then Return RequiredMessage
        Return Nothing
    End Function

End Class

Public Class WizardCheckField

    Inherits WizardField

    Public Property Value As Boolean

End Class

''' <summary>A text that the step shows, for example the summary of the last step.</summary>
Public Class WizardInfoField

    Inherits WizardField

    ''' <summary>The text, built each time the step shows or a field of the step changes.</summary>
    Public Property Content As Func(Of String)

    ''' <summary>True draws the text as a warning.</summary>
    Public Property IsWarning As Boolean

End Class

Public Enum WizardColumnKind
    Text = 0
    Number = 1
    Choice = 2
    ''' <summary>A check box; the cells keep a Boolean.</summary>
    Check = 3
    ''' <summary>An icon for how serious a row is; the cells keep "error", "warning" or "info".</summary>
    Severity = 4
    ''' <summary>A link that runs <see cref="WizardColumn.Action"/> with the index of the row; the cells keep nothing.</summary>
    Action = 5
End Enum

''' <summary>A column of a <see cref="WizardTableField"/>.</summary>
Public Class WizardColumn

    Public Property Id As String = ""
    Public Property Title As String = ""
    Public Property Kind As WizardColumnKind = WizardColumnKind.Text

    ''' <summary>For a number column: the kind of unit. The cells keep SI values.</summary>
    Public Property Unit As UnitOfMeasure = UnitOfMeasure.none

    ''' <summary>For a number column: the unit the cells show (one of the units of <see cref="Unit"/>). Empty shows the SI unit.</summary>
    Public Property DisplayUnit As String = ""

    ''' <summary>For a choice column: the values (shown as they are).</summary>
    Public ReadOnly Property Choices As New List(Of String)

    ''' <summary>The width of the column as a share of the table (1 is the default).</summary>
    Public Property Weight As Double = 1

    ''' <summary>True keeps the user from changing the cells of the column.</summary>
    Public Property [ReadOnly] As Boolean

    ''' <summary>True wraps a long text on more lines, and the row grows with it. A line break in the text starts a new line.</summary>
    Public Property Wrap As Boolean

    ''' <summary>For an action column: what the link does. The column shows only when the action can run.</summary>
    Public Property Action As WizardAction

    ''' <summary>
    ''' For a number column: the significant digits that the cells show, without an exponent below a million.
    ''' 0 shows up to six. A cell that the user doesn't change keeps the value of the row with all its digits.
    ''' </summary>
    Public Property Digits As Integer

    ''' <summary>The text of a number cell, from a value in the unit that the column shows.</summary>
    Public Function FormatNumber(value As Double) As String
        If Double.IsNaN(value) Then Return ""
        Dim ci = Globalization.CultureInfo.CurrentCulture
        If Digits <= 0 OrElse Double.IsInfinity(value) Then Return value.ToString("G6", ci)
        Dim abs = Math.Abs(value)
        If abs >= 1000000.0 Then Return value.ToString("G" & Digits, ci)
        Dim decimals = If(abs = 0.0, 0, Math.Max(0, Digits - 1 - CInt(Math.Floor(Math.Log10(abs)))))
        Return value.ToString(If(decimals = 0, "0", "0." & New String("#"c, Math.Min(decimals, 15))), ci)
    End Function

End Class

''' <summary>A table the user fills in, one row per item (for example one row per relief valve).</summary>
Public Class WizardTableField

    Inherits WizardField

    Public ReadOnly Property Columns As New List(Of WizardColumn)

    ''' <summary>The rows; each holds one value per column: a String for text and choice columns, a Double in SI for number columns.</summary>
    Public ReadOnly Property Rows As New List(Of Object())

    Public Property CanAddRows As Boolean = True

    ''' <summary>The values of a new row. When it is Nothing, the new row is empty.</summary>
    Public Property NewRow As Func(Of Object())

    ''' <summary>The message shown when the table doesn't have any row.</summary>
    Public Property EmptyMessage As String

    ''' <summary>True for a cell the user can't change (row index, column index), on top of the read-only columns.</summary>
    Public Property CellReadOnly As Func(Of Integer, Integer, Boolean)

    ''' <summary>Goes up each time the handler changes <see cref="Rows"/> through <see cref="RowsChanged"/>, so that the window reloads the rows.</summary>
    Public ReadOnly Property RowsVersion As Integer

    ''' <summary>The handler calls it after it changed <see cref="Rows"/>, so that the window shows the new rows.</summary>
    Public Sub RowsChanged()
        _RowsVersion += 1
    End Sub

    ''' <summary>
    ''' Called after the user changed a cell, with the index of the row and of the column, once <see cref="Rows"/>
    ''' holds the new value. The handler may change other cells (a value calculated from the one the user typed) and
    ''' then call <see cref="RowsChanged"/>. When the number of rows stays the same, the window updates the cells in
    ''' place, so the cell the user is typing in keeps the focus.
    ''' </summary>
    Public Property CellChanged As Action(Of Integer, Integer)

    ''' <summary>The renderers call it after the user changed a cell.</summary>
    Public Sub RaiseCellChanged(row As Integer, column As Integer)
        If row >= 0 AndAlso row < Rows.Count AndAlso column >= 0 AndAlso column < Columns.Count Then CellChanged?.Invoke(row, column)
    End Sub

    Public Function IsReadOnly(row As Integer, column As Integer) As Boolean
        Dim c = Columns(column)
        If c.ReadOnly OrElse c.Kind = WizardColumnKind.Severity OrElse c.Kind = WizardColumnKind.Action Then Return True
        Return CellReadOnly IsNot Nothing AndAlso CellReadOnly.Invoke(row, column)
    End Function

    ''' <summary>The value of a check column in a row.</summary>
    Public Function IsChecked(row As Integer, column As Integer) As Boolean
        Dim v = If(row < Rows.Count AndAlso Rows(row) IsNot Nothing AndAlso column < Rows(row).Length, Rows(row)(column), Nothing)
        Return TypeOf v Is Boolean AndAlso CBool(v)
    End Function

    ''' <summary>Sets a check column in every row the user can change, and then calls <see cref="RowsChanged"/>.</summary>
    Public Sub CheckAll(column As Integer, value As Boolean)
        For i = 0 To Rows.Count - 1
            If Not IsReadOnly(i, column) Then Rows(i)(column) = value
        Next
        RowsChanged()
    End Sub

    Public Function AddColumn(id As String, title As String, Optional kind As WizardColumnKind = WizardColumnKind.Text, Optional unit As UnitOfMeasure = UnitOfMeasure.none) As WizardColumn
        Dim c As New WizardColumn With {.Id = id, .Title = title, .Kind = kind, .Unit = unit}
        Columns.Add(c)
        Return c
    End Function

    Public Function ColumnIndex(id As String) As Integer
        Return Columns.FindIndex(Function(c) String.Equals(c.Id, id, StringComparison.OrdinalIgnoreCase))
    End Function

    Public Function CreateRow() As Object()
        Dim r = NewRow?.Invoke()
        If r Is Nothing OrElse r.Length <> Columns.Count Then
            r = New Object(Columns.Count - 1) {}
            For i = 0 To Columns.Count - 1
                Select Case Columns(i).Kind
                    Case WizardColumnKind.Number
                        r(i) = Double.NaN
                    Case WizardColumnKind.Check
                        r(i) = False
                    Case Else
                        r(i) = ""
                End Select
            Next
        End If
        Return r
    End Function

    Public Overrides Function Check() As String
        If EmptyMessage IsNot Nothing AndAlso Rows.Count = 0 Then Return EmptyMessage
        Return Nothing
    End Function

End Class

''' <summary>One item of a <see cref="WizardPickField"/>.</summary>
Public Class WizardPickItem

    Public Property Id As String = ""
    Public Property Title As String = ""

    ''' <summary>The texts of the other columns, one per <see cref="WizardPickField.Columns"/>.</summary>
    Public Property Details As String() = New String() {}

    ''' <summary>The group the item is listed under, or empty.</summary>
    Public Property Group As String = ""

    ''' <summary>The values of the filter (<see cref="WizardPickField.FilterTitle"/>) the item belongs to.</summary>
    Public ReadOnly Property Facets As New List(Of String)

    ''' <summary>A short tag shown at the end of the row, for example the level a process needs.</summary>
    Public Property Badge As String = ""

    Public Property Enabled As Boolean = True

    ''' <summary>The text of the panel beside the list when the item is the focused one.</summary>
    Public Property Description As String = ""

    ''' <summary>
    ''' The facts that the panel lists after the description, each one a short label above its value (the compounds
    ''' of a process, its property package). If the item has facts or a note, the panel also shows the title, the
    ''' group and the badge of the item above the description.
    ''' </summary>
    Public ReadOnly Property Facts As New List(Of WizardPickFact)

    ''' <summary>A remark that the panel shows apart, after the facts, for example what the wizard can't do with the item.</summary>
    Public Property Note As String = ""

    ''' <summary>Adds a fact when its value isn't empty, and returns the item.</summary>
    Public Function AddFact(label As String, value As String) As WizardPickItem
        If Not String.IsNullOrWhiteSpace(value) Then Facts.Add(New WizardPickFact With {.Label = label, .Value = value})
        Return Me
    End Function

    ''' <summary>True when the panel shows the item with its title, its facts and its note.</summary>
    Public ReadOnly Property HasDetails As Boolean
        Get
            Return Facts.Count > 0 OrElse Not String.IsNullOrEmpty(Note)
        End Get
    End Property

    ''' <summary>The object the handler keeps with the item.</summary>
    Public Property Tag As Object

End Class

''' <summary>A fact of a <see cref="WizardPickItem"/>: a short label and its value.</summary>
Public Class WizardPickFact

    Public Property Label As String = ""
    Public Property Value As String = ""

End Class

''' <summary>
''' A long list the user searches and picks from: one item (a process of the catalog) or many (the compounds of a
''' simulation). The list may have a filter beside the search box and a panel that describes the focused item.
''' </summary>
Public Class WizardPickField

    Inherits WizardField

    Public ReadOnly Property Items As New List(Of WizardPickItem)

    ''' <summary>The title of the first column, which shows the titles of the items.</summary>
    Public Property TitleHeader As String = ""

    ''' <summary>The titles of the other columns.</summary>
    Public ReadOnly Property Columns As New List(Of String)

    ''' <summary>The widths of the columns as shares of the list, the first column included (1 each when it is empty).</summary>
    Public ReadOnly Property Weights As New List(Of Double)

    ''' <summary>True picks many items, with a check box in each row; False picks one.</summary>
    Public Property MultiSelect As Boolean = True

    ''' <summary>The ids of the picked items.</summary>
    Public ReadOnly Property Selected As New HashSet(Of String)(StringComparer.OrdinalIgnoreCase)

    ''' <summary>The id of the item the panel describes, or Nothing.</summary>
    Public Property Focused As String

    ''' <summary>The text shown in the empty search box.</summary>
    Public Property SearchPlaceholder As String = ""

    ''' <summary>The title of the first value of the filter, which shows every item ("All industries"). Empty hides the filter.</summary>
    Public Property FilterTitle As String = ""

    ''' <summary>The value of the filter, or empty for every item.</summary>
    Public Property Filter As String = ""

    ''' <summary>True shows a panel beside the list with the description of the focused item.</summary>
    Public Property ShowDescription As Boolean

    ''' <summary>The number of rows the list shows before it scrolls.</summary>
    Public Property VisibleRows As Integer = 12

    ''' <summary>
    ''' How well an item matches the search text: 0 or less hides it, and the list puts the higher scores first.
    ''' When it is Nothing, <see cref="DefaultScore"/> is used.
    ''' </summary>
    Public Property Score As Func(Of WizardPickItem, String, Double)

    ''' <summary>Goes up each time the handler changes <see cref="Items"/> through <see cref="ItemsChanged"/>.</summary>
    Public ReadOnly Property ItemsVersion As Integer

    Public Sub ItemsChanged()
        _ItemsVersion += 1
    End Sub

    ''' <summary>The picked item of a single choice, or Nothing.</summary>
    Public Property Value As String
        Get
            Return Selected.FirstOrDefault()
        End Get
        Set(v As String)
            Selected.Clear()
            If Not String.IsNullOrEmpty(v) Then Selected.Add(v)
        End Set
    End Property

    Public Function Item(id As String) As WizardPickItem
        Return Items.FirstOrDefault(Function(i) String.Equals(i.Id, id, StringComparison.OrdinalIgnoreCase))
    End Function

    ''' <summary>Picks or drops an item; a single choice drops the item it had.</summary>
    Public Sub Toggle(id As String)
        If Selected.Contains(id) Then
            Selected.Remove(id)
        Else
            If Not MultiSelect Then Selected.Clear()
            Selected.Add(id)
        End If
    End Sub

    ''' <summary>The values of the filter, in the order the items first use them.</summary>
    Public Function FilterValues() As List(Of String)
        Dim list As New List(Of String)
        For Each i In Items
            For Each f In i.Facets
                If Not list.Contains(f) Then list.Add(f)
            Next
        Next
        Return list
    End Function

    ''' <summary>
    ''' 3 when the title or a column is the search text, 2 when one of them starts with it, 1 when one of them holds
    ''' it, and 0 otherwise. The case of the letters doesn't count.
    ''' </summary>
    Public Shared Function DefaultScore(item As WizardPickItem, text As String) As Double
        Dim best = 0.0
        For Each t In {item.Title}.Concat(item.Details)
            If String.IsNullOrEmpty(t) Then Continue For
            If String.Equals(t, text, StringComparison.OrdinalIgnoreCase) Then Return 3
            If t.StartsWith(text, StringComparison.OrdinalIgnoreCase) Then
                best = Math.Max(best, 2)
            ElseIf t.IndexOf(text, StringComparison.OrdinalIgnoreCase) >= 0 Then
                best = Math.Max(best, 1)
            End If
        Next
        Return best
    End Function

    ''' <summary>
    ''' The items that match the search text and the filter, in the order the list shows them. Without a search
    ''' text the items keep their order. With one, the better matches come first, and the groups keep their order
    ''' when the items have groups.
    ''' </summary>
    Public Function Visible(search As String) As List(Of WizardPickItem)
        Dim pool = Items.Where(Function(i) String.IsNullOrEmpty(Filter) OrElse i.Facets.Contains(Filter)).ToList()
        search = If(search, "").Trim()
        If search.Length = 0 Then Return pool
        Dim fn = If(Score, AddressOf DefaultScore)
        Dim scored = pool.Select(Function(i, n) New With {.Item = i, .Score = fn.Invoke(i, search), .N = n}).Where(Function(x) x.Score > 0).ToList()
        Dim groups = pool.Select(Function(i) i.Group).Distinct().ToList()
        If groups.Count > 1 Then
            Return scored.OrderBy(Function(x) groups.IndexOf(x.Item.Group)).ThenByDescending(Function(x) x.Score).ThenBy(Function(x) x.N).Select(Function(x) x.Item).ToList()
        End If
        Return scored.OrderByDescending(Function(x) x.Score).ThenBy(Function(x) x.N).Select(Function(x) x.Item).ToList()
    End Function

    Public Overrides Function Check() As String
        If RequiredMessage IsNot Nothing AndAlso Selected.Count = 0 Then Return RequiredMessage
        Return Nothing
    End Function

End Class

''' <summary>
''' Buttons inside a step, on one line, or one button that opens a menu (<see cref="AsMenu"/>). The buttons and
''' menu items whose action can't run here don't show, and the field hides when none of them can.
''' </summary>
Public Class WizardActionField

    Inherits WizardField

    Public ReadOnly Property Actions As New List(Of WizardAction)

    ''' <summary>True shows one button with <see cref="WizardField.Label"/> as its text, which opens a menu with the actions.</summary>
    Public Property AsMenu As Boolean

    Public Function AddAction(title As String, Optional id As String = "", Optional run As Func(Of WizardActionContext, Threading.Tasks.Task) = Nothing) As WizardAction
        Dim a As New WizardAction With {.Title = title, .Id = id, .Run = run}
        Actions.Add(a)
        Return a
    End Function

    ''' <summary>The actions that can run with the host of the wizard.</summary>
    Public Function Available() As List(Of WizardAction)
        Dim w = [Step]?.Wizard
        Return Actions.Where(Function(a) a.Run IsNot Nothing OrElse (w IsNot Nothing AndAlso w.CanRun(a))).ToList()
    End Function

End Class
