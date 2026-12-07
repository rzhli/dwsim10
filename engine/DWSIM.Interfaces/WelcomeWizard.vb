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

    Public Function AddStep(title As String, Optional description As String = "") As WizardStep
        Dim s As New WizardStep With {.Title = title, .Description = description, .Wizard = Me}
        Steps.Add(s)
        Return s
    End Function

    ''' <summary>The field with the given id in any step, or Nothing.</summary>
    Public Function Field(id As String) As WizardField
        For Each s In Steps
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
                r(i) = If(Columns(i).Kind = WizardColumnKind.Number, CObj(Double.NaN), CObj(""))
            Next
        End If
        Return r
    End Function

    Public Overrides Function Check() As String
        If EmptyMessage IsNot Nothing AndAlso Rows.Count = 0 Then Return EmptyMessage
        Return Nothing
    End Function

End Class
